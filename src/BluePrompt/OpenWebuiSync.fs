/// スキルから生成したModelとKnowledgeコレクションの定義と、
/// RAGのプロンプトテンプレートをOpen WebUIのインスタンスへ同期する。
/// Open WebUIのModelやKnowledgeはDBに保存される状態なので、
/// APIで登録済みのものと突き合わせて、
/// 無ければ作成し、スキルの改良などで差分があれば上書きし、
/// 差分が無ければ書き込まない。
/// 繰り返し実行しても結果は同じになる。
module BluePrompt.OpenWebuiSync

open System
open System.IO
open System.Net
open System.Net.Http
open System.Net.Http.Headers
open System.Net.Http.Json
open System.Text.Json.Serialization
open System.Threading
open System.Threading.Tasks
open Polly
open Polly.Retry
open Polly.Timeout
open Singulink.IO

/// 同期先のインスタンスに依存していてこちらからは知り得ない接続情報。
type Options =
    { ModelsDirectory: IAbsoluteDirectoryPath
      Url: string
      BaseModelId: string option
      ApiKeyFile: IAbsoluteFilePath option
      KnowledgeDirectory: IAbsoluteDirectoryPath option
      RagTemplateFile: IAbsoluteFilePath option }

/// 同期の前提が崩れて止めた時の理由。
/// 生成物の欠けやidの重複、紐付け先の欠落、応答の空のid、
/// 起動待ちの打ち切り、Modelの存在確認の想定外のステータスがこれで届く。
/// HTTPの成功以外のステータスと読めない応答は、
/// これに包まずHttpRequestExceptionとJsonExceptionのまま届く。
exception SyncError of message: string

/// インスタンスの起動を待つ間の、1回の確認の結果をやり直すパイプライン。
/// 接続エラーと確認の打ち切りと成功以外のステータスを、2秒おきに最初の1回を含めて30回まで試す。
/// 接続が確立しない環境ではHttpClientの既定タイムアウト(100秒)まで1回の確認がブロックし得るため、
/// やり直しの内側で確認ごとに5秒で打ち切る。
let private healthPipeline: ResiliencePipeline<bool> =
    ResiliencePipelineBuilder<bool>()
        .AddRetry(
            RetryStrategyOptions<bool>(
                ShouldHandle =
                    (fun arguments ->
                        match arguments.Outcome.Exception with
                        | null -> ValueTask<bool>(not arguments.Outcome.Result)
                        | :? HttpRequestException
                        | :? TimeoutRejectedException -> ValueTask<bool> true
                        | _ -> ValueTask<bool> false),
                MaxRetryAttempts = 29,
                Delay = TimeSpan.FromSeconds 2.0,
                BackoffType = DelayBackoffType.Constant
            )
        )
        .AddTimeout(TimeSpan.FromSeconds 5.0)
        .Build()

/// socket activationで初回アクセス時に起動する構成でも同期できるように、
/// 接続エラーも含めてリトライしながらインスタンスの起動を待つ。
let private waitForHealth (client: HttpClient) (url: string) : Task<unit> =
    task {
        let! healthy =
            task {
                try
                    return!
                        healthPipeline
                            .ExecuteAsync(fun (token: CancellationToken) ->
                                ValueTask<bool>(
                                    task {
                                        // 応答は読まずに捨てるため、接続をすぐプールへ返せるように破棄する。
                                        use! response = client.GetAsync($"%s{url}/health", token)
                                        return response.IsSuccessStatusCode
                                    }
                                ))
                            .AsTask()
                // やり直しが尽きた時は、最後の確認の失敗がそのまま届く。
                with
                | :? HttpRequestException
                | :? TimeoutRejectedException -> return false
            }

        if not healthy then
            raise (SyncError $"%s{url}の起動を待ちましたが応答がありません")
    }

/// サインインのボディ。
type private SignInForm = { Email: string; Password: string }

/// サインインの応答。使うのはBearerトークンだけ。
type private SignInResponse = { Token: string }

/// 一覧のAPIの応答の1ページ。
/// backend/open_webui/routers/knowledge.pyの一覧のAPIは、
/// コレクションの一覧もファイルの一覧も、itemsと総件数のtotalを持つオブジェクトを返す。
type private Page<'Item> = { Items: 'Item list; Total: int }

/// 登録済みのKnowledgeコレクション。
/// 引き当ては名前で行い、書き込むかどうかは説明だけで決める。
type private Collection =
    { Id: string
      Name: string
      Description: string }

/// 登録済みのファイルのmeta。
/// FileMetaのnameは省略可能で、
/// file_hashはextra=allowで入る追加のフィールドなので、どちらも無いことがある。
type private FileMeta =
    { Name: string option
      FileHash: string option }

/// コレクションに登録済みのファイル。
/// FileModelResponseのmetaもNoneになり得る。
type private RegisteredFile = { Id: string; Meta: FileMeta option }

/// アップロードしたファイル。使うのは採番されたidだけ。
type private UploadedFile = { Id: string }

/// コレクションへファイルを足し引きする時のボディ。
type private FileIdForm = { FileId: string }

/// RAGの設定のうち、このリポジトリが管理するテンプレートだけ。
/// キーは他の設定と同じく大文字の定数名なので、snake_caseの命名規則から外れる。
type private RagConfig =
    { [<JsonPropertyName("RAG_TEMPLATE")>]
      RagTemplate: string }

/// 認証を無効化したインスタンスがadminへ割り当てる資格情報。
/// backend/open_webui/routers/auths.pyのsigninが`WEBUI_AUTH`無効時に使う定数で、
/// 秘密ではなくOpen WebUIのソースに書かれているものをそのまま持ってきている。
let private noAuthCredentials =
    { Email = "admin@localhost"
      Password = "admin" }

/// 応答から読んだidを、空でないことを確かめてから返す。
/// キーが無ければ読み込みで失敗するが、`"id": ""`は通ってしまう。
/// 空のまま進むとURLの組み立てやPOSTのボディが壊れた形になり、
/// 原因から遠い場所で失敗するため、応答を読んだ時点で止める。
let private requireId (url: string) (id: string) : string =
    match id with
    | Str.NullOrEmpty -> raise (SyncError $"%s{url}の応答のidが空です")
    | Str.NonEmpty id -> id

/// JSONを返すAPIをGETで呼んで、応答を読む。
/// 成功以外のステータスはHttpRequestExceptionに、読めない応答はJsonExceptionになる。
let private getJson (client: HttpClient) (url: string) : Task<'Response> =
    client.GetFromJsonAsync<'Response>(url, OpenWebuiJson.readOptions)

/// JSONのボディをPOSTして、成功以外のステータスなら失敗させる。
let private post (client: HttpClient) (url: string) (body: 'Body) : Task<HttpResponseMessage> =
    task {
        let! response = client.PostAsJsonAsync(url, body, OpenWebuiJson.writeOptions)
        return response.EnsureSuccessStatusCode()
    }

/// JSONのボディをPOSTして、応答を読む。
let private postJson (client: HttpClient) (url: string) (body: 'Body) : Task<'Response> =
    task {
        use! response = post client url body
        return! response.Content.ReadFromJsonAsync<'Response> OpenWebuiJson.readOptions
    }

/// JSONのボディをPOSTする。応答は読まない。
let private postOnly (client: HttpClient) (url: string) (body: 'Body) : Task<unit> =
    task {
        use! _ = post client url body
        return ()
    }

/// 認証を無効化したインスタンスのadminとしてサインインし、Bearerトークンを得る。
/// `WEBUI_AUTH`を無効にしてもAPIはトークンを要求するため、
/// APIキーを渡さない運用ではUIが裏で行っているのと同じサインインを自分で行う。
/// 認証を有効にしたインスタンスではこの資格情報が通らず、HttpRequestExceptionになる。
let private signIn (client: HttpClient) (url: string) : Task<string> =
    task {
        let! (signedIn: SignInResponse) =
            postJson client $"%s{url}/api/v1/auths/signin" noAuthCredentials

        return signedIn.Token
    }

/// Knowledgeコレクション1つ分の、同期したい内容。
type private DesiredKnowledge =
    {
        Form: OpenWebuiKnowledge.KnowledgeForm
        /// 登録するファイルの名前と中身。
        /// 中身をバイト列で持つのは、
        /// Open WebUIが差分の判定に使うハッシュが生バイト列に対するものだから。
        Files: (string * byte array) list
    }

/// 1つのディレクトリにある項目を、名前の順の一覧にする。
/// ファイルシステムが返す順は決まっていないため、同期の順序と出力が実行ごとにぶれないように並べる。
let private sortedByName (paths: 'Path seq when 'Path :> IPath) : 'Path list =
    paths
    |> Seq.sortWith (fun x y -> String.CompareOrdinal(x.Name, y.Name))
    |> List.ofSeq

/// open-webui knowledgeの生成物を読み込む。
/// 出力ディレクトリの直下にコレクションごとのディレクトリが並ぶ。
let private readKnowledgeDirectory (directory: IAbsoluteDirectoryPath) : DesiredKnowledge list =
    directory.GetChildDirectories()
    |> sortedByName
    |> List.map (fun collectionDirectory ->
        let formPath = collectionDirectory + OpenWebuiKnowledge.formFile

        if not formPath.Exists then
            raise (SyncError $"%s{formPath.PathDisplay}がありません")

        { Form = OpenWebuiKnowledge.ofJson (File.ReadAllText formPath.PathExport)
          Files =
            (collectionDirectory + OpenWebuiKnowledge.filesDirectory).GetChildFiles()
            |> sortedByName
            |> List.map (fun path -> path.Name, File.ReadAllBytes path.PathExport) })

/// Open WebUIがアップロード時にmeta.file_hashへ入れる、生バイト列のSHA-256。
/// backend/open_webui/routers/files.pyが`hashlib.sha256(contents).hexdigest()`で計算しており、
/// 差分の判定に使えるように同じ値をこちらでも求める。
/// トップレベルのhashは抽出後のテキストに対するもので手元からは再現できないため使わない。
let private sha256Hex (bytes: byte array) : string =
    Convert.ToHexStringLower(Security.Cryptography.SHA256.HashData bytes)

/// 一覧APIを最後のページまで辿って全ての項目を集める。
/// Knowledgeのファイル一覧は既定では30件しか返らないため、
/// 1ページだけを見ると登録済みのファイルを未登録と取り違えて、
/// 同じ内容を登録し直そうとしてDuplicate contentで弾かれる。
let private getAllItems (client: HttpClient) (url: string) : Task<'Item list> =
    // ページごとの一覧をそのまま積んで、最後に一度だけ繋ぐ。
    // 累積したリストへページを継ぎ足すとページ数の二乗のコピーになるため。
    let rec fromPage (page: int) (pages: 'Item list list) : Task<'Item list> =
        task {
            let! (response: Page<'Item>) = getJson client $"%s{url}?page=%d{page}"
            let accumulated = response.Items :: pages

            // 進まないページを延々と辿らないように、
            // 空のページが返った時点でも打ち切る。
            let finished =
                List.isEmpty response.Items
                || response.Total <= List.sumBy List.length accumulated

            if finished then
                return List.concat (List.rev accumulated)
            else
                return! fromPage (page + 1) accumulated
        }

    fromPage 1 []

/// ファイルをアップロードしてfile idを得る。
/// 既定ではアップロードの後処理がバックグラウンドへ回されて、
/// 続くコレクションへの追加が未処理のファイルとして弾かれるため、
/// process_in_backgroundを無効にして抽出まで終わらせてから戻る。
let private uploadFile
    (client: HttpClient)
    (url: string)
    (fileName: string)
    (content: byte array)
    : Task<string> =
    task {
        use form = new MultipartFormDataContent()
        let file = new ByteArrayContent(content)
        file.Headers.ContentType <- MediaTypeHeaderValue "text/markdown"
        form.Add(file, "file", fileName)

        use! response = client.PostAsync($"%s{url}/api/v1/files/?process_in_background=false", form)

        let! (uploaded: UploadedFile) =
            response.EnsureSuccessStatusCode().Content.ReadFromJsonAsync OpenWebuiJson.readOptions

        return requireId $"%s{url}/api/v1/files/" uploaded.Id
    }

/// コレクションのファイルへ施す操作。
/// 登録済みのファイルと同期したいファイルを突き合わせて決める。
type private FilePlan =
    {
        /// 取り除く登録済みのファイルのid。生成物から消えたファイルと、名前が重複した余り。
        Stale: string list
        /// 中身が変わったファイル。登録済みのidと、名前と新しい中身。
        Updates: (string * string * byte array) list
        /// 登録済みに無いファイルの名前と中身。
        Additions: (string * byte array) list
    }

/// 登録済みのファイルと同期したいファイルを名前で対応付けて、施す操作を決める。
/// 中身が変わっていないファイルは、どの操作にも入らない。
/// APIを呼ばずに決まるので、何をするかの判断と実際の書き込みを分けられる。
let private planFiles
    (registered: RegisteredFile list)
    (desired: (string * byte array) list)
    : FilePlan =
    let registered =
        registered
        |> List.map (fun file ->
            let fileName = file.Meta |> Option.bind _.Name |> Option.defaultValue ""
            fileName, (file.Id, file.Meta |> Option.bind _.FileHash))

    // 登録済みのファイルを名前で引けるようにする。
    // 同じ名前が複数あるのは以前の同期が中断した場合などの壊れた状態なので、
    // 1つを残して他は登録し直しの対象にする。
    let registeredByName = Map.ofList registered
    let desiredNames = desired |> List.map fst |> Set.ofList

    { Stale =
        registered
        |> List.choose (fun (fileName, (fileId, _)) ->
            // 名前で引いた時に選ばれなかった同名のファイルは、
            // 以降の比較の対象にならないまま残り続けるため取り除く。
            let chosen =
                Map.tryFind fileName registeredByName
                |> Option.exists (fun (chosenId, _) -> chosenId = fileId)

            if Set.contains fileName desiredNames && chosen then
                None
            else
                Some fileId)
      Updates =
        desired
        |> List.choose (fun (fileName, content) ->
            match Map.tryFind fileName registeredByName with
            | Some(fileId, hash) when hash <> Some(sha256Hex content) ->
                Some(fileId, fileName, content)
            | _ -> None)
      Additions =
        desired
        |> List.filter (fun (fileName, _) -> not (Map.containsKey fileName registeredByName)) }

/// Knowledgeコレクション1つを同期して、そのidを返す。
/// 登録済みのファイルとは名前で対応付け、
/// 中身が変わっていないファイルには触らない。
///
/// 説明の更新へ送るボディはKnowledgeFormのnameとdescriptionだけで、access_grantsは載せない。
/// KnowledgeFormのaccess_grantsは`Optional[list[dict]] = None`で、
/// backend/open_webui/models/knowledge.pyのupdate_knowledge_by_idが、
/// `if form_data.access_grants is not None`の時だけ書き込むため、
/// 省けば登録済みの権限の設定はそのまま残る。
let private syncKnowledge
    (client: HttpClient)
    (url: string)
    (existing: Collection option)
    (desired: DesiredKnowledge)
    : Task<string * bool> =
    task {
        let name = desired.Form.Name

        let! id, collectionChanged =
            task {
                match existing with
                | Some collection ->
                    let id = requireId $"%s{url}/api/v1/knowledge/" collection.Id

                    if collection.Description <> desired.Form.Description then
                        do! postOnly client $"%s{url}/api/v1/knowledge/%s{id}/update" desired.Form
                        printfn $"%s{name}: 説明を更新"
                        return id, true
                    else
                        return id, false
                | None ->
                    let createUrl = $"%s{url}/api/v1/knowledge/create"
                    let! (created: Collection) = postJson client createUrl desired.Form
                    printfn $"%s{name}: 作成"
                    return requireId createUrl created.Id, true
            }

        // コレクション単体を取るAPIのfilesはnullで返るため、
        // 登録済みのファイルは専用の一覧APIから取る。
        let! (files: RegisteredFile list) =
            getAllItems client $"%s{url}/api/v1/knowledge/%s{id}/files"

        let plan = planFiles files desired.Files

        let removeFile (fileId: string) =
            postOnly client $"%s{url}/api/v1/knowledge/%s{id}/file/remove" { FileId = fileId }

        let addFile (fileName: string) (content: byte array) =
            task {
                let! fileId = uploadFile client url fileName content
                do! postOnly client $"%s{url}/api/v1/knowledge/%s{id}/file/add" { FileId = fileId }
            }

        for fileId in plan.Stale do
            do! removeFile fileId

        for fileId, fileName, content in plan.Updates do
            // 中身が変わったファイルは、
            // 登録し直すことで古い埋め込みが残らないようにする。
            do! removeFile fileId
            do! addFile fileName content

        for fileName, content in plan.Additions do
            do! addFile fileName content

        // 変更の無いコレクションは表示しない。件数は最後の要約に載る。
        match plan with
        | { Stale = []
            Updates = []
            Additions = [] } -> return id, collectionChanged
        | { Stale = stale
            Updates = updates
            Additions = additions } ->
            let added = additions.Length
            let updated = updates.Length
            let removed = stale.Length
            printfn $"%s{name}: ファイルを追加%d{added}件、更新%d{updated}件、削除%d{removed}件"
            return id, true
    }

/// 同期した項目の総数と、そのうち登録先へ書き込んだ件数。
[<Struct>]
type Tally = { Total: int; Changed: int }

/// 同期の結果の集計。
/// 同期の対象にしなかったKnowledgeとRAGテンプレートはNoneになる。
type Summary =
    {
        Models: Tally
        Knowledge: Tally option
        /// RAGテンプレートを書き換えたかどうか。
        RagTemplateUpdated: bool option
    }

/// 同期の最後に出す、集計の1行。
///
/// 変更の無い項目は1件ずつ表示しない。
/// 同期の対象は数百件あり、変更が何も無い同期でも件数分の行がジャーナルへ流れていたため。
/// 代わりにこの行を最後に必ず出して、同期が最後まで走ったことの印にする。
/// 途中で失敗した同期はこの行を出さないので、変更が無かった同期と見分けられる。
let summaryLine (summary: Summary) : string =
    let tally (label: string) (value: Tally) : string =
        $"%s{label} %d{value.Total}件中変更%d{value.Changed}件"

    [ Some(tally "Model" summary.Models)
      summary.Knowledge |> Option.map (tally "Knowledge")
      summary.RagTemplateUpdated
      |> Option.map (fun updated -> if updated then "RAGテンプレート更新" else "RAGテンプレート変更なし") ]
    |> List.choose id
    |> String.concat "、"
    |> fun body -> $"同期完了: %s{body}"

/// Knowledgeコレクションを先頭から順に同期して、名前からidへの対応と、書き込んだコレクションの数を組み立てる。
/// 採番されたidは次のコレクションの同期へ持ち越す状態なので、畳み込みの状態として持ち回る。
/// 状態を`Task`にして各段が前の段を待つことで、畳み込みのまま逐次に同期する。
/// 書き込んだ数はコレクションの単位で数える。
/// 作成したコレクションへのファイルの追加を、別の変更として二重に数えないため。
let private syncKnowledgeCollections
    (client: HttpClient)
    (url: string)
    (existingByName: Map<string, Collection>)
    (knowledge: DesiredKnowledge list)
    : Task<Map<string, string> * int> =
    knowledge
    |> List.fold
        (fun (previous: Task<Map<string, string> * int>) desired ->
            task {
                let! ids, changed = previous
                let existing = Map.tryFind desired.Form.Name existingByName
                let! id, collectionChanged = syncKnowledge client url existing desired

                return
                    Map.add desired.Form.Name id ids,
                    changed + (if collectionChanged then 1 else 0)
            })
        (Task.FromResult(Map.empty, 0))

/// Modelのmeta.knowledgeへ、同期したコレクションのidを埋める。
/// 生成の時点ではインスタンスが採番するidが分からないため、
/// 名前で引き当ててここで解決する。
let private resolveKnowledge
    (ids: Map<string, string>)
    (form: OpenWebui.ModelForm)
    : OpenWebui.ModelForm =
    match form.Meta.Knowledge with
    | None -> form
    | Some references ->
        let resolved =
            references
            |> List.map (fun reference ->
                match Map.tryFind reference.Name ids with
                | Some id -> { reference with Id = Some id }
                | None ->
                    // 紐付け先の定義が同期の対象に無ければ、
                    // 参照が外れたModelを黙って登録せず、綴りの誤りに気付けるように止める。
                    raise (
                        SyncError $"%s{form.Id}が参照するKnowledgeコレクション%s{reference.Name}が同期の対象にありません"
                    ))

        { form with
            Meta =
                { form.Meta with
                    Knowledge = Some resolved } }

/// インスタンス全体のRAGプロンプトテンプレートを同期する。
/// Modelへ紐付けたKnowledgeが自動で注入される時、
/// このテンプレートがシステムプロンプトの後ろへ連結されるため、
/// 既定の引用指示のままではロールプレイの人格が壊れる。
/// 環境変数のRAG_TEMPLATEは初回起動時にしかDBへ取り込まれず後から変えられないため、
/// APIで同期する。
///
/// 送るのはRAG_TEMPLATEのキー1つだけだが、
/// これはインスタンス全体のRAG設定を扱う管理者APIなので部分更新かどうかを確かめてある。
/// backend/open_webui/routers/retrieval.pyのupdate_rag_configは、
/// 全てのフィールドを`form_data.X if form_data.X is not None else config.X`で当てていて、
/// 送らなかった埋め込みモデルやWeb検索の設定は現在の値のまま残る。
///
/// 書き換えたかどうかを返す。変更が無ければ表示しない。
let private syncRagTemplate (client: HttpClient) (url: string) (template: string) : Task<bool> =
    task {
        let! (config: RagConfig) = getJson client $"%s{url}/api/v1/retrieval/config"

        if config.RagTemplate = template then
            return false
        else
            do! postOnly client $"%s{url}/api/v1/retrieval/config/update" { RagTemplate = template }
            stdout.WriteLine "RAGテンプレート: 更新"
            return true
    }

/// ModelForm1件を同期する。
///
/// 更新のボディは作成と同じModelFormで、access_grantsは載せない。
/// 中身は登録先の利用者やグループの構成に依存していてこのリポジトリからは決められないため、
/// 管理対象のフィールドとしては持たない。
/// backend/open_webui/models/models.pyのModelFormのaccess_grantsは`list[dict] | None = None`で、
/// _write_modelは`form.access_grants is not None`の時だけ権限を置き換えるため、
/// 省けば登録済みの権限の設定はそのまま残る。
///
/// base_model_idは逆に、送らなかった時だけ登録済みの値が保たれ、
/// nullを送ると未設定へ上書きされる。
/// 書き出しはNoneもnullとして送るため、
/// 登録済みの値を保ちたい時は送る前にその値で埋める。
///
/// 登録先へ書き込んだかどうかを返す。変更が無ければ表示しない。
let private syncModel
    (client: HttpClient)
    (options: Options)
    (desired: OpenWebui.ModelForm)
    : Task<bool> =
    task {
        let id = desired.Id

        use! response =
            client.GetAsync $"%s{options.Url}/api/v1/models/model?id=%s{Uri.EscapeDataString id}"

        if response.IsSuccessStatusCode then
            // ModelFormに無いフィールドは読み捨てられるので、
            // 応答は管理対象のフィールドだけへ正規化されて比較できる。
            let! (current: OpenWebui.ModelForm) =
                response.Content.ReadFromJsonAsync OpenWebuiJson.readOptions

            // base-model-idを指定しない運用では、
            // 登録後にUIで選ばれた上流モデルを上書きせず保持する。
            let desired =
                match options.BaseModelId with
                | Some _ -> desired
                | None ->
                    { desired with
                        BaseModelId = current.BaseModelId }

            if current = desired then
                return false
            else
                let updateUrl =
                    $"%s{options.Url}/api/v1/models/model/update?id=%s{Uri.EscapeDataString id}"

                do! postOnly client updateUrl desired
                printfn $"%s{id}: 更新"
                return true
        elif
            // Open WebUIは未登録のidへ401を返す。404も未登録相当として扱う。
            response.StatusCode = HttpStatusCode.Unauthorized
            || response.StatusCode = HttpStatusCode.NotFound
        then
            do! postOnly client $"%s{options.Url}/api/v1/models/create" desired
            printfn $"%s{id}: 作成"
            return true
        else
            // サーバエラーやプロキシエラーを未登録とみなして作成へ進むと、
            // 真因の分かりにくい失敗や意図しない作成につながるため理由を明示して止める。
            let! body = response.Content.ReadAsStringAsync()
            return raise (SyncError $"%s{id}の存在確認に失敗しました: %d{int response.StatusCode} %s{body}")
    }

/// Modelの定義のディレクトリにある全てのModelFormと、
/// 指定されていればKnowledgeコレクションの定義とRAGテンプレートを同期する。
/// 書き込んだ項目だけをその場で表示して、最後に集計を1行で表示する。
let sync (options: Options) : Task<unit> =
    task {
        // パスは文字列の連結で組み立てるため、末尾スラッシュが残ると`//health`になる。
        // Optionsを組み立てる経路はCLIだけとは限らないので、
        // この不変条件はOptionsを持つ側の入口で保つ。
        let options =
            { options with
                Url = options.Url.TrimEnd '/' }

        use client = new HttpClient()

        // 読み取りは起動待ちより前に済ませて、
        // ファイルが無い時に接続の待ち時間を費やしてから失敗しないようにする。
        let! configuredApiKey =
            task {
                match options.ApiKeyFile with
                | Some path ->
                    let! apiKey = File.ReadAllTextAsync path.PathExport
                    return Some(apiKey.Trim())
                | None -> return None
            }

        // 生成物のbase_model_idはnullなので、指定があれば流し込む。
        let withBaseModelId (form: OpenWebui.ModelForm) =
            match options.BaseModelId with
            | Some _ ->
                { form with
                    BaseModelId = options.BaseModelId }
            | None -> form

        let! loadedForms =
            options.ModelsDirectory.GetChildFiles "*.json"
            |> sortedByName
            |> List.map (fun path ->
                task {
                    let! json = File.ReadAllTextAsync path.PathExport
                    return path, withBaseModelId (OpenWebui.ofJson path json)
                })
            |> Task.WhenAll

        let forms = List.ofArray loadedForms

        let knowledge =
            match options.KnowledgeDirectory with
            | Some directory -> readKnowledgeDirectory directory
            | None -> []

        let! ragTemplate =
            task {
                match options.RagTemplateFile with
                | Some path ->
                    let! template = File.ReadAllTextAsync path.PathExport
                    return Some template
                | None -> return None
            }

        // idが重複すると同じModelへ交互に上書きする後勝ちになり、
        // どのスキルが反映されたのか分からなくなるため、同期の前に検出して止める。
        for id, group in List.groupBy (fun (_, form: OpenWebui.ModelForm) -> form.Id) forms do
            if 1 < List.length group then
                let fileNames =
                    group
                    |> List.map (fun (path: IAbsoluteFilePath, _) -> path.Name)
                    |> String.concat ", "

                raise (SyncError $"Modelのidが重複しています: %s{id} (%s{fileNames})")

        // Knowledgeも名前で引き当てて同期するため、
        // 重複していると同じコレクションへ交互に書き込むことになる。
        let knowledgeName (item: DesiredKnowledge) = item.Form.Name

        for name, group in List.groupBy knowledgeName knowledge do
            if 1 < List.length group then
                raise (SyncError $"Knowledgeコレクションの名前が重複しています: %s{name}")

        do! waitForHealth client options.Url

        // サインインは起動後でなければ受け付けられないため、起動を待ってから行う。
        let! token =
            task {
                match configuredApiKey with
                | Some apiKey -> return apiKey
                | None -> return! signIn client options.Url
            }

        client.DefaultRequestHeaders.Authorization <- AuthenticationHeaderValue("Bearer", token)

        let! ragTemplateUpdated =
            task {
                match ragTemplate with
                | Some template ->
                    let! updated = syncRagTemplate client options.Url template
                    return Some updated
                | None -> return None
            }

        // Modelの紐付けにはコレクションのidが要るため、Knowledgeを先に同期する。
        // 一覧はコレクションごとに取り直さず1度だけ取る。
        // 往復が減るだけでなく、
        // 同期の途中で一覧が変わっても引き当ての基準がぶれない。
        let! (existingCollections: Collection list) =
            task {
                match knowledge with
                | [] -> return []
                | _ -> return! getAllItems client $"%s{options.Url}/api/v1/knowledge/"
            }

        let existingByName =
            existingCollections
            |> List.map (fun collection -> collection.Name, collection)
            |> Map.ofList

        let! knowledgeIds, changedKnowledge =
            syncKnowledgeCollections client options.Url existingByName knowledge

        let mutable changedModels = 0

        for _, desired in forms do
            let! changed = syncModel client options (resolveKnowledge knowledgeIds desired)

            if changed then
                changedModels <- changedModels + 1

        stdout.WriteLine(
            summaryLine
                { Models =
                    { Total = forms.Length
                      Changed = changedModels }
                  // Knowledgeを同期の対象にしなかった時は、0件ではなく要約から省く。
                  Knowledge =
                    options.KnowledgeDirectory
                    |> Option.map (fun _ ->
                        { Total = knowledge.Length
                          Changed = changedKnowledge })
                  RagTemplateUpdated = ragTemplateUpdated }
        )
    }
