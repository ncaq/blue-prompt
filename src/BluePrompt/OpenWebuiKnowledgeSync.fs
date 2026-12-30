/// Knowledgeコレクションの同期。
/// 生成物から同期したい内容を読み、登録済みのファイルと名前で突き合わせて施す操作を決めてから、書き込む。
module BluePrompt.OpenWebuiKnowledgeSync

open System
open System.IO
open System.Net.Http
open System.Net.Http.Headers
open System.Net.Http.Json
open System.Threading.Tasks
open Singulink.IO
open BluePrompt.OpenWebuiApi

/// 登録済みのKnowledgeコレクション。
/// 引き当ては名前で行い、書き込むかどうかは説明だけで決める。
type Collection =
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

/// Knowledgeコレクション1つ分の、同期したい内容。
type DesiredKnowledge =
    {
        Form: OpenWebuiKnowledge.KnowledgeForm
        /// 登録するファイルの名前と中身。
        /// 中身をバイト列で持つのは、
        /// Open WebUIが差分の判定に使うハッシュが生バイト列に対するものだから。
        Files: (string * byte array) list
    }

/// open-webui knowledgeの生成物を読み込む。
/// 出力ディレクトリの直下にコレクションごとのディレクトリが並ぶ。
let readKnowledgeDirectory (directory: IAbsoluteDirectoryPath) : DesiredKnowledge list =
    directory.GetChildDirectories()
    |> Files.sortedByName
    |> List.map (fun collectionDirectory ->
        let formPath = collectionDirectory + OpenWebuiKnowledge.formFile

        if not formPath.Exists then
            raise (SyncError $"%s{formPath.PathDisplay}がありません")

        { Form = OpenWebuiKnowledge.ofJson (File.ReadAllText formPath.PathExport)
          Files =
            (collectionDirectory + OpenWebuiKnowledge.filesDirectory).GetChildFiles()
            |> Files.sortedByName
            |> List.map (fun path -> path.Name, File.ReadAllBytes path.PathExport) })

/// Open WebUIがアップロード時にmeta.file_hashへ入れる、生バイト列のSHA-256。
/// backend/open_webui/routers/files.pyが`hashlib.sha256(contents).hexdigest()`で計算しており、
/// 差分の判定に使えるように同じ値をこちらでも求める。
/// トップレベルのhashは抽出後のテキストに対するもので手元からは再現できないため使わない。
let private sha256Hex (bytes: byte array) : string =
    Convert.ToHexStringLower(Security.Cryptography.SHA256.HashData bytes)

/// アップロードするファイルのContent-Dispositionを、ファイル名を符号化せずに組み立てる。
///
/// MultipartFormDataContentへファイル名を渡すと、
/// 非ASCIIの名前は`filename`へMIMEの`=?utf-8?B?...?=`の形で入り、
/// 読める名前は`filename*`にだけ入る。
/// RFC 7578の4.2節はmultipart/form-dataで`filename*`を使うことを禁じていて、
/// Open WebUIが使うpython-multipartも`filename*`を読み捨てるため、
/// 日本語の名前が符号化されたまま登録されてしまう。
/// 登録済みの名前が生成物と食い違うと、同期のたびに取り除いて登録し直すことになり、
/// 中身が変わっていなくても埋め込みの計算を要求し続ける。
///
/// 値の書き出しに使う文字コードは、受け取る側のMultipartFormDataContentで指定する。
/// 引用符や改行を含む名前はFormatExceptionで止まる。
let private fileDisposition (fileName: string) : ContentDispositionHeaderValue =
    let disposition = ContentDispositionHeaderValue("form-data", Name = "file")
    // FileNameプロパティは非ASCIIの値を符号化するので、パラメータとして直に足す。
    disposition.Parameters.Add(NameValueHeaderValue("filename", $"\"%s{fileName}\""))
    disposition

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
        // 既定のLatin-1ではファイル名の日本語を書き出せないので、ヘッダーもUTF-8にする。
        use form =
            new MultipartFormDataContent(HeaderEncodingSelector = fun _ _ -> Text.Encoding.UTF8)

        let file = new ByteArrayContent(content)
        file.Headers.ContentType <- MediaTypeHeaderValue "text/markdown"
        file.Headers.ContentDisposition <- fileDisposition fileName
        form.Add file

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

/// Knowledgeコレクションを先頭から順に同期して、名前からidへの対応と、書き込んだコレクションの数を組み立てる。
/// 書き込んだ数はコレクションの単位で数える。
/// 作成したコレクションへのファイルの追加を、別の変更として二重に数えないため。
let syncKnowledgeCollections
    (client: HttpClient)
    (url: string)
    (existingByName: Map<string, Collection>)
    (knowledge: DesiredKnowledge list)
    : Task<Map<string, string> * int> =
    knowledge
    |> Tasks.foldSequential
        (fun (ids, changed) desired ->
            task {
                let existing = Map.tryFind desired.Form.Name existingByName
                let! id, collectionChanged = syncKnowledge client url existing desired

                return
                    Map.add desired.Form.Name id ids,
                    changed + (if collectionChanged then 1 else 0)
            })
        (Map.empty, 0)
