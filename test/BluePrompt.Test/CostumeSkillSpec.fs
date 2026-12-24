module BluePrompt.Test.CostumeSkillSpec

open Falco.Markup
open Xunit
open BluePrompt
open BluePrompt.Article
open BluePrompt.Test
open BluePrompt.Test.WikiruFixture

/// プロフィールの表。フルネームのセルの中身を受け取る。
let private profile (fullName: XmlNode list) : XmlNode =
    Elem.table
        []
        [ Elem.tr
              []
              [ Elem.th [] [ Text.raw "画像" ]
                Elem.td [] [ Elem.img [ Attr.src "https://example.com/a.png"; Attr.alt "立ち絵" ] ] ]
          Elem.tr [] [ Elem.th [] [ Text.raw "フルネーム" ]; Elem.td [] fullName ] ]

/// ふりがなをruby要素で持つフルネーム。
let private rubyName (family: string) (reading: string) (given: string) : XmlNode list =
    [ Elem.create "ruby" [] [ Text.raw family; Elem.create "rt" [] [ Text.raw reading ] ]
      Text.raw given ]

/// プロフィールと、追加の節を持つ生徒ページの記事。
let private studentArticle (fullName: XmlNode list) (rest: XmlNode list) : Article =
    articleOf WikiruDom.costumeNoise ([ Text.h2 "基本情報"; profile fullName ] @ rest)

[<Fact>]
let ``フルネームはふりがなを捨てて読まれる`` () =
    Assert.Equal(
        Some "早瀬ユウカ",
        CostumeSkill.fullName (studentArticle (rubyName "早瀬" "はやせ" "ユウカ") [])
    )

[<Fact>]
let ``括弧で手書きされたふりがなも落ちる`` () =
    Assert.Equal(Some "清澄アキラ", CostumeSkill.fullName (studentArticle [ Text.raw "清澄(きよすみ)アキラ" ] []))

[<Fact>]
let ``フルネームが空欄か項目が無ければ読めない`` () =
    Assert.Equal(None, CostumeSkill.fullName (studentArticle [] []))

    Assert.Equal(None, CostumeSkill.fullName (articleOf WikiruDom.costumeNoise [ Text.h2 "基本情報" ]))

/// ページ名とフルネームと、姓を補った名前。
let private familyNamed: (string * string * string) list =
    [ // 衣装の接尾辞はページ名の側に残したまま、姓を前へ置く。
      "アイリ（バンド）", "栗村アイリ", "栗村アイリ（バンド）"
      // プロフィールのフルネームが名前だけの生徒でも、名前を二重にしない。
      "ケイ", "ケイ", "ケイ"
      // ページ名の側が既に姓を含むコラボの生徒で、姓を二重にしない。
      "御坂美琴", "御坂美琴", "御坂美琴" ]

[<Fact>]
let ``familyNamedPageNameはフルネームの姓をページ名の前へ置く`` () =
    Assert.Equal<string list>(
        familyNamed |> List.map (fun (_, _, expected) -> expected),
        familyNamed
        |> List.map (fun (pageName, fullName, _) ->
            CostumeSkill.familyNamedPageName pageName (Some fullName))
    )

[<Fact>]
let ``familyNamedPageNameはフルネームが無ければ止まる`` () =
    Expect.raises (CostumeSkill.StudentFullNameNotFound "ユウカ") (fun () ->
        CostumeSkill.familyNamedPageName "ユウカ" None)

[<Fact>]
let ``familyNamedPageNameはページ名と繋がらないフルネームで止まる`` () =
    // 姓を機械的に前へ置くと別人の名前を作ってしまうため、繋がらない時は書き出さない。
    Expect.raises (CostumeSkill.StudentFullNameMismatch("ユウカ", "早瀬ハルカ")) (fun () ->
        CostumeSkill.familyNamedPageName "ユウカ" (Some "早瀬ハルカ"))

[<Fact>]
let ``unplayableDisplayNameはフルネームが無ければページ名をそのまま使う`` () =
    // 連邦生徒会長やアロナのように、姓名が明かされていない人物でも書き出せる。
    Assert.Equal("アロナ", CostumeSkill.unplayableDisplayName "アロナ" None)

[<Fact>]
let ``unplayableDisplayNameはページ名と繋がらないフルネームで止まる`` () =
    // 姓を補えない時に黙ってページ名へ落とすと、読み方の崩れに気付けない。
    Expect.raises (CostumeSkill.StudentFullNameMismatch("リン", "不知火カヤ")) (fun () ->
        CostumeSkill.unplayableDisplayName "リン" (Some "不知火カヤ"))

[<Fact>]
let ``sectionTitlesはh2の見出しだけを現れる順に重複なく拾う`` () =
    // ページ側の事情で見出しが重複しても、「ボイス・ボイス」のような説明文にしない。
    let article =
        articleOfBlocks (
            section 2 "ボイス" [ "本文" ]
            @ section 3 "内訳" [ "本文" ]
            @ section 2 "基本情報" [ "本文" ]
            @ section 2 "ボイス" [ "本文" ]
        )

    Assert.Equal<string list>([ "ボイス"; "基本情報" ], CostumeSkill.sectionTitles article)

[<Fact>]
let ``studentSkillMarkdownはフロントマターと出典とナレッジを含む`` () =
    let skill =
        CostumeSkill.studentSkillMarkdown
            "costume-yuuka"
            "ユウカ"
            None
            (studentArticle (rubyName "早瀬" "はやせ" "ユウカ") [ Text.h2 "ボイス"; Text.p "セリフ" ])

    Assert.StartsWith("---\nname: costume-yuuka\n", skill)
    // 説明はスキルの一覧としてモデルのコンテキストへ載るため、
    // 生徒ごとに変わるのが名前だけの短い1文であることを固定する。
    Assert.Contains("\ndescription: Facts about Blue Archive student 早瀬ユウカ.\n", skill)
    Assert.Contains("\nuser-invocable: false\n", skill)
    Assert.Contains("https://bluearchive.wikiru.jp/?%E3%83%A6%E3%82%A6%E3%82%AB", skill)
    // 愛用品の節を持たないページで、存在しない節を存在すると宣言しない。
    Assert.Contains("- セクションは基本情報・ボイスです\n", skill)
    Assert.Contains("## 基本情報\n\n- 画像: ![立ち絵](https://example.com/a.png)\n", skill)

[<Fact>]
let ``studentSkillMarkdownは節が1つも無ければ止まる`` () =
    // 何が載っているかを述べない壊れた説明のスキルを書き出さない。
    Expect.raises (CostumeSkill.StudentSectionNotFound "ユウカ") (fun () ->
        CostumeSkill.studentSkillMarkdown
            "costume-yuuka"
            "ユウカ"
            None
            (articleOfBlocks [ Paragraph [ Text "本文だけ" ] ]))

[<Fact>]
let ``unplayableSkillMarkdownの説明は登場人物として姓を補った名前を述べる`` () =
    // 未実装の生徒も生徒なので、wikiruのレアリティの表記のNPCとは呼ばない。
    let skill =
        CostumeSkill.unplayableSkillMarkdown
            "costume-rin"
            "リン"
            None
            (studentArticle (rubyName "七神" "なながみ" "リン") [])

    Assert.StartsWith("---\nname: costume-rin\n", skill)
    Assert.Contains("\ndescription: Facts about Blue Archive character 七神リン.\n", skill)
    Assert.Contains("『ブルーアーカイブ』の登場人物「リン」の", skill)
    Assert.DoesNotContain("NPC", skill)
    // 補足が無ければ節を置かない。
    Assert.DoesNotContain("# 補足", skill)

[<Fact>]
let ``補足の別名は説明へ並び本文はナレッジの手前に置かれる`` () =
    let supplement: Frontmatter.Supplement =
        { Aliases = [ "ミリア"; "慈愛の怪盗" ]
          Body = "- 名前は場面で使い分けます" }

    let skill =
        CostumeSkill.unplayableSkillMarkdown
            "costume-akira"
            "アキラ"
            (Some supplement)
            (studentArticle (rubyName "清澄" "きよすみ" "アキラ") [])

    Assert.Contains(
        "\ndescription: Facts about Blue Archive character 清澄アキラ, also known as ミリア, 慈愛の怪盗.\n",
        skill
    )

    Assert.Contains("\n# 補足\n\n- 名前は場面で使い分けます\n\n# ナレッジ\n", skill)
