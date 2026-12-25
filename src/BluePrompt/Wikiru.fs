/// ブルーアーカイブ攻略有志Wiki(bluearchive.wikiru.jp)固有のページ取得とナレッジ化。
/// 取得したDOMを記事の木へ読み、節の後始末と選別を木の上で済ませて、最後にMarkdownへ書き出す。
/// 記事の木への読み方と後始末はWikiruArticleに置く。
/// 生徒個別ページは、記事の木をさらに節ごとの専用の型へ読んでから書き出す。
/// そのSKILL.mdの組み立てはCostumeSkillに置く。
/// キャラ呼称表と学校別キャラクター一覧とキャラクター一覧は、記事の木を通さずDOMからレコードへ読む。
module BluePrompt.Wikiru

open System
open System.Threading.Tasks
open AngleSharp.Dom
open Singulink.IO
open XParsec
open XParsec.CharParsers
open BluePrompt.Article
open BluePrompt.WikiruArticle

/// wikiruのページ名から記事URLを組み立てる。
let pageUri (pageName: string) : Uri =
    Uri $"https://bluearchive.wikiru.jp/?%s{Uri.EscapeDataString pageName}"

/// 生徒個別ページからナレッジとして残すセクションの見出し。
/// ゲーム内外の事実を載せているセクションだけを列挙するホワイトリスト。
/// 「小ネタ」はゲーム内外の事実のまとめで、事実には著作権が発生しないため、
/// 他の事実セクションと同じ扱いで残す(plugins/jp-wikiru-bluearchive/README.md)。
/// 「ゲームにおいて」「運用考察」などのwiki独自の解説・考察は
/// 著作権方針によりそのままの形では置かないため、
/// 列挙されていないセクションは落ちる。
let studentSectionTitles: string list =
    [ "基本情報"; "スキル"; "固有武器"; "愛用品"; "能力解放"; "絆ランクボーナス"; "絆ストーリー"; "ボイス"; "小ネタ" ]

/// 生徒個別ページからrole-playスキルの参照として残すセクションの見出し。
/// 人格と話し方を示す基本情報とボイスに、
/// 衣装ごとの出来事や人柄を伝える小ネタを加えて残し、
/// 性能データの参照はjp-wikiru-bluearchive側のスキルに任せる。
/// 絆ストーリーはタイトルと報酬の表、メモリアルロビーはBGMとスタッフの表しか持たず、
/// タイトルだけでは中身の作り話を誘うため外している。
let rolePlaySectionTitles: string list = [ "基本情報"; "ボイス"; "小ネタ" ]

/// プレイアブルではない登場人物のページからナレッジとして残すセクションの見出し。
/// 生徒個別ページと同じ形のページが多いので生徒のホワイトリストを土台にして、
/// 生徒のページには無い事実のセクションだけを足す。
/// アロナとプラナとソラはゲーム内のボイスを「ボイス集」の節に持つ。
/// カイテンジャーは5人で1ページで、メンバーごとのプロフィールと紹介文がそれぞれ1つの節になっている。
/// 「公式ツイッターの紹介」は埋め込みのツイートだけで、読んでもツイートのURLしか残らないため含めない。
let unplayableSectionTitles: string list =
    studentSectionTitles
    @ [ "ボイス集"; "カイテンレッド"; "カイテンブラック"; "カイテングリーン"; "カイテンイエロー"; "カイテンピンク" ]

/// 節の中身から、「入手方法」の小見出しから先(入手方法・ステータス・装備)を切り落とす。
/// role-playの参照に要るのはプロフィールと紹介文だけで、性能データはrole-playには使わないため。
/// 「入手方法」はプロフィールの表を横断する見出しセルの行で、節の見出しにはならない。
/// 基本情報をタブで切り替えるページでは、それぞれのタブの中身で同じように切り落とす。
/// 基本情報を専用の型で読めたページでは型の上で落とすので、
/// これは汎用の木のまま持っている節のための規則である。
let rec private trimGameplayBlocks (blocks: Block list) : Block list =
    let isAcquisition (block: Block) : bool =
        match block with
        | Caption content -> trimmedText content = "入手方法"
        | _ -> false

    blocks
    |> List.takeWhile (isAcquisition >> not)
    |> List.map (fun block ->
        match block with
        | Tabs panels ->
            Tabs(panels |> List.map (fun (label, inner) -> label, trimGameplayBlocks inner))
        | _ -> block)

/// 生徒個別ページから、role-playの参照に要る部分だけを残す。
/// 節はrolePlaySectionTitlesに載っているものだけを残す。
/// 基本情報はプロフィールと紹介文までを残し、入手方法以降の性能データを落とす。
/// 専用の型で読めた基本情報は型の上で落とし、
/// スタイルごとのタブに分かれた基本情報では、それぞれのスタイルの中身で同じように落とす。
/// 読めずに汎用の木のまま持っている節は、木の上の規則で同じ所を落とす。
/// 生徒個別スキルと同じ読み方の型から作るので、
/// role-playのためにページを読み直す必要は無い。
let rolePlayCostume (costume: Costume.Costume) : Costume.Costume =
    let rec trim (content: Costume.Content) : Costume.Content =
        match content with
        | Costume.Basic basic ->
            Costume.Basic
                { basic with
                    Acquisition = []
                    Status = []
                    Equipment = []
                    Supplement = [] }
        | Costume.Styled(lead, styles, trail) ->
            Costume.Styled(
                lead,
                styles
                |> List.map (fun style ->
                    { style with
                        Content = trim style.Content }),
                // タブの後ろには、全てのスタイルに共通する入手方法が置かれることがある。
                trimGameplayBlocks trail
            )
        | Costume.Other(blocks, reason) -> Costume.Other(trimGameplayBlocks blocks, reason)
        | _ -> content

    { costume with
        Sections =
            costume.Sections
            |> List.choose (fun section ->
                if List.contains (trimmedText section.Title) rolePlaySectionTitles then
                    Some
                        { section with
                            Content = trim section.Content }
                else
                    None) }

/// 生徒個別ページの型から、role-playの参照として書き出す記事の木を作る。
/// 中身はrolePlayCostumeで残した部分で、落とした節だけが参照していた脚注は残さない。
let rolePlayArticle (costume: Costume.Costume) : Article =
    pruneFootnotes (CostumeWriter.toArticle (rolePlayCostume costume))

/// 記事をMarkdownへ書き出す。残った本文から参照されている脚注の定義だけを末尾に置く。
let render (article: Article) : string =
    MarkdownWriter.render (pruneFootnotes article)

/// 出典のリンクの表示名。
/// 表示するページ名はクエリのパーセントデコードで復元し、
/// クエリの無いURLはページ名を復元できないのでURL全体を表示名にする。
let private sourceTitle (source: Uri) : string =
    let pageName =
        match source.Query.TrimStart '?' with
        | Str.NullOrEmpty -> source.AbsoluteUri
        | Str.NonEmpty query -> Uri.UnescapeDataString query

    $"%s{pageName} - ブルーアーカイブ(ブルアカ)攻略有志Wiki"

/// 出典URLからナレッジファイル先頭に付ける出典の表記を組み立てる。
/// リンクには渡されたURLをそのまま使い、ページ名を経由した再エンコードの往復をしない。
/// Uri.ToStringはパーセントエンコードを解いた表示用文字列を返すため、リンクにはAbsoluteUriを使う。
let sourceHeader (source: Uri) : string =
    $"出典: [%s{sourceTitle source}](%s{source.AbsoluteUri})\n\n"

/// sourceHeaderと同じ出典の行を、記事の木の段落として作る。
/// 記事の木から書き出す本文の中へ出典を置く時に使う。
let sourceBlock (source: Uri) : Block =
    Paragraph [ Text "出典: "; Link(source, [ Text(sourceTitle source) ]) ]

/// sourceHeaderが組み立てる出典の行。リンクのURLを返す。
/// 生成したファイルから出典を読み戻す側が、書く側と同じ場所で形を知るためにここへ置く。
let sourceLine: Parse.TextParser<string> = pstring "出典: " >>. Markdown.inlineLink

/// ページ名からナレッジファイル先頭に付ける出典の表記を組み立てる。
let knowledgeHeader (pageName: string) : string = sourceHeader (pageUri pageName)

/// wikiruのページをスナップショットから読み、
/// 編集リンクを片付けてノイズを除いたDOMをactionへ渡してその結果を返す。
/// ネットワークへは取りに行かない。取りに行くのはrefreshPagesだけ。
let private readPage (noise: string list) (pageName: string) (action: IDocument -> 'T) : Task<'T> =
    Page.read (pageUri pageName) (fun document ->
        WikiruDom.resolveEditLinks document
        WikiruDom.removeNoise noise document
        action document)

/// wikiruの記事ページをスナップショットから読んで、整えた記事の木にする。
let readArticlePage (noise: string list) (pageName: string) : Task<Article> =
    task {
        let! article = readPage noise pageName readArticle
        return prepare article
    }

/// wikiruの記事をMarkdown化し、出典ヘッダ付きのナレッジファイルとして書き出す。
/// スキルが参照するリファレンスファイルの生成の入口。
/// 整形は掛けず、書き出したパスを返す。
let writeKnowledge
    (pageName: string)
    (outputPath: IAbsoluteFilePath)
    : Task<IAbsoluteFilePath list> =
    task {
        let! article = readArticlePage WikiruDom.articleNoise pageName
        do! Files.writeText outputPath (knowledgeHeader pageName + render article)
        return [ outputPath ]
    }

/// wikiruの記事を記事の木として読み、Markdownへ書き出す前の構造をJSONで書き出す。
/// ノイズの組や読み方を調整する時に、解釈した構造を確認するための入口。
let writeArticleJson (pageName: string) (outputPath: IAbsoluteFilePath) : Task<unit> =
    task {
        let! article = readArticlePage WikiruDom.articleNoise pageName
        do! Files.writeText outputPath (JsonCodec.serialize article)
    }

/// wikiruの生徒個別ページをスナップショットから読み、指定した見出しの節だけを生徒個別ページの型として読む。
/// 専用の型で読もうとして読めなかった節は、ページ名と節と理由を標準エラーへ出す。
/// その節も汎用の木のまま書き出されるので生成は止めないが、
/// 型を緩めるか汎用のままにするかを決められるように知らせる。
/// wiki側の表が崩れているページでは、直されるまで出続ける。
/// 例えば`ミチル（ドレス）`のステータスの表は、1行に3つの項目が入っている。
let readCostume
    (noise: string list)
    (titles: string list)
    (pageName: string)
    : Task<Costume.Costume> =
    task {
        let! article = readArticlePage noise pageName

        let costume =
            CostumeReader.read pageName (pageUri pageName) (selectSections titles article)

        for section, reason in Costume.unreadSections costume do
            eprintfn $"専用の型で読めなかった節があります: %s{pageName}の%s{section}: %s{reason}"

        return costume
    }

/// wikiruの生徒個別ページを生徒個別ページの型として読み、その構造をJSONで書き出す。
/// 節が専用の型に入っているかを確認するための入口。
let writeCostumeJson (pageName: string) (outputPath: IAbsoluteFilePath) : Task<unit> =
    task {
        let! costume = readCostume WikiruDom.costumeNoise studentSectionTitles pageName
        do! Files.writeText outputPath (JsonCodec.serialize costume)
    }

/// 一覧のページを構造化データへパースし、
/// LLM参照用のreference.mdと機械読み出し用のJSONを一度の読み出しから書き出す。
/// JSONをリポジトリへ併置することで、
/// 後段の生成処理がwikiruへ再アクセスせずに一覧を読み出せるようにする。
/// documentは出典のURLとレコードの列から、JSONに書く値を作る。
let private writeReference
    (parse: IDocument -> 'Entry list)
    (toMarkdown: 'Entry list -> string)
    (document: string -> 'Entry list -> 'Document)
    (pageName: string)
    (markdownPath: IAbsoluteFilePath)
    (jsonPath: IAbsoluteFilePath)
    : Task<IAbsoluteFilePath list> =
    task {
        let! entries = readPage WikiruDom.structuredNoise pageName parse
        do! Files.writeText markdownPath (knowledgeHeader pageName + toMarkdown entries)

        do!
            Files.writeText
                jsonPath
                (JsonCodec.serialize (document (pageUri pageName).AbsoluteUri entries))

        return [ markdownPath; jsonPath ]
    }

/// キャラ呼称表のreference.mdとJSONを書き出す。整形は掛けず、書き出したパスを返す。
let writeAppellation
    : string -> IAbsoluteFilePath -> IAbsoluteFilePath -> Task<IAbsoluteFilePath list> =
    writeReference Appellation.parse Appellation.toReferenceMarkdown (fun source entries ->
        ({ Source = source; Entries = entries }: Appellation.Document))

/// wikiruのキャラクター一覧ページを読んで、並んでいる生徒個別ページのページ名をJSONへ書き出す。
/// 整形は掛けず、書き出したパスを返す。
/// LLMが引く資料ではなくマニフェストの漏れの確認の入力なので、reference.mdは書かない。
let writeCharacterList
    (pageName: string)
    (jsonPath: IAbsoluteFilePath)
    : Task<IAbsoluteFilePath list> =
    task {
        let! pages = readPage WikiruDom.structuredNoise pageName CharacterList.parse

        let document: CharacterList.Document =
            { Source = (pageUri pageName).AbsoluteUri
              Pages = pages }

        do! Files.writeText jsonPath (JsonCodec.serialize document)
        return [ jsonPath ]
    }

/// wikiruのページを取りに行き、スナップショットのそのページだけを更新する。
/// 他のページはそのまま残る。
let refreshPages (pageNames: string list) : Task<unit> =
    Page.refreshPages (Page.defaultSettings ()) (pageNames |> List.map pageUri)

/// wikiruのページを取りに行き、スナップショットをそのページだけを持つものへ丸ごと取り直す。
let refreshAllPages (pageNames: string list) : Task<unit> =
    Page.refreshAll (Page.defaultSettings ()) (pageNames |> List.map pageUri)

/// 学校別キャラクター一覧のreference.mdとJSONを書き出す。整形は掛けず、書き出したパスを返す。
let writeSchool: string -> IAbsoluteFilePath -> IAbsoluteFilePath -> Task<IAbsoluteFilePath list> =
    writeReference School.parse School.toReferenceMarkdown (fun source entries ->
        ({ Source = source; Entries = entries }: School.Document))
