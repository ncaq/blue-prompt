module BluePrompt.Test.CostumeSpec

open System
open Xunit
open BluePrompt
open BluePrompt.Article
open BluePrompt.Costume

let private cell (text: string) : CellContent =
    { Inlines = [ Text text ]; Blocks = [] }

/// 「キー: 値」の項目。
let private pair (key: string) (value: string) : Part list =
    [ Key(cell key); Value("", cell value) ]

/// 題名の無い1つの表。
let private table (items: Part list list) : Block =
    Items [ { Title = None; Items = items } ]

let private heading (level: int) (title: string) : Block = Heading(level, [ Text title ])

let private caption (title: string) : Block = Caption [ Text title ]

let private paragraph (text: string) : Block = Paragraph [ Text text ]

/// 文字だけのキーと値を持つ、読んだ後の項目。
let private entry (key: string) (value: string) : Entry =
    { Key = [ Text key ]
      Value = [ Text value ] }

/// 脚注を持たない記事をMarkdownにする。
let private render (blocks: Block list) : string =
    MarkdownWriter.render { Blocks = blocks; Footnotes = [] }

/// ブロックの並びを生徒個別ページとして読む。ページ名と出典は読み方に関わらないので固定にする。
let private read (blocks: Block list) : Costume =
    CostumeReader.read "ユウカ" (Wikiru.pageUri "ユウカ") { Blocks = blocks; Footnotes = [] }

/// 読んだ節の中身を1つだけ取り出す。
let private onlyContent (blocks: Block list) : Content =
    (List.exactlyOne (read blocks).Sections).Content

/// 読んで書き戻した記事をMarkdownにする。
let private roundTrip (blocks: Block list) : string =
    MarkdownWriter.render (CostumeWriter.toArticle (read blocks))

/// role-playの参照として残る部分をMarkdownにする。
let private rolePlayMarkdown (blocks: Block list) : string =
    MarkdownWriter.render (CostumeWriter.toArticle (Wikiru.rolePlayCostume (read blocks)))

/// 立ち絵の画像。
let private portrait: Inline list =
    [ Image("立ち絵", Uri "https://example.com/a.png") ]

/// 生徒個別ページの基本情報の節の中身。
let private basicBody: Block list =
    [ table
          [ [ Value("画像", { Inlines = portrait; Blocks = [] }) ]
            pair "名前" "ユウカ"
            [ Key(cell "CV") ] ]
      caption "基本情報"
      paragraph "紹介文"
      caption "入手方法"
      paragraph "通常募集"
      caption "ステータス(初期値/MAX値)"
      table [ pair "HP" "3146/47611" ]
      caption "装備(装着可能Lv)"
      table [ pair "Lv1" "シューズ" ] ]

/// 生徒個別ページの基本情報の節。
let private basicSection: Block list = heading 2 "基本情報" :: basicBody

[<Fact>]
let ``基本情報はプロフィールと小見出しごとの部分へ読まれる`` () =
    Assert.Equal(
        Basic
            { Portrait = Some portrait
              // 値が空欄の項目は、値が空の並びになる。
              Profile = [ entry "名前" "ユウカ"; { Key = [ Text "CV" ]; Value = [] } ]
              Introduction = [ paragraph "紹介文" ]
              Appearances = []
              Acquisition = [ paragraph "通常募集" ]
              Status = [ entry "HP" "3146/47611" ]
              Equipment = [ entry "Lv1" "シューズ" ]
              Supplement = [] },
        onlyContent basicSection
    )

[<Fact>]
let ``専用の型で読んだ節は書き戻しても同じ文面になる`` () =
    // 小見出しの括弧の表記だけは、全角へ揃える。
    Assert.Equal((render basicSection).Replace("装備(装着可能Lv)", "装備（装着可能Lv）"), roundTrip basicSection)

[<Fact>]
let ``知らない小見出しを持つ基本情報は理由を添えて汎用の木のまま持つ`` () =
    // 読めない所を黙って落とさないように、節ごと汎用の木のまま書き出す。
    let body = basicBody @ [ caption "隠しステータス"; paragraph "不明" ]
    let blocks = heading 2 "基本情報" :: body
    let reason = "知らない小見出しがあります: 隠しステータス"

    Assert.Equal(Other(body, Some reason), onlyContent blocks)
    Assert.Equal(render blocks, roundTrip blocks)
    Assert.Equal<(string * string) list>([ "基本情報", reason ], unreadSections (read blocks))

[<Fact>]
let ``専用の型の無い節は理由を持たずに汎用の木のまま持つ`` () =
    let voices = [ table [ pair "挨拶" "おはよう" ] ]
    Assert.Equal(Other(voices, None), onlyContent (heading 2 "ボイス集" :: voices))

/// 基本情報の節の中身を読んだ値。
let private basicContent: Content = onlyContent basicSection

/// スタイルを切り替える生徒のページの、基本情報の節。
/// タブの手前に切り替えの説明を置き、スタイルごとのタブに普通のページと同じ中身を置く。
let private styledBasicSection: Block list =
    [ heading 2 "基本情報"
      paragraph "タブで切り替えられる。"
      Tabs [ [ Text "防御型" ], basicBody; [ Text "攻撃型" ], basicBody ] ]

[<Fact>]
let ``スタイルごとのタブに分かれた節は、それぞれのタブの中身を節の専用の型で読む`` () =
    Assert.Equal(
        Styled(
            [ paragraph "タブで切り替えられる。" ],
            [ { Name = [ Text "防御型" ]
                Content = basicContent }
              { Name = [ Text "攻撃型" ]
                Content = basicContent } ],
            []
        ),
        onlyContent styledBasicSection
    )

    Assert.Empty(unreadSections (read styledBasicSection))

[<Fact>]
let ``スタイルの名前は節の直下の見出しになり、中身の見出しは1段深くなる`` () =
    // タブの中のスキルの区分は、普通のページより1段深い見出しで書かれている。
    // タブの後ろは全てのスタイルに共通する続きなので、スタイルの外に残る。
    // 見出しから始まらない後ろの中身は、そのままでは最後のスタイルの続きに読めるので、
    // 全てのスタイルに共通する中身だと分かる見出しを挟む。
    let chart (title: string) : Block =
        Items
            [ { Title = Some title
                Items = [ [ Value("Lv", cell "1"); Value("効果", cell "攻撃") ] ] } ]

    let blocks =
        [ heading 2 "スキル"
          Tabs
              [ [ Text "防御型" ], [ heading 4 "EXスキル"; chart "守る" ]
                [ Text "攻撃型" ], [ heading 4 "EXスキル"; chart "撃つ" ] ]
          paragraph "共通の注記" ]

    match onlyContent blocks with
    | Styled([], [ defense; attack ], [ trail ]) ->
        Assert.Equal(Paragraph [ Text "共通の注記" ], trail)

        for style in [ defense; attack ] do
            match style.Content with
            | Skills [ category ] -> Assert.Equal<Inline list>([ Text "EXスキル" ], category.Title)
            | content -> Assert.Fail $"区分1つのスキルとして読めていません: %A{content}"
    | content -> Assert.Fail $"スタイルごとに読めていません: %A{content}"

    Assert.Equal(
        "## スキル\n\n"
        + "### 防御型\n\n#### EXスキル\n\n##### 守る\n\n- Lv: 1, 効果: 攻撃\n\n"
        + "### 攻撃型\n\n#### EXスキル\n\n##### 撃つ\n\n- Lv: 1, 効果: 攻撃\n\n"
        + "### 全てのスタイルに共通\n\n共通の注記\n",
        roundTrip blocks
    )

[<Fact>]
let ``タブの後ろが節の直下の見出しから始まる時は、共通の見出しを挟まない`` () =
    // 能力解放の必要素材のように、後ろの中身が自分の見出しを持つページ。
    let blocks =
        [ heading 2 "能力解放"
          Tabs
              [ [ Text "防御型" ], [ table [ pair "HP" "+1" ] ]
                [ Text "攻撃型" ], [ table [ pair "HP" "+2" ] ] ]
          heading 3 "必要素材"
          paragraph "素材" ]

    Assert.Equal(
        "## 能力解放\n\n### 防御型\n\n- HP: +1\n\n### 攻撃型\n\n- HP: +2\n\n### 必要素材\n\n素材\n",
        roundTrip blocks
    )

[<Fact>]
let ``読めないタブを持つ節は理由を添えて汎用の木のまま持つ`` () =
    let unreadable =
        [ heading 2 "基本情報"
          Tabs
              [ [ Text "防御型" ], basicBody
                [ Text "攻撃型" ], basicBody @ [ caption "隠しステータス"; paragraph "不明" ] ] ]

    Assert.Equal<(string * string) list>(
        [ "基本情報", "知らない小見出しがあります: 隠しステータス" ],
        unreadSections (read unreadable)
    )

    // どのタブの組がスタイルを分けているのかを決められない。
    let twice =
        [ heading 2 "基本情報"
          Tabs [ [ Text "防御型" ], basicBody ]
          Tabs [ [ Text "攻撃型" ], basicBody ] ]

    Assert.Equal<(string * string) list>(
        [ "基本情報", "タブの切り替えが2つ以上あります" ],
        unreadSections (read twice)
    )

[<Fact>]
let ``スキルは区分の木と題名付きの表へ読まれる`` () =
    let chart (title: string) : Block =
        Items
            [ { Title = Some title
                Items = [ [ Value("Lv", cell "1"); Value("効果", cell "攻撃") ] ] } ]

    let blocks =
        [ heading 2 "スキル"
          heading 3 "EXスキル"
          heading 4 "防御型"
          chart "守る"
          heading 3 "ノーマルスキル"
          chart "撃つ" ]

    let rows: Row list =
        [ { Key = None
            Fields = [ "Lv", [ Text "1" ]; "効果", [ Text "攻撃" ] ] } ]

    Assert.Equal(
        Skills
            [ { Title = [ Text "EXスキル" ]
                Skills = []
                Children =
                  [ { Title = [ Text "防御型" ]
                      Skills = [ { Title = "守る"; Rows = rows } ]
                      Children = [] } ] }
              { Title = [ Text "ノーマルスキル" ]
                Skills = [ { Title = "撃つ"; Rows = rows } ]
                Children = [] } ],
        onlyContent blocks
    )

    Assert.Equal(render blocks, roundTrip blocks)

[<Fact>]
let ``ボイスは小見出しごとの区分へ読まれる`` () =
    let blocks =
        [ heading 2 "ボイス"
          caption "一般"
          table [ pair "獲得" "条件はクリアされました。"; [ Key(cell "カフェ1") ] ] ]

    Assert.Equal(
        Voice
            [ { Title = Some [ Text "一般" ]
                Lines = [ entry "獲得" "条件はクリアされました。"; { Key = [ Text "カフェ1" ]; Value = [] } ] } ],
        onlyContent blocks
    )

    Assert.Equal(render blocks, roundTrip blocks)

[<Fact>]
let ``role-playの参照には基本情報のプロフィールと紹介文までが残る`` () =
    // 入手方法・ステータス・装備は性能データで、role-playには使わない。
    Assert.Equal(
        "## 基本情報\n\n- 画像: ![立ち絵](https://example.com/a.png)\n- 名前: ユウカ\n- CV\n\n"
        + "**基本情報**\n\n紹介文\n\n## ボイス\n\n- 獲得: セリフ\n",
        rolePlayMarkdown (basicSection @ [ heading 2 "ボイス"; table [ pair "獲得" "セリフ" ] ])
    )

[<Fact>]
let ``スタイルごとに分かれた基本情報はスタイルごとに入手方法から先が落ちる`` () =
    let profile =
        "- 画像: ![立ち絵](https://example.com/a.png)\n- 名前: ユウカ\n- CV\n\n**基本情報**\n\n紹介文\n"

    Assert.Equal(
        "## 基本情報\n\nタブで切り替えられる。\n\n"
        + $"### 防御型\n\n%s{profile}\n"
        + $"### 攻撃型\n\n%s{profile}",
        rolePlayMarkdown styledBasicSection
    )

[<Fact>]
let ``スタイルごとに分かれた基本情報はタブの後ろからも入手方法から先が落ちる`` () =
    // 全てのスタイルに共通する入手方法がタブの後ろに置かれたページ。
    let markdown =
        rolePlayMarkdown (styledBasicSection @ [ caption "入手方法"; paragraph "通常募集の後ろ" ])

    Assert.DoesNotContain("通常募集の後ろ", markdown)
    Assert.EndsWith("**基本情報**\n\n紹介文\n", markdown)

[<Fact>]
let ``読めずに汎用の木のまま持つタブの基本情報もタブごとに入手方法から先が落ちる`` () =
    // 専用の型で読めない節は、汎用の木の上で専用の型と同じ所を落とす。
    let unreadable = basicBody @ [ caption "隠しステータス"; paragraph "不明" ]

    Assert.Equal(
        "## 基本情報\n\n**防御型**\n\n"
        + "- 画像: ![立ち絵](https://example.com/a.png)\n- 名前: ユウカ\n- CV\n\n"
        + "**基本情報**\n\n紹介文\n",
        rolePlayMarkdown [ heading 2 "基本情報"; Tabs [ [ Text "防御型" ], unreadable ] ]
    )
