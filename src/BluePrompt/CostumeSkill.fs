/// 生徒個別のスキルと、プレイアブルではない登場人物のスキルの、SKILL.mdの組み立てと書き出し。
/// スキルの説明に載せる、姓を補った名前も、ここでプロフィールのフルネームから作る。
module BluePrompt.CostumeSkill

open System
open System.IO
open System.Threading.Tasks
open Singulink.IO
open XParsec
open XParsec.CharParsers
open BluePrompt.Article
open BluePrompt.Wikiru

/// ナレッジ本体に節が1つも無かった時のページ名。
exception StudentSectionNotFound of pageName: string

/// プロフィールに「フルネーム」の項目が無かった時のページ名。
exception StudentFullNameNotFound of pageName: string

/// フルネームがページ名と名前で繋がらなかった時のページ名とフルネーム。
exception StudentFullNameMismatch of pageName: string * fullName: string

/// フルネームに手書きで添えられたふりがなの括弧。
let private ruby: Parse.TextParser<char> =
    pchar '(' >>. skipManySatisfies (fun c -> c <> ')') >>. pchar ')'

/// プロフィールの「フルネーム」の項目の値から、ふりがなを外したもの。
/// 項目が無いか、空欄で空白しか残らない時はNone。
/// ふりがなはruby要素で書かれていて、読みを捨てれば名前だけが残る。
/// 括弧で手書きしたページへの備えとして、文字に残った半角括弧も落とす。
let fullName (article: Article) : string option =
    /// 読みを捨てた文字。
    let rec baseText (inlines: Inline list) : string =
        inlines
        |> List.map (fun inlineNode ->
            match inlineNode with
            | Ruby(text, _) -> text
            | Container content -> baseText content
            | _ -> plainText [ inlineNode ])
        |> String.concat ""

    /// 項目の並び。スタイルごとのタブに分かれた基本情報を専用の型で読めなかったページのために、
    /// タブの中も表示の順に辿る。
    /// タブでもスタイルの見出しでも先頭のスタイルがページ名の姿なので、最初に見つかったフルネームを使えばよい。
    let rec items (blocks: Block list) : Part list list =
        blocks
        |> List.collect (fun block ->
            match block with
            | Items groups -> groups |> List.collect _.Items
            | Tabs panels -> panels |> List.collect (snd >> items)
            | _ -> [])

    items article.Blocks
    |> List.tryPick (fun parts ->
        match parts with
        | Key key :: rest when trimmedText key.Inlines = "フルネーム" ->
            rest
            |> List.tryPick (fun part ->
                match part with
                | Value(_, content) -> Some(baseText content.Inlines)
                | Key _ -> None)
            |> Option.defaultValue ""
            |> Some
        | _ -> None)
    |> Option.bind (fun value -> Str.tryNonEmpty ((Parse.remove ruby value).Trim()))

/// フルネームのうちページ名の先頭と重なる部分より前を姓として、ページ名の前へ置く。
/// 重なる部分が無ければ、別人の名前を作らないように止まる。
let private prependFamilyName (pageName: string) (fullName: string) : string =
    let overlap =
        seq { 0 .. fullName.Length - 1 }
        |> Seq.tryFind (fun index ->
            pageName.StartsWith(fullName.Substring index, StringComparison.Ordinal))

    match overlap with
    | Some index -> fullName.Substring(0, index) + pageName
    | None -> raise (StudentFullNameMismatch(pageName, fullName))

/// ページ名の前へ姓を補う。
/// wikiruのページ名は「アイリ」「アイリ（バンド）」のように姓を持たないが、
/// スキルの説明は本文を読み込む前の一覧としてしか読まれないため、
/// 姓が無いとそこだけでは誰のことなのかが決まらない。
/// フルネームのうちページ名の先頭と重なる部分より前を姓としてページ名の前へ置く。
/// 衣装の接尾辞はページ名の側に残るので「アイリ（バンド）」は「栗村アイリ（バンド）」になり、
/// 姓を持たない「ケイ」ではフルネーム全体が重なって何も足さない。
let familyNamedPageName (pageName: string) (fullName: string option) : string =
    match fullName with
    | Some fullName -> prependFamilyName pageName fullName
    | None -> raise (StudentFullNameNotFound pageName)

/// プレイアブルではない登場人物のページ名の前へ、分かっていれば姓を補う。
/// 作中で姓が明かされていない人物や、アロナのように生徒ではない人物がいて、
/// フルネームの項目が無いか空欄のページがあるため、その時はページ名をそのまま使う。
/// フルネームがあるのにページ名と繋がらない時は、生徒と同じく別人の名前を作らないように止まる。
let unplayableDisplayName (pageName: string) (fullName: string option) : string =
    match fullName with
    | Some fullName -> prependFamilyName pageName fullName
    | None -> pageName

/// 記事に実際に含まれる節のh2の見出しを、現れる順に並べる。
/// 節を分けているのはh2なので、h3以下の小見出しは含めない。
/// ホワイトリストをそのまま書くと、
/// 愛用品の節を持たないコトリ（応援団）のようなページで、存在しない節を存在すると宣言してしまう。
/// これは何が載っているかを述べるための一覧なので、重複は現れる順を保ったまま潰す。
let sectionTitles (article: Article) : string list =
    let rec titles (section: Section) : string list =
        (if section.Level = Costume.sectionLevel then
             [ trimmedText section.Title ]
         else
             [])
        @ List.collect titles section.Children

    (outline article.Blocks).Sections |> List.collect titles |> List.distinct

/// 生徒個別のスキルとプレイアブルではない登場人物のスキルのSKILL.md全体を組み立てる。
/// 1人分のナレッジは別ファイルへ分けるほどの量にならないため、
/// フロントマターと使い方の説明とナレッジ本体を1つのSKILL.mdに収める。
/// 事実を引くための参照専用で、ユーザがスラッシュコマンドとして呼ぶ意味が無いため、
/// user-invocable: falseでコマンドの一覧からは外す。
/// 手で書いた補足があれば、別名を説明へ並べ、本文をナレッジの手前へ置く。
/// displayNameOfはページ名とフルネームから説明に載せる名前を作る。
let private pageSkillMarkdown
    (englishNoun: string)
    (japaneseNoun: string)
    (displayNameOf: string -> string option -> string)
    (skillName: string)
    (pageName: string)
    (supplement: Frontmatter.Supplement option)
    (article: Article)
    : string =
    // 節を1つも読み取れないまま組み立てると、
    // 何が載っているかを述べない壊れた説明のスキルを書き出すことになる。
    // 名前より先に確かめて、節が無ければ名前を作らずに止まる。
    let sections =
        match sectionTitles article with
        | [] -> raise (StudentSectionNotFound pageName)
        | titles -> String.concat "・" titles

    let displayName = displayNameOf pageName (fullName article)

    // スキルの説明は本文を読み込まなくても一覧としてモデルのコンテキストへ載るため、
    // 300人分が積み上がる長さにはせず、誰の事実を引けるかだけを述べる。
    // 何が載っているかは下の「データの構造」が節の一覧として持っている。
    // 偽名や二つ名で知られる人物は、その名前で尋ねられてもスキルが引かれるように別名を添える。
    let description =
        match supplement |> Option.map _.Aliases |> Option.defaultValue [] with
        | [] -> $"Facts about Blue Archive %s{englishNoun} %s{displayName}."
        | aliases ->
            let aliases = String.concat ", " aliases
            $"Facts about Blue Archive %s{englishNoun} %s{displayName}, also known as %s{aliases}."

    let supplementSection =
        match supplement |> Option.map _.Body with
        | Some(Str.NonEmpty body) -> $"# 補足\n\n%s{body}\n\n"
        | _ -> ""

    $"""---
name: %s{skillName}
description: %s{description}
user-invocable: false
---

『ブルーアーカイブ』の%s{japaneseNoun}「%s{pageName}」のゲーム内外の事実を調べるためのスキルです。

# データの構造

- セクションは%s{sections}です
- 表は「列名: 値」の箇条書きに、表の題名はその下の見出しになっています
- 別バージョン(衣装違い)の生徒は別のページなので、このデータには含まれません

# 使う時の注意

- データに無い情報は、別バージョンの生徒のスキルや出典のページで確認してください。似た名前の生徒の性能を混ぜないでください
- 小ネタはゲーム内外の事実のまとめです。一方、wiki執筆者による解説や運用考察は著作権方針により含めていません。必要な場合は出典のページを直接参照してください

%s{supplementSection}# ナレッジ

%s{knowledgeHeader pageName}%s{render article}"""

/// 生徒スキルのSKILL.md全体を組み立てる。説明には姓を補った名前を載せる。
let studentSkillMarkdown
    (skillName: string)
    (pageName: string)
    (supplement: Frontmatter.Supplement option)
    (article: Article)
    : string =
    pageSkillMarkdown "student" "生徒" familyNamedPageName skillName pageName supplement article

/// プレイアブルではない登場人物のスキルのSKILL.md全体を組み立てる。
/// ロールプレイの対象にせず、生徒の会話で話題に上った時に設定を引くためのナレッジだけを持つ。
/// 生徒個別ページと同じ形のページなので、本文の組み立ては生徒と共有する。
/// 未実装の生徒も生徒なので、wikiruのレアリティの表記のNPCとは呼ばない。
/// アロナのように生徒ではない人物も含むため、説明と本文ではcharacterと登場人物と呼ぶ。
let unplayableSkillMarkdown
    (skillName: string)
    (pageName: string)
    (supplement: Frontmatter.Supplement option)
    (article: Article)
    : string =
    pageSkillMarkdown "character" "登場人物" unplayableDisplayName skillName pageName supplement article

/// スキルのディレクトリに対応するinput/のディレクトリへ手で置いた補足を読む。
/// 補足は生成の入力なので、配布するスキルのディレクトリではなくinput/に置いてある。
/// 置かれていないか、スキルのディレクトリがplugins/の階層の形でなければNone。
/// ページより先に読むので、補足が壊れていればページを読む前に止まる。
/// 書き出しの全体はwikiruのスナップショットを読むので、補足を見付ける部分だけを確かめられるように公開する。
let readSupplement (skillDirectory: IAbsoluteDirectoryPath) : Task<Frontmatter.Supplement option> =
    task {
        match
            SkillFile.inputSkillDirectory skillDirectory
            |> Option.map (fun directory -> directory + SkillFile.supplement)
        with
        | Some path when path.Exists ->
            let! content = File.ReadAllTextAsync path.PathExport
            return Some(Frontmatter.parseSupplement path content)
        | _ -> return None
    }

/// 生徒個別ページと同じ形のページを読み、SKILL.mdとして書き出す。
/// スキル名は出力先のディレクトリ名と一致する必要があるため、出力パスから導出する。
/// writeJsonなら、読んだ型をskill.jsonとして並べて書く。
/// skill.jsonはrole-playスキルの本文を、ページを読み直さずに型から組み立てるための入力で、
/// SKILL.mdと同じ1回の読み出しから書くので、2つの生成物が別の版のページから作られることは無い。
let private writeCostumeSkill
    (titles: string list)
    (markdown: string -> string -> Frontmatter.Supplement option -> Article -> string)
    (writeJson: bool)
    (pageName: string)
    (outputPath: IAbsoluteFilePath)
    : Task<IAbsoluteFilePath list> =
    task {
        let skillDirectory = outputPath.ParentDirectory
        let jsonPath = skillDirectory + SkillFile.skillJson
        let! supplement = readSupplement skillDirectory
        let! costume = readCostume WikiruDom.costumeNoise titles pageName

        do!
            Files.writeText
                outputPath
                (markdown skillDirectory.Name pageName supplement (CostumeWriter.toArticle costume))

        if writeJson then
            do! Files.writeText jsonPath (JsonCodec.serialize costume)
            return [ outputPath; jsonPath ]
        else
            return [ outputPath ]
    }

/// 生徒個別ページを読み、SKILL.mdとskill.jsonを書き出す。整形は掛けず、書き出したパスを返す。
let writeStudentSkill: string -> IAbsoluteFilePath -> Task<IAbsoluteFilePath list> =
    writeCostumeSkill studentSectionTitles studentSkillMarkdown true

/// プレイアブルではない登場人物のページを読み、SKILL.mdを書き出す。
/// role-playの対象ではないので、skill.jsonは書かない。整形は掛けず、書き出したパスを返す。
let writeUnplayableSkill: string -> IAbsoluteFilePath -> Task<IAbsoluteFilePath list> =
    writeCostumeSkill unplayableSectionTitles unplayableSkillMarkdown false
