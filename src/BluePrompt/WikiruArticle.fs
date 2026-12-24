/// wikiruのページのDOMを記事の木として読み、ナレッジとして読める形へ整える。
/// 脚注とタブとリンクのような、wikiruのマークアップの読み方と、
/// 本文ではない行や節の後始末と、h2の見出しでの節の選別を持つ。
module BluePrompt.WikiruArticle

open System
open AngleSharp.Dom
open XParsec
open XParsec.Parsers
open XParsec.CharParsers
open BluePrompt.Article

/// 記事の本文(#body)が無かった時の取得元のURL。
/// サイト側の構造変更で本文を見失った可能性が高く、空のナレッジによる上書きを防ぐために止める。
exception BodyNotFound of url: string

/// 脚注のアンカーからラベルを読む。脚注のアンカーでなければNone。
/// wikiruの脚注は本文中の参照も#noteの定義も「*1」の文字を持つa.note_superで、
/// 番号をラベルにする。
/// Markdownへ書いた「*1」を読み直す作りだと、直後に続く数字まで番号として吸い込むため、
/// 要素として読める時点でラベルを確定させる。
let private footnoteLabel (element: IElement) : string option =
    if element.LocalName = "a" && element.ClassList.Contains "note_super" then
        Str.tryNonEmpty (element.TextContent.Trim().TrimStart '*')
    else
        None

/// タブの入れ物を、ラベルと中身の組の並びとして読む。タブの入れ物でなければNone。
/// wikiruのタブは、idが「tabs」で始まるdivの直下に、
/// ラベルのリンクを並べたulと、リンクの先のidを持つ中身のdivを置いている。
/// そのまま読むと、ラベルの箇条書きの後ろへ全てのタブの中身が区切り無く続いて、
/// どこからがどのタブの中身なのかが分からなくなる。
let private tabs (element: IElement) (read: INode list -> Block list) : Block list option =
    let isContainer =
        element.LocalName = "div"
        && not (isNull element.Id)
        && element.Id.StartsWith("tabs", StringComparison.Ordinal)

    let panels =
        if isContainer then
            element.Children
            |> Seq.filter (fun child -> child.LocalName = "ul")
            |> Seq.collect _.QuerySelectorAll("li > a[href^='#']")
            |> Seq.choose (fun anchor ->
                let target = (anchor.GetAttribute "href").TrimStart '#'

                element.Children
                |> Seq.tryFind (fun child -> child.Id = target)
                |> Option.map (fun panel ->
                    [ Text(anchor.TextContent.Trim()) ], read (Seq.toList panel.ChildNodes)))
            |> Seq.toList
        else
            []

    match panels with
    | [] -> None
    | _ -> Some [ Tabs panels ]

/// wikiruの記事を読む時の、サイト固有の読み方。
let private htmlOptions: Html.Options =
    { Inline = fun element -> footnoteLabel element |> Option.map FootnoteReference
      Block = tabs }

/// 脚注の定義を#noteから読む。
/// wikiruの脚注定義は「アンカー、本文のspan、brの繰り返し」の並びなので、
/// アンカーから次のbrまでの兄弟ノードを本文として読む。
/// 区切りのbrが欠けたマークアップでも次の脚注を巻き込まないように、
/// 次の脚注アンカーでも読み終える。
let private readFootnotes (document: IDocument) : Footnote list =
    document.QuerySelectorAll "#note a.note_super"
    |> Seq.choose (fun anchor ->
        footnoteLabel anchor
        |> Option.map (fun label ->
            let nodes =
                (anchor :> INode)
                |> Seq.unfold (fun node ->
                    match node.NextSibling with
                    | null -> None
                    | :? IElement as element when element.LocalName = "br" -> None
                    | :? IElement as element when element.ClassList.Contains "note_super" -> None
                    | next -> Some(next, next))
                |> Seq.toList

            { Label = label
              Content = Html.inlines htmlOptions nodes }))
    |> Seq.filter (fun footnote -> not (isBlank footnote.Content))
    |> List.ofSeq

/// リンクを整理する。
///
/// - 文書と同じホストへのリンクは外して中身だけ残す。
///   サイト内の他ページへのリンクは数が多く本文を埋めてしまう。
///   他のサイトへのリンクは出典として辿れるように残す
/// - 同じURLの画像1つだけを包むリンクは外す。画像を原寸で開くためのリンクで、URLを繰り返すだけになる
/// - 埋め込みのツイートのように中身を持たないリンクは、何も指せない空のリンクになるため、URLを表示文字にする
let rec private tidyLinks (host: string) (inlines: Inline list) : Inline list =
    inlines
    |> List.collect (fun inlineNode ->
        match inlineNode with
        | Link(target, content) ->
            let content = tidyLinks host content

            if target.Host = host then
                content
            else
                match content with
                | [ Image(_, source) ] when source = target -> content
                | _ when isBlank content -> [ Link(target, [ Text target.AbsoluteUri ]) ]
                | _ -> [ Link(target, content) ]
        | _ -> [ mapContainer (tidyLinks host) inlineNode ])

/// ノイズを除いたDOMから、記事を記事の木として読む。
/// 本文(#body)をブロックとして、脚注(#note)を脚注の定義として読み、
/// サイトのヘッダ・サイドバー・フッタは読まない。
/// 脚注の無いページには#noteが無いので、#noteが無いことは正常として扱う。
/// 本文が無ければBodyNotFoundを送出する。
///
/// #bodyの後ろに続く兄弟ノードも本文として読む。
/// wikiの編集で閉じタグの順序を誤ると、余った`</div>`がHTMLのパーサに#bodyを閉じさせ、
/// それより後ろの節が#bodyの兄弟へ追い出される。
/// #bodyはページ全体を組むレイアウトのテーブルのセルに入っていて、
/// 余った`</div>`はセルの外までは閉じないので、追い出された節は#bodyと同じセルの中に残る。
/// 壊れていないページでは、同じセルの後ろには広告しか無く、広告はノイズとして既に除いてある。
/// 脚注の定義は別に読むので、兄弟に#noteが現れたらそこで読み終える。
let readArticle (document: IDocument) : Article =
    match document.QuerySelector "#body" with
    | null -> raise (BodyNotFound document.Url)
    | body ->
        let host =
            match Uri.TryCreate(document.BaseUri, UriKind.Absolute) with
            | true, uri -> uri.Host
            | _ -> ""

        let followingSiblings =
            (body :> INode)
            |> Seq.unfold (fun node ->
                match node.NextSibling with
                | null -> None
                | :? IElement as element when element.Id = "note" -> None
                | next -> Some(next, next))

        { Blocks =
            Seq.append body.ChildNodes followingSiblings
            |> Html.blocks htmlOptions
            |> mapInlines (tidyLinks host)
          Footnotes =
            readFootnotes document
            |> List.map (fun footnote ->
                { footnote with
                    Content = tidyLinks host footnote.Content }) }

/// 編集者向けの欄の案内だけの行か。
/// ページのテンプレートが置いていく「〜を書く欄です。」は、
/// 記事を書く人へ向けた欄の案内で、生徒についての事実ではない。
/// 行全体が案内であることを求めるため、手前に別の文を持つ行は残す。
let private isEditorNotice (line: string) : bool =
    /// 案内の文の中の1文字。句点で文が切れる。
    let withinSentence: Parse.TextParser<char> = satisfy (fun c -> c <> '。')

    Parse.startsWith (manyCharsTill withinSentence (pstring "を書く欄です。") .>> eof) line

/// 区切り文字だけの行か。
/// リンクを「/」で並べたナビゲーションは、並べた要素が落ちると区切り文字だけの行になる。
let private isSeparatorRemnant (line: string) : bool =
    Parse.startsWith (skipMany1 (anyOf "/、" >>. Parse.inlineSpaces) .>> eof) line

/// 立ち絵に添えられた、全体画像へのリンクの案内。
/// 元のページでは縮小画像を包む全体画像へのリンクの説明で、リンクを外した後は辿る先が無い。
[<Literal>]
let private fullImageCaption = "クリックで全体画像"

/// 本文ではない行を落とす。行は改行で区切る。
/// 表を読み解く前に掛けることで、落とした行を繋いだ読点が跡として残らないようにする。
let private dropNoiseLines (inlines: Inline list) : Inline list =
    let isNoise (line: Inline list) : bool =
        let text = trimmedText line

        not (hasImage line)
        && (text = fullImageCaption || isEditorNotice text || isSeparatorRemnant text)

    splitAtBreaks inlines |> List.filter (isNoise >> not) |> joinWithBreaks

/// 段落を、2つ以上続いた改行の所で分ける。
/// wikiruの本文は段落の要素を使わず、改行1つで行を、改行2つで段落を区切って書かれている。
/// 1つだけの改行は行の区切りとして段落の中へ残す。
/// 表のセルの中の改行は表示幅のための折り返しなので、ここへ来る前に読点の規則で繋がれている。
let private splitParagraphs (blocks: Block list) : Block list =
    /// 空の行で区切った行のまとまり。それぞれが1つの段落になる。
    /// 改行が2つ以上続いた所は、行へ分けると間に空の行が挟まる。
    let rec paragraphs (lines: Inline list list) : Inline list list list =
        match List.skipWhile List.isEmpty lines with
        | [] -> []
        | rest ->
            let paragraph, following = Lists.span (List.isEmpty >> not) rest
            paragraph :: paragraphs following

    blocks
    |> collectBlocks (fun block ->
        match block with
        | Paragraph inlines ->
            splitAtBreaks inlines
            |> paragraphs
            |> List.choose (fun lines ->
                let paragraph = joinWithBreaks lines

                if isBlank paragraph && List.isEmpty (footnoteReferences paragraph) then
                    None
                else
                    Some(Paragraph paragraph))
        | _ -> [ block ])

/// コメント欄の節か。
/// コメントそのものは後から読み込まれるので取得したHTMLには残らないが、
/// 投稿のルールを畳んで置いているページがあり、
/// 見出しだけを消すとルールの本文が直前の節の続きとして残ってしまうため、節ごと落とす。
let private isCommentSection (section: Section) : bool =
    let title = trimmedText section.Title
    title = "コメント" || title = "コメントフォーム"

/// 読んだ記事を、ナレッジとして読める形へ整える。
/// 何をどの順で施すかは以下の並びがそのまま示している。
///
/// - 本文ではない行を落とすのは表を読み解く前。読点の跡を残さないため
/// - 表を読み解くのは節の後始末より前。中身を失った節は、表を読み解いた後でないと決まらないため
/// - 本文の段落は改行の連なりで分ける。表のセルの中は読み解く時に1行へ繋がれていて、ここでは分かれない
/// - 最初の見出しより前は切り落とす。wikiruの記事は本文が最初の見出しから始まり、
///   それより前は関連ページへのナビゲーションや注意書きで、ナレッジには要らない。
///   見出しが無い文書はそのまま残す
let prepare (article: Article) : Article =
    let read =
        article.Blocks
        |> mapInlines dropNoiseLines
        |> Listing.analyze
        |> splitParagraphs
        |> outline

    let kept =
        read.Sections |> filterSections (isCommentSection >> not) |> dropEmptySections

    { article with
        Blocks =
            ofOutline
                { Preamble = if List.isEmpty read.Sections then read.Preamble else []
                  Sections = kept } }

/// h2見出しのホワイトリストで節を選別する。
/// h2の見出しがtitlesに載っている節だけを、h3以下の小見出しごと残す。
let selectSections (titles: string list) (article: Article) : Article =
    let read = outline article.Blocks

    { article with
        Blocks =
            ofOutline
                { read with
                    Sections =
                        read.Sections
                        |> filterSections (fun section ->
                            section.Level <> Costume.sectionLevel
                            || List.contains (trimmedText section.Title) titles) } }
