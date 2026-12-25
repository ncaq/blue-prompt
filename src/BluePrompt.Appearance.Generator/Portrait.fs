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
let defaultDirectory () : IAbsoluteDirectoryPath =
    Cache.directory directoryVariable "appearance"

/// 見た目1つ分の作業ディレクトリ。nameは姿の名前(Roster.Figure.Name)。
let workDirectory (directory: IAbsoluteDirectoryPath) (name: string) : IAbsoluteDirectoryPath =
    directory + Paths.parseRelativeDirectory name

/// 立ち絵を取る対象1つ。
type Target =
    {
        /// 作業ディレクトリの名前になる、姿を見分ける名前。`yuuka-track`
        Name: string
        /// 立ち絵のURLを持つ、生徒個別スキルのskill.json。
        SkillJson: IAbsoluteFilePath
        /// スタイルで姿の変わる衣装の、立ち絵を取るスタイルのタブのラベル。
        /// スタイルで姿の変わらない衣装ではNone。
        Style: string option
    }

/// 生徒の一覧から、立ち絵を取る対象を導く。並びは生徒の一覧の姿の順のまま。
/// rootはリポジトリのルート。
let targets (root: IAbsoluteDirectoryPath) (students: Roster.Student list) : Target list =
    Roster.figures students
    |> List.map (fun figure ->
        { Name = figure.Name
          SkillJson = root + Roster.studentSkillDirectory figure.Student + SkillFile.skillJson
          Style = figure.Style })

/// 立ち絵のURLを読むskill.jsonが無かった時の、そのパス。
exception SkillJsonNotFound of file: IAbsoluteFilePath with
    override this.Message =
        $"生徒個別スキルのskill.jsonがありません: %s{this.file.PathDisplay}\n"
        + "`blue-prompt wikiru all --root .`で生成してください。"

/// skill.jsonの基本情報に立ち絵が無かった時の、wikiruのページ名。
exception PortraitNotFound of pageName: string with
    override this.Message = $"%s{this.pageName}: 基本情報に立ち絵の画像がありません。"

/// 生徒の一覧が挙げたスタイルが、skill.jsonの基本情報のスタイルに無かった時の、wikiruのページ名とタブのラベル。
exception StyleNotFound of pageName: string * style: string with
    override this.Message =
        $"%s{this.pageName}: 基本情報に「%s{this.style}」のスタイルがありません。"
        + "wikiruのタブのラベルが変わったなら、生徒の一覧のスタイルを直してください。"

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
        | Container content -> firstImage content
        | _ -> None)

/// 基本情報の節の見出し。
[<Literal>]
let private basicTitle = "基本情報"

/// プロフィールの表で、立ち絵の行に付いている列名。
[<Literal>]
let private portraitLabel = "画像"

/// スタイルの並びから、styleのラベルのスタイルを選ぶ。
/// styleがNoneなら、先頭のスタイルを選ぶ。先頭のスタイルが、そのページの名前になっている姿である。
/// スタイルで姿の変わらない衣装は、どのスタイルも同じ姿なので、ページの名前の姿の画像を取ればよい。
let private selectStyle
    (pageName: string)
    (style: string option)
    (labelOf: 'Style -> Inline list)
    (styles: 'Style list)
    : 'Style option =
    match style with
    | None -> List.tryHead styles
    | Some label ->
        match
            styles
            |> List.tryFind (fun candidate -> trimmedText (labelOf candidate) = label)
        with
        | Some found -> Some found
        | None -> raise (StyleNotFound(pageName, label))

/// 汎用の木のままの基本情報の、プロフィールの表の行から、pickが最初に見付けたものを返す。
/// スタイルごとのタブに分かれた基本情報を専用の型で読めなかったページのために、
/// スタイルのタブの中身まで降りる。
let rec private pickRow
    (select: (Inline list * Block list) list -> (Inline list * Block list) option)
    (pick: Part list -> Uri option)
    (blocks: Block list)
    : Uri option =
    blocks
    |> List.tryPick (fun block ->
        match block with
        | Items groups -> groups |> List.tryPick (fun group -> group.Items |> List.tryPick pick)
        | Tabs panels -> select panels |> Option.bind (snd >> pickRow select pick)
        | _ -> None)

/// 衣装の基本情報から、styleのスタイルの姿の画像を探す。
/// 基本情報を専用の型で読めたページではfromBasicで探す。
/// スタイルごとのタブに分かれた基本情報では、styleのスタイルの中身から探す。
/// 読めなかったページでは汎用の木のまま行をfromRowで探す。
let private fromBasicSection
    (fromBasic: Costume.BasicInformation -> Uri option)
    (fromRow: Part list -> Uri option)
    (style: string option)
    (costume: Costume.Costume)
    : Uri option =
    /// 節の中身から探す。styleは、まだ選んでいないスタイルのラベル。
    let rec fromContent (style: string option) (content: Costume.Content) : Uri option =
        match content, style with
        | Costume.Basic basic, None -> fromBasic basic
        // 生徒の一覧がスタイルを挙げているのに、ページの基本情報がスタイルに分かれていない。
        | Costume.Basic _, Some label -> raise (StyleNotFound(costume.PageName, label))
        | Costume.Styled(_, styles, _), _ ->
            selectStyle
                costume.PageName
                style
                (fun (candidate: Costume.Style) -> candidate.Name)
                styles
            |> Option.bind (fun selected -> fromContent None selected.Content)
        // 汎用の木のまま持つ基本情報も、スタイルを選ぶにはタブが要る。
        // タブが無いのに最初の画像の行を取ると、全てのスタイルの姿が同じ立ち絵になる。
        | Costume.Other(blocks, _), Some label when
            not (
                blocks
                |> List.exists (fun block ->
                    match block with
                    | Tabs _ -> true
                    | _ -> false)
            )
            ->
            raise (StyleNotFound(costume.PageName, label))
        | Costume.Other(blocks, _), _ ->
            pickRow (selectStyle costume.PageName style fst) fromRow blocks
        | _ -> None

    costume.Sections
    |> List.tryPick (fun section ->
        if trimmedText section.Title = basicTitle then
            fromContent style section.Content
        else
            None)

/// 衣装から、styleのスタイルの姿の立ち絵のURLを取り出す。
/// 立ち絵は基本情報のプロフィールの表が専用の欄として持つ。
/// 汎用の木では、列名が「画像」の値だけからなる行が立ち絵である。
/// 同じ表にあるちびキャラや、他の節の武器のアイコンとは別の欄なので、取り違えない。
let url: string option -> Costume.Costume -> Uri option =
    fromBasicSection (fun basic -> basic.Portrait |> Option.bind firstImage) (fun row ->
        match row with
        | [ Value(label, content) ] when label = portraitLabel -> firstImage content.Inlines
        | _ -> None)

/// プロフィールの表で、ちびキャラの行の見出しになっている文字。
[<Literal>]
let private chibiKey = "ちびキャラ"

/// 衣装から、styleのスタイルの姿のちびキャラのURLを取り出す。ちびキャラを持たない衣装ではNone。
/// ちびキャラは、基本情報のプロフィールの表の「ちびキャラ」の項目が持つ。
/// 立ち絵とは画風の違う、同じ衣装の公式の画像で、立ち絵の1枚では紛らわしい所を確かめる資料になる。
let chibiUrl: string option -> Costume.Costume -> Uri option =
    fromBasicSection
        (fun basic ->
            basic.Profile
            |> List.tryPick (fun entry ->
                if trimmedText entry.Key = chibiKey then
                    firstImage entry.Value
                else
                    None))
        (fun row ->
            match row with
            | Key key :: values when trimmedText key.Inlines = chibiKey ->
                values
                |> List.tryPick (fun part ->
                    match part with
                    | Value(_, content) -> firstImage content.Inlines
                    | Key _ -> None)
            | _ -> None)

/// 取ってくる画像の種類。
[<Struct>]
type Kind =
    /// 立ち絵。
    | Standing
    /// ちびキャラ。
    | Chibi

/// 画像のファイルの、拡張子を除いた名前。
let private stem (kind: Kind) : string =
    match kind with
    | Standing -> "portrait"
    | Chibi -> "chibi"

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
let fileName
    (kind: Kind)
    (source: Uri)
    (mediaType: string)
    (content: byte array)
    : IRelativeFilePath =
    match extension content with
    | Some extension -> Paths.parseRelativeFile (stem kind + extension)
    | None -> raise (PortraitFormatUnsupported(source, mediaType))

/// 作業ディレクトリにある取得済みの画像。無ければNone。
let existing
    (kind: Kind)
    (directory: IAbsoluteDirectoryPath)
    (name: string)
    : IAbsoluteFilePath option =
    let work = workDirectory directory name

    if work.Exists then
        work.GetChildFiles $"%s{stem kind}.*" |> Seq.tryHead
    else
        None

/// 画像1つの結果。
[<Struct>]
type Outcome =
    /// wikiruから取って保存した。
    | Fetched
    /// 取得済みだったので取りに行かなかった。
    | Skipped
    /// その衣装のページが持っていなかった。ちびキャラにだけ起きる。
    | Absent

/// 対象1つの結果。
[<Struct>]
type Outcomes = { Portrait: Outcome; Chibi: Outcome }

/// skill.jsonを衣装として読む。
let private readCostume (target: Target) : Task<Costume.Costume> =
    task {
        if not target.SkillJson.Exists then
            raise (SkillJsonNotFound target.SkillJson)

        let! json = File.ReadAllTextAsync target.SkillJson.PathExport
        return JsonCodec.deserialize<Costume.Costume> json
    }

/// 画像を1つ取って、作業ディレクトリへ保存する。
/// 途中で失敗した時に壊れたファイルが取得済みとして残らないように、
/// 別の名前で書き終えてから画像の名前へ移す。
let private download
    (http: HttpClient)
    (directory: IAbsoluteDirectoryPath)
    (name: string)
    (kind: Kind)
    (source: Uri)
    : Task<unit> =
    task {
        let work = workDirectory directory name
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
        let file = work + fileName kind source mediaType bytes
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
///
/// 立ち絵と一緒に、ちびキャラも取る。
/// 立ち絵は全ての衣装が持つはずのものなので、無ければ止まる。
/// ちびキャラは持たない衣装があっても構わないので、無ければ無かったことだけを結果に残して進む。
let refresh
    (http: HttpClient)
    (directory: IAbsoluteDirectoryPath)
    (progress: Target -> Outcomes -> unit)
    (targets: Target list)
    : Task<(Target * Outcomes) list> =
    /// 画像を1つ取る。取得済みなら取りに行かず、URLが無ければ無かったことを返す。
    let fetch (target: Target) (kind: Kind) (source: Uri option) : Task<Outcome> =
        task {
            match existing kind directory target.Name, source with
            | Some _, _ -> return Skipped
            | None, None -> return Absent
            | None, Some source ->
                do! download http directory target.Name kind source
                return Fetched
        }

    /// 立ち絵のURL。立ち絵の無い衣装は、ページの読み方が合っていないので止める。
    let portraitUrl (target: Target) (costume: Costume.Costume) : Uri option =
        match url target.Style costume with
        | None -> raise (PortraitNotFound costume.PageName)
        | source -> source

    targets
    |> Tasks.mapSequential
        (fun target ->
            task {
                let present (kind: Kind) : bool =
                    (existing kind directory target.Name).IsSome

                // どちらも取得済みなら、skill.jsonも読まない。
                if present Standing && present Chibi then
                    return { Portrait = Skipped; Chibi = Skipped }
                else
                    let! costume = readCostume target
                    let! portrait = fetch target Standing (portraitUrl target costume)
                    let! chibi = fetch target Chibi (chibiUrl target.Style costume)
                    return { Portrait = portrait; Chibi = chibi }
            })
        progress
