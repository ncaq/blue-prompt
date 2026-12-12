/// 立ち絵の取得。
/// 生徒個別スキルのskill.jsonが持つ立ち絵のURLから画像を取り、
/// 見た目ごとの作業ディレクトリへ置く。
///
/// 立ち絵は、画像を読めるLLMに見た目を文章で書かせる時の入力になる。
/// 作業ディレクトリには、この後の段階がモデルごとの出力も置く。
/// どれも取り直しや作り直しができるものなので、リポジトリではなくキャッシュの下に置く。
///
/// wikiruへ取りに行くのはrefreshだけで、取得済みの立ち絵は取り直さない。
/// 取り直したい時は、作業ディレクトリの立ち絵のファイルを消してから実行する。
module BluePrompt.Appearance.Generator.Portrait

open System
open System.IO
open System.Net.Http
open System.Threading.Tasks
open Singulink.IO
open BluePrompt
open BluePrompt.Article

/// 作業ディレクトリを置くディレクトリを上書きする環境変数の名前。
[<Literal>]
let directoryVariable = "BLUE_PROMPT_APPEARANCE_WORK"

/// 作業ディレクトリを置くディレクトリ。
/// 環境変数で指していればそこを、無ければXDG Base Directoryのキャッシュの下を使う。
let defaultDirectory () : IAbsoluteDirectoryPath =
    Cache.directory directoryVariable "appearance"

/// 見た目1つ分の作業ディレクトリ。nameは対象の名前(Roster.slug)。
let workDirectory (directory: IAbsoluteDirectoryPath) (name: string) : IAbsoluteDirectoryPath =
    directory + Paths.parseRelativeDirectory name

/// 立ち絵を取る対象1つ。
type Target =
    {
        /// 作業ディレクトリの名前になる、対象を見分ける名前。`yuuka-track`
        Name: string
        /// 立ち絵のURLを持つ、生徒個別スキルのskill.json。
        SkillJson: IAbsoluteFilePath
    }

/// 生徒の一覧から、立ち絵を取る対象を導く。並びは生徒の一覧の順のまま。
/// rootはリポジトリのルート。
let targets (root: IAbsoluteDirectoryPath) (students: Roster.Student list) : Target list =
    students
    |> List.map (fun student ->
        { Name = Roster.slug student
          SkillJson = root + Roster.studentSkillDirectory student + SkillFile.skillJson })

/// 立ち絵のURLを読むskill.jsonが無かった時の、そのパス。
exception SkillJsonNotFound of file: IAbsoluteFilePath with
    override this.Message =
        $"生徒個別スキルのskill.jsonがありません: %s{this.file.PathDisplay}\n"
        + "`blue-prompt wikiru all --root .`で生成してください。"

/// skill.jsonの基本情報に立ち絵が無かった時の、wikiruのページ名。
exception PortraitNotFound of pageName: string with
    override this.Message = $"%s{this.pageName}: 基本情報に立ち絵の画像がありません。"

/// 立ち絵として取ってきた中身が、画像として扱える形式ではなかった時の、URLと応答が申告したメディアタイプ。
/// 応答がメディアタイプを持たなかった時は空文字になる。
exception PortraitFormatUnsupported of url: Uri * mediaType: string with
    override this.Message =
        "立ち絵として取ってきた中身が画像ではありません。"
        + $"応答のメディアタイプ: 「%s{this.mediaType}」 %s{this.url.AbsoluteUri}"

/// 立ち絵の取得が失敗の応答で返ってきた時の、URLとステータスコード。
exception RequestError of url: Uri * status: int with
    override this.Message = $"立ち絵を取得できませんでした: %d{this.status} %s{this.url.AbsoluteUri}"

/// 並びの中の最初の画像の場所。入れ子まで降りる。
let rec private firstImage (inlines: Inline list) : Uri option =
    inlines
    |> List.tryPick (fun inlineNode ->
        match inlineNode with
        | Image(_, source) -> Some source
        | Strong content
        | Emphasis content
        | Strikethrough content
        | Link(_, content) -> firstImage content
        | Text _
        | Ruby _
        | FootnoteReference _
        | LineBreak -> None)

/// 基本情報の節の見出し。
[<Literal>]
let private basicTitle = "基本情報"

/// プロフィールの表で、立ち絵の行に付いている列名。
[<Literal>]
let private portraitLabel = "画像"

/// 汎用の木のままの基本情報から、最初の立ち絵のURLを探す。
/// プロフィールの表の、列名が「画像」の値だけからなる行が立ち絵である。
/// 姿を切り替える生徒のページは、基本情報を姿ごとのタブに分けているので、タブの中身まで降りる。
/// 先頭のタブが、そのページの名前になっている姿である。
///
/// 2つ目以降のタブの姿の立ち絵は取らない。
/// 生徒の一覧が1つのページを1つの衣装として持っていて、姿ごとの対象の名前が無いための回避である。
/// 姿ごとに扱うようにする作業は https://github.com/ncaq/blue-prompt/issues/324 にある。
let rec private portraitInBlocks (blocks: Block list) : Uri option =
    blocks
    |> List.tryPick (fun block ->
        match block with
        | Items groups ->
            groups
            |> List.tryPick (fun group ->
                group.Items
                |> List.tryPick (fun row ->
                    match row with
                    | [ Value(label, content) ] when label = portraitLabel ->
                        firstImage content.Inlines
                    | _ -> None))
        | Tabs panels -> panels |> List.tryPick (snd >> portraitInBlocks)
        | _ -> None)

/// 衣装から立ち絵のURLを取り出す。
/// 立ち絵は基本情報のプロフィールの表が専用の欄として持つ。
/// 同じ表にあるちびキャラや、他の節の武器のアイコンとは別の欄なので、取り違えない。
///
/// 基本情報を専用の型で読めなかったページでは、汎用の木のままの基本情報から探す。
/// 姿を切り替える生徒のページがこれにあたる。
let url (costume: Costume.Costume) : Uri option =
    costume.Sections
    |> List.tryPick (fun section ->
        match section.Content with
        | Costume.Basic basic -> basic.Portrait |> Option.bind firstImage
        | Costume.Other(blocks, _) when (plainText section.Title).Trim() = basicTitle ->
            portraitInBlocks blocks
        | _ -> None)

/// 立ち絵のファイルの、拡張子を除いた名前。
[<Literal>]
let private stem = "portrait"

/// 中身の先頭のシグネチャから、画像の形式の拡張子を決める。画像と分からなければNone。
///
/// 形式は、URLからも応答のメディアタイプからも決めない。
/// wikiruの添付ファイルのURLには、`/attach2/....png`のようにパスが拡張子で終わる形と、
/// `?plugin=ref&page=...&src=....png`のようにファイルの名前をクエリに持つ形があり、
/// URLからは決められない。
/// メディアタイプは相手の申告で、エラーのページのような画像ではない中身に付いていても気付けない。
/// 中身そのものを見れば、取ってきたものが本当に画像なのかも一緒に確かめられる。
let extension (content: byte array) : string option =
    /// 中身のoffsetからが、signatureと一致するかどうか。
    let hasAt (offset: int) (signature: byte array) : bool =
        offset + signature.Length <= content.Length
        && content.AsSpan(offset, signature.Length).SequenceEqual signature

    let ascii (text: string) : byte array = Text.Encoding.ASCII.GetBytes text

    if hasAt 0 [| 0x89uy; 0x50uy; 0x4Euy; 0x47uy; 0x0Duy; 0x0Auy; 0x1Auy; 0x0Auy |] then
        Some ".png"
    elif hasAt 0 [| 0xFFuy; 0xD8uy; 0xFFuy |] then
        Some ".jpg"
    elif hasAt 0 (ascii "GIF87a") || hasAt 0 (ascii "GIF89a") then
        Some ".gif"
    // WebPはRIFFのコンテナで、先頭の4バイトの後に大きさの4バイトを挟んで形式の名前が来る。
    elif hasAt 0 (ascii "RIFF") && hasAt 8 (ascii "WEBP") then
        Some ".webp"
    else
        None

/// 取ってきた中身から、保存するファイルの名前を決める。
/// 画像を読む側が形式を拡張子から決めるので、画像と分からない中身なら止める。
/// mediaTypeは応答が申告したメディアタイプで、止めた時の報告にだけ使う。
let fileName (source: Uri) (mediaType: string) (content: byte array) : IRelativeFilePath =
    match extension content with
    | Some extension -> Paths.parseRelativeFile (stem + extension)
    | None -> raise (PortraitFormatUnsupported(source, mediaType))

/// 作業ディレクトリにある取得済みの立ち絵。無ければNone。
let existing (directory: IAbsoluteDirectoryPath) (name: string) : IAbsoluteFilePath option =
    let work = workDirectory directory name

    if work.Exists then
        work.GetChildFiles $"%s{stem}.*" |> Seq.tryHead
    else
        None

/// 対象1つの結果。
[<Struct>]
type Outcome =
    /// wikiruから取って保存した。
    | Fetched
    /// 取得済みだったので取りに行かなかった。
    | Skipped

/// skill.jsonを読んで立ち絵のURLを取り出す。
let private readUrl (target: Target) : Task<Uri> =
    task {
        if not target.SkillJson.Exists then
            raise (SkillJsonNotFound target.SkillJson)

        let! json = File.ReadAllTextAsync target.SkillJson.PathExport
        let costume = JsonCodec.deserialize<Costume.Costume> json

        return
            url costume
            |> Option.defaultWith (fun () -> raise (PortraitNotFound costume.PageName))
    }

/// 立ち絵を1つ取って、作業ディレクトリへ保存する。
/// 途中で失敗した時に壊れたファイルが取得済みとして残らないように、
/// 別の名前で書き終えてから立ち絵の名前へ移す。
let private fetch
    (http: HttpClient)
    (directory: IAbsoluteDirectoryPath)
    (target: Target)
    : Task<unit> =
    task {
        let! source = readUrl target
        let work = workDirectory directory target.Name
        let partial = work + Paths.parseRelativeFile "download.partial"
        use! response = http.GetAsync source

        if not response.IsSuccessStatusCode then
            raise (RequestError(source, int response.StatusCode))

        let mediaType =
            response.Content.Headers.ContentType
            |> Option.ofObj
            |> Option.bind (fun contentType -> Option.ofObj contentType.MediaType)
            |> Option.defaultValue ""

        let! bytes = response.Content.ReadAsByteArrayAsync()
        let file = work + fileName source mediaType bytes
        work.Create()
        do! File.WriteAllBytesAsync(partial.PathExport, bytes)
        File.Move(partial.PathExport, file.PathExport, overwrite = true)
    }

/// 対象の立ち絵を先頭から順に取って保存する。
/// 取得済みの対象は取りに行かない。途中で止まっても、続きから再開できる。
///
/// 並べずに1件ずつ、前の応答を受け取り終えてから次を取りに行く。間隔は空けない。
/// 同じHttpClientを使い回すので、接続は張り直さずに再利用される。
/// 取るのは静的な画像で、相手の応答の速さがそのまま取得の速さの上限になるため。
/// progressは1件終わるたびに呼ばれる。
let refresh
    (http: HttpClient)
    (directory: IAbsoluteDirectoryPath)
    (progress: Target -> Outcome -> unit)
    (targets: Target list)
    : Task<(Target * Outcome) list> =
    task {
        let results = ResizeArray()

        for target in targets do
            let! outcome =
                task {
                    if (existing directory target.Name).IsSome then
                        return Skipped
                    else
                        do! fetch http directory target
                        return Fetched
                }

            progress target outcome
            results.Add(target, outcome)

        return List.ofSeq results
    }
