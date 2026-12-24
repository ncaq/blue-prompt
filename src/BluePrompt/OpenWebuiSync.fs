/// スキルから生成したModelとKnowledgeコレクションの定義と、
/// RAGのプロンプトテンプレートをOpen WebUIのインスタンスへ同期する。
/// Open WebUIのModelやKnowledgeはDBに保存される状態なので、
/// APIで登録済みのものと突き合わせて、
/// 無ければ作成し、スキルの改良などで差分があれば上書きし、
/// 差分が無ければ書き込まない。
/// 繰り返し実行しても結果は同じになる。
/// APIを呼ぶ道具はOpenWebuiApiに、Knowledgeコレクションの同期はOpenWebuiKnowledgeSyncに置く。
module BluePrompt.OpenWebuiSync

open System
open System.IO
open System.Net
open System.Net.Http
open System.Net.Http.Headers
open System.Net.Http.Json
open System.Text.Json.Serialization
open System.Threading.Tasks
open Singulink.IO
open BluePrompt.OpenWebuiApi
open BluePrompt.OpenWebuiKnowledgeSync

/// 同期先のインスタンスに依存していてこちらからは知り得ない接続情報。
type Options =
    { ModelsDirectory: IAbsoluteDirectoryPath
      Url: string
      BaseModelId: string option
      ApiKeyFile: IAbsoluteFilePath option
      KnowledgeDirectory: IAbsoluteDirectoryPath option
      RagTemplateFile: IAbsoluteFilePath option }

/// RAGの設定のうち、このリポジトリが管理するテンプレートだけ。
/// キーは他の設定と同じく大文字の定数名なので、snake_caseの命名規則から外れる。
type private RagConfig =
    { [<JsonPropertyName("RAG_TEMPLATE")>]
      RagTemplate: string }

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

/// keyが重なる要素があればSyncErrorで止める。
let private ensureUnique
    (key: 'T -> string)
    (describe: string -> 'T list -> string)
    (items: 'T list)
    : unit =
    items
    |> List.groupBy key
    |> List.tryFind (fun (_, group) -> 1 < List.length group)
    |> Option.iter (fun (duplicated, group) -> raise (SyncError(describe duplicated group)))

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
        let readText (path: IAbsoluteFilePath) = File.ReadAllTextAsync path.PathExport

        let! configuredApiKey = options.ApiKeyFile |> Tasks.traverseOption readText
        let configuredApiKey = configuredApiKey |> Option.map _.Trim()

        // 生成物のbase_model_idはnullなので、指定があれば流し込む。
        let withBaseModelId (form: OpenWebui.ModelForm) =
            { form with
                BaseModelId = Option.orElse form.BaseModelId options.BaseModelId }

        let! loadedForms =
            options.ModelsDirectory.GetChildFiles "*.json"
            |> Files.sortedByName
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

        let! ragTemplate = options.RagTemplateFile |> Tasks.traverseOption readText

        // idが重複すると同じModelへ交互に上書きする後勝ちになり、
        // どのスキルが反映されたのか分からなくなるため、同期の前に検出して止める。
        forms
        |> ensureUnique (fun (_, form: OpenWebui.ModelForm) -> form.Id) (fun id group ->
            let fileNames =
                group
                |> List.map (fun (path: IAbsoluteFilePath, _) -> path.Name)
                |> String.concat ", "

            $"Modelのidが重複しています: %s{id} (%s{fileNames})")

        // Knowledgeも名前で引き当てて同期するため、
        // 重複していると同じコレクションへ交互に書き込むことになる。
        knowledge
        |> ensureUnique _.Form.Name (fun name _ -> $"Knowledgeコレクションの名前が重複しています: %s{name}")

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
            ragTemplate |> Tasks.traverseOption (syncRagTemplate client options.Url)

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

        let! changedModels =
            forms
            |> Tasks.foldSequential
                (fun count (_, desired) ->
                    task {
                        let! changed =
                            syncModel client options (resolveKnowledge knowledgeIds desired)

                        return if changed then count + 1 else count
                    })
                0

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
