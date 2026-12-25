/// role-playスキルの本文の組み立て。
/// 1人分の中身をRolePlay型へ集めてから、本文を1回で書き出す。
/// 本文の骨格は全生徒で共通のテンプレート1つが持ち、
/// その決まった位置へ、
/// 生徒に固有の手書きの部分と、
/// 生徒個別スキルの型から作った衣装ごとの参照データと、
/// キャラ呼称表のJSONから読んだ事実と、
/// quote/へ手で置いた代表的な発言を差し込む。
/// 衣装ごとの参照データには、appearance/へ手で置いた見た目の文章と、
/// danbooruのタグから生成した見た目も載せる。
/// wikiruへもdanbooruへもアクセスせず、リポジトリへ併置した生成物だけで完結する。
module BluePrompt.RolePlay

open System
open System.IO
open System.Threading.Tasks
open Microsoft.FSharp.Reflection
open Singulink.IO
open BluePrompt.Appearance
open BluePrompt.Appearance.Type
open BluePrompt.Article

/// 生徒個別スキルのディレクトリに置いたskill.jsonから衣装を読む。
/// 衣装は演じる生徒の衣装違いのページそれぞれが1つになる。
/// role-play向けの切り出しは読む時ではなく書き出す時に掛ける。
let readCostume (path: IAbsoluteFilePath) : Task<Costume.Costume> =
    task {
        let! json = File.ReadAllTextAsync path.PathExport
        return JsonCodec.deserialize<Costume.Costume> json
    }

/// 見た目を持つ姿を、衣装から見分ける鍵。
/// 衣装はwikiruのページから読んだ値で、姿の名前を持たないので、ページ名とスタイルで見分ける。
type FigureKey =
    {
        /// 衣装のwikiruのページ名。
        Page: string
        /// スタイルで姿の変わる衣装の、スタイルのタブのラベル。スタイルで姿の変わらない衣装ではNone。
        Style: string option
    }

/// 生徒の一覧の姿の、衣装から見分ける鍵。
let figureKey (figure: Roster.Figure) : FigureKey =
    { Page = figure.Student.Page
      Style = figure.Style }

/// 生成した見た目を、姿の鍵から引く表。
/// 生成物の索引は姿の名前で引くので、生徒の一覧の姿を通して鍵へ対応させる。
/// 見た目をまだ生成していない姿は表に入らず、その姿には見た目の節が付かない。
let generatedAppearances: Map<FigureKey, Appearance> =
    Roster.figures Roster.students
    |> List.choose (fun figure ->
        Map.tryFind figure.Name Generated.Index.all
        |> Option.map (fun appearance -> figureKey figure, appearance))
    |> Map.ofList

/// 見た目の文章が、そのスキルの衣装の姿ではない名前のファイルだった時のパス。
exception DescriptionTargetUnknown of path: IAbsoluteFilePath

/// 見た目の文章が空だった時のファイルのパス。
exception DescriptionEmpty of path: IAbsoluteFilePath

/// 生徒の入力のディレクトリから、姿ごとの見た目の文章を読んで、姿の鍵から引く表にする。
/// ファイルの名前は姿の名前(Roster.Figure.Name)なので、生徒の一覧の姿を通して鍵へ対応させる。
/// costumePagesは、そのスキルが持つ衣装のページ名。
/// そのスキルの衣装の姿ではない名前のファイルと空のファイルは、
/// 書いたはずの文章が本文へ黙って載らないことになるので止める。
/// 生徒の一覧にある名前でも、別の生徒のスキルへ置き間違えたファイルは同じく載らないので、
/// 一覧の全体ではなくそのスキルの衣装と照らす。
let readDescriptions
    (costumePages: Set<string>)
    (directory: IAbsoluteDirectoryPath)
    : Task<Map<FigureKey, string>> =
    let pages =
        Roster.figures Roster.students
        |> List.choose (fun figure ->
            if Set.contains figure.Student.Page costumePages then
                Some(figure.Name, figureKey figure)
            else
                None)
        |> Map.ofList

    task {
        let! files = Files.readMarkdownFiles (directory + SkillFile.appearance)

        return
            files
            |> List.map (fun (path, markdown) ->
                match Map.tryFind path.NameWithoutExtension pages, markdown.Trim() with
                | None, _ -> raise (DescriptionTargetUnknown path)
                | Some _, Str.NullOrEmpty -> raise (DescriptionEmpty path)
                | Some page, Str.NonEmpty description -> page, description)
            |> Map.ofList
    }

/// 姿1つの見た目を、出どころごとの小節にする。levelは小節の見出しの深さ。
/// 文章もタグも無ければ空。
///
/// 資料を突き合わせて書いた文章を先に、danbooruのタグを後に置く。
/// 文章の方が姿をそのまま述べていて、タグはそれを補う一覧のため。
///
/// 文章とタグの一覧は記事の木を通さずに、Markdownをそのまま差し込む。
/// 記事の木はインラインコードを持たず、文字として書くと表記の`_`がエスケープされるため。
/// 文章も手で書いたMarkdownなので、同じく書いたままを載せる。
let private figureBlocks
    (level: int)
    (description: string option)
    (appearance: Appearance option)
    : Block list =
    let descriptionBlocks =
        match description with
        | None -> []
        | Some description -> [ Heading(level, [ Text "文章" ]); Verbatim description ]

    let tagBlocks =
        match appearance |> Option.map Writer.render with
        | None
        | Some Str.NullOrEmpty -> []
        | Some(Str.NonEmpty tags) -> [ Heading(level, [ Text "danbooruのタグ" ]); Verbatim tags ]

    descriptionBlocks @ tagBlocks

/// 衣装の見た目の節。どの姿にも文章もタグも無ければ、節ごと書かない。
/// figuresは、姿のスタイルのラベルと、その姿の文章とタグの並び。
///
/// スタイルで姿の変わらない衣装は、ラベルを持たない姿を1つだけ持ち、見た目の節の下を出どころごとの小節に分ける。
/// スタイルで姿の変わる衣装は、見た目の節の下をスタイルの名前の小節に分けて、その下を出どころごとに分ける。
/// 基本情報もスタイルの名前の小節に分かれているので、同じ名前の小節を突き合わせて読める。
/// 読み方の説明は全ての衣装で同じなので、ここへは書かずにテンプレートが持つ。
let private appearanceBlocks
    (figures: (string option * string option * Appearance option) list)
    : Block list =
    let blocks =
        figures
        |> List.collect (fun (style, description, appearance) ->
            match style with
            | None -> figureBlocks 3 description appearance
            | Some name ->
                match figureBlocks 4 description appearance with
                | [] -> []
                | inner -> Heading(3, [ Text name ]) :: inner)

    match blocks with
    | [] -> []
    | blocks -> Heading(2, [ Text "見た目" ]) :: blocks

/// 立ち絵の画像を持つ、プロフィールの節の見出し。
[<Literal>]
let private profileHeading = "基本情報"

/// 見た目の節を、プロフィールの節の直後へ差し込む。
/// プロフィールの節は立ち絵の画像のURLを持つので、姿についての内容を1箇所にまとめて読めるようにする。
/// プロフィールの節の終わりは、その後に現れる最初の二段目までの見出しの手前。
/// プロフィールの節が無い衣装では、中身の末尾へ置く。
let private insertAfterProfile (inserted: Block list) (blocks: Block list) : Block list =
    let isProfile (block: Block) : bool =
        match block with
        | Heading(2, [ Text title ]) -> title = profileHeading
        | _ -> false

    let endsSection (block: Block) : bool =
        match block with
        | Heading(level, _) -> level <= 2
        | _ -> false

    match List.tryFindIndex isProfile blocks with
    | None -> blocks @ inserted
    | Some index ->
        let before, profile = List.splitAt (index + 1) blocks
        let body, rest = Lists.span (endsSection >> not) profile
        before @ body @ inserted @ rest

/// 衣装の参照データが一段目の見出しを含んでいた時の、衣装のページ名。
exception CostumeHeadingError of pageName: string

/// 見た目のある姿のスタイルが、衣装の基本情報のスタイルに無かった時の、衣装のページ名とスタイルのラベル。
/// wikiruのタブのラベルが変わったか、生徒の一覧のスタイルを書き間違えている。
exception StyleUnknown of pageName: string * style: string

/// 衣装の基本情報のスタイルの名前。基本情報がスタイルに分かれていなければ空。
/// タブの中を専用の型で読めずに汎用の木のまま持つ基本情報では、タブのラベルを名前にする。
/// 読めなかったことは生成の時に警告が出るので、
/// それとは別の理由のStyleUnknownで、見た目ごと生成を止めないようにする。
let private styleNames (costume: Costume.Costume) : string list =
    costume.Sections
    |> List.tryPick (fun section ->
        match section.Content with
        | _ when trimmedText section.Title <> profileHeading -> None
        | Costume.Styled(_, styles, _) ->
            Some(styles |> List.map (fun style -> trimmedText style.Name))
        | Costume.Other(blocks, _) ->
            blocks
            |> List.tryPick (fun block ->
                match block with
                | Tabs panels -> Some(panels |> List.map (fst >> trimmedText))
                | _ -> None)
        | _ -> None)
    |> Option.defaultValue []

/// 衣装の節の見出しの前置き。
/// 参照データの見出しは基本情報から始まる二段目なので、
/// 一段目のこの見出しを立てて、その下へ中身を収めると階層が揃う。
[<Literal>]
let private costumeHeadingPrefix: string = "衣装: "

/// 衣装1つを、一段目の見出しを立てた記事の木にする。
/// どの衣装なのかは出典のページ名がそのまま表す。
/// descriptionsかappearancesにその衣装の姿の見た目があれば、プロフィールの節の直後へ見た目の節を足す。
/// 見た目はwikiruではなく、手で書いた文章とdanbooruから作っているが、出どころは小節の見出しが表す。
///
/// 姿は、スタイルを持たない鍵と、基本情報のスタイルごとの鍵で引く。
/// その衣装の姿の鍵なのに、基本情報のどのスタイルにも当たらない鍵があれば、
/// その見た目が本文へ黙って載らないことになるので止める。
///
/// 中身が一段目の見出しを持っていないことも確かめる。
/// 中身に一段目の見出しが現れると衣装の節の切れ目が消えて、
/// 以降の内容が別の衣装の兄弟として並ぶ。
/// ページの読み方を変えた時にしか起きないが、生成物を目で追わない限り気付けない壊れ方なので、
/// 組み立てた時点で止める。
let costumeArticle
    (descriptions: Map<FigureKey, string>)
    (appearances: Map<FigureKey, Appearance>)
    (costume: Costume.Costume)
    : Article =
    let body = Wikiru.rolePlayArticle costume

    if
        body.Blocks
        |> List.exists (fun block ->
            match block with
            | Heading(1, _) -> true
            | _ -> false)
    then
        raise (CostumeHeadingError costume.PageName)

    let styles = styleNames costume

    for key in Seq.append (Map.keys descriptions) (Map.keys appearances) do
        match key.Style with
        | Some style when key.Page = costume.PageName && not (List.contains style styles) ->
            raise (StyleUnknown(costume.PageName, style))
        | _ -> ()

    let figures =
        None :: List.map Some styles
        |> List.map (fun style ->
            let key =
                { Page = costume.PageName
                  Style = style }

            style, Map.tryFind key descriptions, Map.tryFind key appearances)

    { body with
        Blocks =
            Heading(1, [ Text(costumeHeadingPrefix + costume.PageName) ])
            :: Wikiru.sourceBlock costume.Source
            :: insertAfterProfile (appearanceBlocks figures) body.Blocks }

/// 衣装ごとの参照データを節として組み立てる。
/// 衣装はそれぞれ別のページから読んだ記事なので、
/// 脚注のラベルはconcatArticlesが繋ぐ時に全体で一意になるよう振り直す。
///
/// 衣装別のボイスを持たせるのは場面ごとに衣装を再現させるためではなく、
/// 口調を安定させる材料を増やすためなので、
/// 場面に合う衣装を選ばせずに、演じ始める前に全ての衣装へ目を通させる。
/// その前提なので、別ファイルとして開かせても読ませる量は変わらず、
/// 開くかどうかの判断とファイルを開く往復だけが増えるため、中身は本文へ直接入れる。
let costumesMarkdown
    (descriptions: Map<FigureKey, string>)
    (appearances: Map<FigureKey, Appearance>)
    (costumes: Costume.Costume list)
    : string =
    costumes
    |> List.map (costumeArticle descriptions appearances)
    |> concatArticles
    |> MarkdownWriter.render
    |> _.TrimEnd()

/// 代表的な発言が見出しから始まっていなかった時のファイルのパス。
exception QuoteShapeError of path: IAbsoluteFilePath

/// 代表的な発言1つ分の見出し。
/// 節へ並べて差し込むので、見出しが無いと発言と発言の切れ目が消える。
[<Literal>]
let private quoteHeadingPrefix: string = "## "

/// 生徒の入力のディレクトリから代表的な発言を読む。
/// 並びはファイル名の順で、書き手が名前で決められるようにする。
let readQuotes (directory: IAbsoluteDirectoryPath) : Task<string list> =
    task {
        let! files = Files.readMarkdownFiles (directory + SkillFile.quote)

        return
            files
            |> List.map (fun (path, markdown) ->
                let quote = markdown.Trim()

                if quote.StartsWith(quoteHeadingPrefix, StringComparison.Ordinal) then
                    quote
                else
                    raise (QuoteShapeError path))
    }

/// 代表的な発言の節を組み立てる。
/// 他の穴と違いここだけは見出しごと差し込む。
/// 発言を用意していない生徒では見出しだけが残るのを避けたいためで、
/// 0件なら節ごと消える。
let quotesMarkdown (caller: string) (quotes: string list) : string =
    match quotes with
    | [] -> ""
    | quotes ->
        let guide =
            String.concat
                "\n"
                [ $"作中で%s{caller}が実際に話した発言です。"
                  "ボイスの短いセリフだけでは掴めない、話の運び方と長い語りの組み立てが分かるものを選んでいます。"
                  "そのまま繰り返さず、言葉選びと話の展開の手本として使ってください。" ]

        String.concat "\n\n" ([ "# 代表的な発言"; guide ] @ quotes)

/// 全生徒に共通する演じ方の指示。
/// テンプレートへ手で書くと、生徒が増えるたびに同じ文が写されて少しずつずれるため、
/// ここを唯一の出どころにする。
///
/// 口調を要約して書き下すことはしない。
/// 要約は書き手が目を引かれた特徴だけを強めてしまい、
/// 参照データのボイスが持っている語彙と言い回しの幅を潰すため。
/// 一人称と先生の呼び方は呼称の表が持っているので、ここでも繰り返さない。
[<Literal>]
let playingRules: string =
    "- 会話相手のプレイヤーは先生です\n"
    + "- 口調は衣装ごとの参照データのボイスの書き起こしから読み取ってください。\n"
    + "  目立つ言い回しだけを繰り返さず、場面ごとの語彙と言葉遣いの幅をそのまま真似てください"

/// 全てのrole-playスキルが参照する、生徒個別ではないナレッジのスキル。
/// 本文では役割が違うので別の文で扱っており、生徒のナレッジの一覧からは除く。
let private sharedKnowledgeNames = Set.ofList [ "appellation" ]

/// フロントマターに生徒のナレッジのスキルが1つも無かった時のcharacter.mdのパス。
exception KnowledgeSkillNotFound of path: IAbsoluteFilePath

/// フロントマターが挙げるナレッジから、この生徒のナレッジのスキル名だけを残す。
/// 本文の組み立てと、その名前が実在するかの検査の両方が同じ絞り込みを要るため、
/// 除くものの集合を2箇所へ書かずに済むようにここに置く。
let studentKnowledgeNames (knowledge: string list) : string list =
    knowledge
    |> List.filter (fun name -> not (Set.contains name sharedKnowledgeNames))

/// character.mdのフロントマターが挙げるナレッジから、
/// この生徒のナレッジのスキル名の一覧のMarkdownを組み立てる。
/// Open WebUIのKnowledgeとの紐付けに要るフロントマターと、
/// 事実の引き方を説明する本文へ同じ一覧を二度書くと、
/// 衣装が増えた時に片方だけ直して食い違う。
/// 1つも無ければ、参照先を挙げない壊れた文を書き出さずに失敗する。
let knowledgeSkillsMarkdown (path: IAbsoluteFilePath) (knowledge: string list) : string =
    let names = studentKnowledgeNames knowledge

    if List.isEmpty names then
        raise (KnowledgeSkillNotFound path)

    names |> List.map (fun name -> $"- %s{name}") |> String.concat "\n"

/// 全生徒で共通のテンプレート(input/role-play/SKILL.template.md)の穴へ差し込む値。
/// フィールド名の先頭を小文字にした名前が、テンプレートに書く`{{名前}}`の穴になる。
/// テンプレートはここの穴を全て使う必要があり、
/// 過不足があると差し込むはずの内容が黙って落ちないようにTemplate.renderOrFailが止める。
///
/// フィールド名はテンプレートとの約束なので、名前を変える時はテンプレートの穴も直す。
/// 穴へは文字列をそのまま差し込むため、フィールドは全てstringにする。
type TemplateValues =
    {
        /// 演じる生徒の呼び名。
        Caller: string
        /// character.mdの本文。その生徒をどう位置付けるかを書いた、生徒に固有の手書きの部分。
        Character: string
        /// 全生徒に共通する演じ方の指示。中身はplayingRules。
        Playing: string
        /// キャラ呼称表のJSONから抜き出した、この生徒が誰をどう呼ぶかの表。
        Appellation: string
        /// 衣装ごとの参照データ。出典のページ名の見出しを立てた下へ入る。見た目の節も含む。
        Costumes: string
        /// quote/に置いた代表的な発言。
        /// 他の穴と違い見出しごと差し込まれ、発言を持たない生徒では節ごと消える。
        Quotes: string
        /// character.mdのフロントマターのknowledge:から、
        /// 全生徒が参照するものを除いた、この生徒のナレッジのスキル名の一覧。
        KnowledgeSkills: string
    }

/// テンプレートの穴の名前から差し込む値への対応にする。
/// 穴の名前はTemplateValuesのフィールド名から導いて、名前を書く場所を1つにする。
/// string以外のフィールドを足すとコンパイルは通ってしまうため、
/// 実行時にどのフィールドなのかを添えて止める。
let private templateValueMap (values: TemplateValues) : Map<string, string> =
    FSharpType.GetRecordFields typeof<TemplateValues>
    |> Array.map (fun field ->
        let name = Char.ToLowerInvariant field.Name[0] |> string<char>

        match field.GetValue values with
        | :? string as value -> name + field.Name.Substring 1, value
        | _ -> invalidOp $"TemplateValuesの%s{field.Name}がstringではありません")
    |> Map.ofArray

/// role-playスキル1人分の中身。
/// 本文へ差し込むものを全てファイルから読み終えた値として持ち、
/// 書き出しはこの値だけから決まる。
/// 衣装は文字列ではなく型のまま持つので、
/// 衣装を繋ぐ時の脚注のラベルのように、文字列の連結では見えない約束も構造の上で守れる。
type RolePlay =
    {
        /// 演じる生徒の呼び名。呼称表の引き当てにも使う。
        Caller: string
        /// character.mdのパス。ナレッジが1つも無かった時の報告に使う。
        CharacterPath: IAbsoluteFilePath
        /// character.mdのフロントマターと、生徒に固有の手書きの本文。
        Character: Frontmatter.Frontmatter
        /// 衣装。通常衣装を先頭に置く。
        Costumes: Costume.Costume list
        /// 姿の鍵から引く、生成した見た目。見た目の無い姿は持たない。
        Appearances: Map<FigureKey, Appearance>
        /// 姿の鍵から引く、手で書いた見た目の文章。まだ書いていない姿は持たない。
        Descriptions: Map<FigureKey, string>
        /// 代表的な発言。用意していない生徒では空になる。
        Quotes: string list
        /// キャラ呼称表。
        Appellation: Appellation.Document
    }

/// character.mdが本文を持たなかった時のcharacter.mdのパス。
exception CharacterBodyNotFound of path: IAbsoluteFilePath

/// 衣装が1つも無かった時の、演じる生徒の呼び名。
exception CostumeNotFound of caller: string

/// role-playスキルの本文の文字列を組み立てる。
/// フロントマターは解釈せず、テンプレートを差し込んだ本文の前へそのまま置く。
/// 没入感を左右する呼称は別ファイルへ分けず、本文へ直接埋め込む。
/// 差し込むのは全生徒に共通する指示か、生徒ごとに決まる事実か、
/// その生徒をどう位置付けるかを書いた手書きの部分だけなので、
/// 本文の骨格は生徒が増えても1つのテンプレートのまま保たれる。
/// 全生徒に効く指示はテンプレートを、その生徒だけの指示はcharacter.mdを直して生成し直す。
///
/// 組み立てた本文はClaude Codeのスキルになり、Open WebUIのModelのシステムプロンプトにもそのままなる。
/// ナレッジの引き方は経路で違うが、本文を分けると生成の経路まで二重になるため、
/// テンプレートにはどちらの経路でも成り立つ言い回しだけを書き、
/// 「スキルが読み込まれた」のように片方でしか成り立たない前提は書かない。
/// テンプレートの中へ書いた注釈は生成物へそのまま出るため、この決まりはここに置く。
let renderSkill (templatePath: IAbsoluteFilePath) (template: string) (rolePlay: RolePlay) : string =
    // その生徒をどう位置付けるかは手で書く唯一の場所なので、
    // 移行の時に書き忘れると黙って落ちる。
    if String.IsNullOrEmpty rolePlay.Character.Body then
        raise (CharacterBodyNotFound rolePlay.CharacterPath)

    // ナレッジが0件なら止めるのと同じく、衣装の節を1つも持たない本文を書き出さない。
    if List.isEmpty rolePlay.Costumes then
        raise (CostumeNotFound rolePlay.Caller)

    // 呼称表に行が無い生徒でも、テンプレートの「表に無い相手」の指示がそのまま効くので、
    // 表が無いことだけを書いて止めずに生成する。
    let appellation =
        Wikiru.sourceHeader (Uri rolePlay.Appellation.Source)
        + (Appellation.toCallerMarkdown rolePlay.Caller rolePlay.Appellation.Entries
           |> Option.defaultValue $"呼称表にはまだ%s{rolePlay.Caller}の行がありません。\n")

    let values =
        { Caller = rolePlay.Caller
          Character = rolePlay.Character.Body
          Playing = playingRules
          Appellation = appellation
          Costumes = costumesMarkdown rolePlay.Descriptions rolePlay.Appearances rolePlay.Costumes
          Quotes = quotesMarkdown rolePlay.Caller rolePlay.Quotes
          KnowledgeSkills =
            knowledgeSkillsMarkdown rolePlay.CharacterPath rolePlay.Character.Knowledge }

    rolePlay.Character.Raw
    + "\n\n"
    + Template.renderOrFail templatePath (templateValueMap values) template

/// 全生徒で共通のテンプレートと、生成の入力と、リポジトリに併置された生成物から、SKILL.mdを書き出す。
/// 生徒に固有の手書きの部分と代表的な発言と見た目の文章は入力のディレクトリから、
/// 衣装は生徒個別スキルのディレクトリに置いた型のJSONから、与えられた順に読む。
/// 入力は配布するplugins/から外してinput/に置くので、入力と出力のディレクトリは別に受け取る。
/// 見た目のタグはファイルから読まず、姿の鍵から引く表を受け取る。
/// テンプレートも出力もファイル名が決まっているため、受け取るのはそれぞれのディレクトリになる。
/// 整形は掛けず、書き出したパスを返す。
/// 整形の呼び出しは一括生成で1回にまとめられるように書き出しと分けてTargetが持つ。
let writeSkill
    (caller: string)
    (templateDirectory: IAbsoluteDirectoryPath)
    (inputDirectory: IAbsoluteDirectoryPath)
    (jsonPath: IAbsoluteFilePath)
    (costumePaths: IAbsoluteFilePath list)
    (appearances: Map<FigureKey, Appearance>)
    (skillDirectory: IAbsoluteDirectoryPath)
    : Task<IAbsoluteFilePath list> =
    task {
        let templatePath = templateDirectory + SkillFile.skillTemplate
        let outputPath = skillDirectory + SkillFile.skill
        let characterPath = inputDirectory + SkillFile.character
        let! character = File.ReadAllTextAsync characterPath.PathExport
        // WhenAllは結果を渡した順に返すので、衣装の並びは引数の順のまま保たれる。
        let! costumes = costumePaths |> List.map readCostume |> Task.WhenAll
        let! quotes = readQuotes inputDirectory

        let! descriptions =
            readDescriptions
                (costumes |> Seq.map (fun costume -> costume.PageName) |> Set.ofSeq)
                inputDirectory

        let! json = File.ReadAllTextAsync jsonPath.PathExport
        let! template = File.ReadAllTextAsync templatePath.PathExport

        let body =
            renderSkill
                templatePath
                template
                { Caller = caller
                  CharacterPath = characterPath
                  Character = Frontmatter.parse characterPath character
                  Costumes = List.ofArray costumes
                  Appearances = appearances
                  Descriptions = descriptions
                  Quotes = quotes
                  Appellation = JsonCodec.deserialize<Appellation.Document> json }

        // 入力はinput/に置くので、新しい生徒ではplugins/の側のディレクトリがまだ無い。
        do! Files.writeText outputPath body
        return [ outputPath ]
    }
