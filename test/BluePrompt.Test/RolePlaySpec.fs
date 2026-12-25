module BluePrompt.Test.RolePlaySpec

open System.Threading.Tasks
open Singulink.IO
open Xunit
open BluePrompt
open BluePrompt.Appearance.Type
open BluePrompt.Article
open BluePrompt.Costume
open BluePrompt.RolePlay
open BluePrompt.Test
open BluePrompt.Test.TestPaths

/// ボイスの節だけを持つ衣装を組み立てる。
/// セリフは脚注を1つ参照し、その脚注の本文をnoteにする。
/// 脚注のラベルはwikiruのページごとに1から数えるので、どの衣装でも"1"にする。
let private costume (pageName: string) (line: string) (note: string) : Costume =
    { PageName = pageName
      Source = Wikiru.pageUri pageName
      Preamble = []
      Sections =
        [ { Title = [ Text "ボイス" ]
            Content =
              Voice
                  [ { Title = None
                      Lines =
                        [ { Key = [ Text "ログイン" ]
                            Value = [ Text line; FootnoteReference "1" ] } ] } ] } ]
      Footnotes = [ { Label = "1"; Content = [ Text note ] } ] }

/// スタイルで姿の変わらない衣装の姿の鍵。
let private plain (page: string) : FigureKey = { Page = page; Style = None }

[<Fact>]
let ``衣装は出典のページ名の見出しと出典の行の下へ中身を収める`` () =
    // 参照データの見出しは二段目から始まるので、一段目の衣装の見出しの下へそのまま入る。
    // 節と節の間に空行が無いと、見出しが前の本文へ吸着してMarkdownが壊れる。
    let url = (Wikiru.pageUri "ユウカ").AbsoluteUri

    Assert.Equal(
        "# 衣装: ユウカ\n\n"
        + $"出典: [ユウカ - ブルーアーカイブ(ブルアカ)攻略有志Wiki](%s{url})\n\n"
        + "## ボイス\n\n"
        + "- ログイン: おはよう[^1]\n\n"
        + "[^1]: 注",
        costumesMarkdown Map.empty Map.empty [ costume "ユウカ" "おはよう" "注" ]
    )

[<Fact>]
let ``基本情報の無い衣装は、中身の後へ出どころごとに分けた見た目の節を持つ`` () =
    // タグは記事の木を通さずに差し込むので、表記の`_`がエスケープされない。
    // 脚注の定義は全ての衣装の後にまとまるので、見た目の節はその手前に入る。
    let appearances =
        Map
            [ plain "ユウカ",
              { empty with
                  Head =
                      { empty.Head with
                          Halo = [ tinted Black Halo ]
                          HairLength = Some VeryLongHair } } ]

    let url = (Wikiru.pageUri "ユウカ").AbsoluteUri

    Assert.Equal(
        "# 衣装: ユウカ\n\n"
        + $"出典: [ユウカ - ブルーアーカイブ(ブルアカ)攻略有志Wiki](%s{url})\n\n"
        + "## ボイス\n\n"
        + "- ログイン: おはよう[^1]\n\n"
        + "## 見た目\n\n"
        + "### danbooruのタグ\n\n"
        + "- 頭\n"
        + "  - ヘイロー: `black_halo`\n"
        + "  - 髪の長さ: `very_long_hair`\n\n"
        + "[^1]: 注",
        costumesMarkdown Map.empty appearances [ costume "ユウカ" "おはよう" "注" ]
    )

[<Fact>]
let ``見た目の文章は、danbooruのタグの手前へ書いたまま入る`` () =
    // 文章は手で書いたMarkdownなので、記事の木を通さずに差し込む。
    let appearances =
        Map
            [ plain "ユウカ",
              { empty with
                  Feet = { Shoes = [ wear Sneakers ] } } ]

    let descriptions = Map [ plain "ユウカ", "細身で色白。\n「モード2」になる。" ]

    Assert.Contains(
        "## 見た目\n\n"
        + "### 文章\n\n"
        + "細身で色白。\n「モード2」になる。\n\n"
        + "### danbooruのタグ\n\n- 足\n  - 靴: `sneakers`\n\n",
        costumesMarkdown descriptions appearances [ costume "ユウカ" "おはよう" "注" ]
    )

[<Fact>]
let ``タグの無い衣装でも、文章があれば見た目の節を持つ`` () =
    let markdown =
        costumesMarkdown (Map [ plain "ユウカ", "細身で色白。" ]) Map.empty [ costume "ユウカ" "おはよう" "注" ]

    Assert.Contains("## 見た目\n\n### 文章\n\n細身で色白。\n\n", markdown)
    Assert.DoesNotContain("danbooruのタグ", markdown)

/// 見た目の文章を読むスキルが持つ、衣装のページ名。
let private yuukaPages = Set [ "ユウカ"; "ユウカ（体操服）" ]

[<Fact>]
let ``別の生徒の名前の見た目の文章はDescriptionTargetUnknownになる`` () : Task =
    task {
        // 生徒の一覧にある名前でも、そのスキルの衣装でなければ、どの本文にも載らない。
        use directory = new TemporaryDirectory([ "appearance/noa.md", "文章\n" ])

        do!
            Expect.raisesAsync
                (DescriptionTargetUnknown(directory.File "appearance/noa.md"))
                (fun () -> readDescriptions yuukaPages directory.Path)
    }

[<Fact>]
let ``readDescriptionsは姿の名前のファイルを姿の鍵から引く表にする`` () : Task =
    task {
        use directory =
            new TemporaryDirectory(
                [ "appearance/yuuka.md", "素の文章\n"; "appearance/yuuka-track.md", "体操服の文章\n" ]
            )

        let! descriptions = readDescriptions yuukaPages directory.Path

        Assert.Equal<Map<FigureKey, string>>(
            Map [ plain "ユウカ", "素の文章"; plain "ユウカ（体操服）", "体操服の文章" ],
            descriptions
        )
    }

[<Fact>]
let ``readDescriptionsはスタイルの姿の名前のファイルをスタイルの鍵で引く表にする`` () : Task =
    task {
        use directory =
            new TemporaryDirectory([ "appearance/shun-small-swimsuit.md", "シュエリンの文章\n" ])

        let! descriptions = readDescriptions (Set [ "シュン（水着）" ]) directory.Path

        Assert.Equal<Map<FigureKey, string>>(
            Map
                [ { Page = "シュン（水着）"
                    Style = Some "シュエリン（水着）" },
                  "シュエリンの文章" ],
            descriptions
        )
    }

[<Fact>]
let ``appearanceディレクトリの無いスキルは見た目の文章を持たない`` () : Task =
    task {
        use directory = new TemporaryDirectory([])
        let! descriptions = readDescriptions yuukaPages directory.Path
        Assert.Empty descriptions
    }

[<Fact>]
let ``生徒の一覧に無い名前の見た目の文章はDescriptionTargetUnknownになる`` () : Task =
    task {
        // 名前を書き間違えると、書いた文章が本文へ黙って載らない。
        use directory = new TemporaryDirectory([ "appearance/yuka.md", "文章\n" ])

        do!
            Expect.raisesAsync
                (DescriptionTargetUnknown(directory.File "appearance/yuka.md"))
                (fun () -> readDescriptions yuukaPages directory.Path)
    }

[<Fact>]
let ``空の見た目の文章はDescriptionEmptyになる`` () : Task =
    task {
        use directory = new TemporaryDirectory([ "appearance/yuuka.md", "\n" ])

        do!
            Expect.raisesAsync (DescriptionEmpty(directory.File "appearance/yuuka.md")) (fun () ->
                readDescriptions yuukaPages directory.Path)
    }

[<Fact>]
let ``見た目の節は、立ち絵の画像を持つ基本情報の節の直後に入る`` () =
    let appearances =
        Map
            [ plain "ユウカ",
              { empty with
                  Feet = { Shoes = [ wear Sneakers ] } } ]

    let withProfile =
        { costume "ユウカ" "おはよう" "注" with
            Preamble =
                [ Heading(2, [ Text "基本情報" ])
                  Paragraph [ Text "プロフィール" ]
                  Heading(3, [ Text "紹介" ])
                  Paragraph [ Text "紹介文" ] ] }

    let markdown = costumesMarkdown Map.empty appearances [ withProfile ]

    // 基本情報の下の小見出しは基本情報の節の一部なので、その後ろへ入る。
    Assert.Contains(
        "### 紹介\n\n紹介文\n\n"
        + "## 見た目\n\n### danbooruのタグ\n\n- 足\n  - 靴: `sneakers`\n\n"
        + "## ボイス\n\n",
        markdown
    )

[<Fact>]
let ``見た目が無い衣装と、値が1つも無い見た目の衣装は、見た目の節を持たない`` () =
    // ページ名が表に無い衣装と、表にあっても値を1つも持たない衣装。
    let appearances = Map [ plain "ユウカ（体操服）", empty ]

    let markdown =
        costumesMarkdown
            Map.empty
            appearances
            [ costume "ユウカ" "通常のセリフ" "通常の注"; costume "ユウカ（体操服）" "体操服のセリフ" "体操服の注" ]

    Assert.DoesNotContain("見た目", markdown)

[<Fact>]
let ``生徒の一覧の全ての姿が、生成した見た目を持つ`` () =
    // 生徒を足した後に見た目を生成し直していないと、その姿だけ見た目の節が黙って付かない。
    let missing =
        Roster.figures Roster.students
        |> List.choose (fun figure ->
            if Map.containsKey (figureKey figure) generatedAppearances then
                None
            else
                Some figure.Name)

    Assert.Equal<string list>([], missing)

/// 基本情報をスタイルごとのタブに分けた衣装。
let private styledCostume: Costume =
    let style (name: string) : Style =
        { Name = [ Text name ]
          Content =
            Basic
                { Portrait = None
                  Profile =
                    [ { Key = [ Text "名前" ]
                        Value = [ Text name ] } ]
                  Introduction = []
                  Appearances = []
                  Acquisition = []
                  Status = []
                  Equipment = []
                  Supplement = [] } }

    { costume "シュン（水着）" "おはよう" "注" with
        Preamble = []
        Sections =
            { Title = [ Text "基本情報" ]
              Content = Styled([], [ style "シュン（水着）"; style "シュエリン（水着）" ], []) }
            :: (costume "シュン（水着）" "おはよう" "注").Sections }

[<Fact>]
let ``スタイルで姿の変わる衣装は、見た目の節をスタイルの名前の小節に分ける`` () =
    let key (style: string) : FigureKey =
        { Page = "シュン（水着）"; Style = Some style }

    let appearances =
        Map
            [ key "シュン（水着）",
              { empty with
                  Head =
                      { empty.Head with
                          HairLength = Some VeryLongHair } }
              key "シュエリン（水着）",
              { empty with
                  Head =
                      { empty.Head with
                          Hairstyle = [ Twintails ] } } ]

    let descriptions = Map [ key "シュエリン（水着）", "子供の姿。" ]

    // 基本情報のスタイルの小節と同じ名前の小節を、基本情報の節の後へ並べる。
    Assert.Contains(
        "### シュエリン（水着）\n\n- 名前: シュエリン（水着）\n\n"
        + "## 見た目\n\n"
        + "### シュン（水着）\n\n#### danbooruのタグ\n\n- 頭\n  - 髪の長さ: `very_long_hair`\n\n"
        + "### シュエリン（水着）\n\n#### 文章\n\n子供の姿。\n\n"
        + "#### danbooruのタグ\n\n- 頭\n  - 髪型: `twintails`\n\n"
        + "## ボイス\n\n",
        costumesMarkdown descriptions appearances [ styledCostume ]
    )

[<Fact>]
let ``スタイルで姿の変わらない衣装は、スタイルに分かれた基本情報の後へ見た目を1つ置く`` () =
    let markdown =
        costumesMarkdown
            Map.empty
            (Map
                [ plain "シュン（水着）",
                  { empty with
                      Head =
                          { empty.Head with
                              Hairstyle = [ Twintails ] } } ])
            [ styledCostume ]

    Assert.Contains(
        "- 名前: シュエリン（水着）\n\n"
        + "## 見た目\n\n### danbooruのタグ\n\n- 頭\n  - 髪型: `twintails`\n\n"
        + "## ボイス\n\n",
        markdown
    )

[<Fact>]
let ``基本情報を専用の型で読めなくても、タブのラベルのスタイルの見た目を載せる`` () =
    // タブの中に知らない小見出しが1つ増えただけで、基本情報は汎用の木のままになる。
    // 読めなかったことは生成の時に警告が出るので、見た目まで落として生成を止めることはしない。
    let panel (name: string) : Inline list * Block list =
        [ Text $"%s{name}（水着）" ], [ Paragraph [ Text $"%s{name}のプロフィール" ] ]

    let unreadable =
        { styledCostume with
            Sections =
                { Title = [ Text "基本情報" ]
                  Content =
                    Other(
                        [ Tabs [ panel "シュン"; panel "シュエリン" ] ],
                        Some "知らない小見出しがあります: 隠しステータス"
                    ) }
                :: List.tail styledCostume.Sections }

    let markdown =
        costumesMarkdown
            (Map
                [ { Page = "シュン（水着）"
                    Style = Some "シュエリン（水着）" },
                  "子供の姿。" ])
            Map.empty
            [ unreadable ]

    Assert.Contains(
        "シュエリンのプロフィール\n\n## 見た目\n\n### シュエリン（水着）\n\n#### 文章\n\n子供の姿。\n\n## ボイス",
        markdown
    )

[<Fact>]
let ``基本情報のスタイルに無いスタイルの見た目はStyleUnknownになる`` () =
    // wikiruのタブのラベルが変わると、その姿の見た目が本文へ黙って載らない。
    let key =
        { Page = "シュン（水着）"
          Style = Some "シュエリン" }

    Expect.raises (StyleUnknown("シュン（水着）", "シュエリン")) (fun () ->
        costumesMarkdown (Map [ key, "子供の姿。" ]) Map.empty [ styledCostume ])

    // 基本情報がスタイルに分かれていない衣装では、スタイルを持つ鍵はどれも当たらない。
    Expect.raises (StyleUnknown("ユウカ", "シュエリン")) (fun () ->
        costumesMarkdown
            Map.empty
            (Map [ { Page = "ユウカ"; Style = Some "シュエリン" }, empty ])
            [ costume "ユウカ" "おはよう" "注" ])

[<Fact>]
let ``衣装を繋ぐと脚注のラベルが全体の通し番号になる`` () =
    // 衣装はどれも脚注を1から数えるので、そのまま繋ぐと定義が重なり、
    // GFMでは後の衣装の脚注が捨てられて、参照が前の衣装の脚注を指してしまう。
    let markdown =
        costumesMarkdown
            Map.empty
            Map.empty
            [ costume "ユウカ" "通常のセリフ" "通常の注"; costume "ユウカ（体操服）" "体操服のセリフ" "体操服の注" ]

    Assert.Contains("通常のセリフ[^1]", markdown)
    Assert.Contains("体操服のセリフ[^2]", markdown)
    Assert.EndsWith("[^1]: 通常の注\n[^2]: 体操服の注", markdown)

[<Fact>]
let ``生徒個別スキルのskill.jsonは読み戻すと元の衣装になる`` () =
    // role-playスキルはwikiruへアクセスせず、このJSONだけから衣装を組み立てる。
    let original = costume "ユウカ" "おはよう" "注"
    Assert.Equal(original, JsonCodec.deserialize<Costume.Costume> (JsonCodec.serialize original))

[<Fact>]
let ``一段目の見出しを持つ衣装はCostumeHeadingErrorになる`` () =
    // 衣装の節は一段目の見出しを立てた下へ中身を収めるため、
    // 中身が一段目の見出しを持つと節の切れ目が消えて、
    // 以降の内容が別の衣装の兄弟として並ぶ。
    let broken =
        { costume "ユウカ" "おはよう" "注" with
            Preamble = [ Heading(1, [ Text "基本情報" ]) ] }

    Expect.raises (CostumeHeadingError "ユウカ") (fun () ->
        costumesMarkdown Map.empty Map.empty [ broken ])

[<Fact>]
let ``readQuotesはファイル名の順に発言を読む`` () : Task =
    task {
        use directory =
            new TemporaryDirectory(
                [ "quote/seminar.md", "## 会計の話\n\n本文\n"; "quote/budget.md", "## 予算の話\n\n本文\n" ]
            )

        let! quotes = readQuotes directory.Path

        Assert.Equal<string list>([ "## 予算の話\n\n本文"; "## 会計の話\n\n本文" ], quotes)
    }

[<Fact>]
let ``quoteディレクトリの無いスキルは発言を持たない`` () : Task =
    task {
        // 発言は手書きなので、用意していない生徒が居る。
        use directory = new TemporaryDirectory([])
        let! quotes = readQuotes directory.Path
        Assert.Empty quotes
    }

[<Fact>]
let ``見出しから始まらない発言はQuoteShapeErrorになる`` () : Task =
    task {
        // 見出しが無いと、節へ並べた時に発言と発言の切れ目が消える。
        use directory = new TemporaryDirectory([ "quote/budget.md", "本文だけ\n" ])

        do!
            Expect.raisesAsync (QuoteShapeError(directory.File "quote/budget.md")) (fun () ->
                readQuotes directory.Path)
    }

[<Fact>]
let ``quotesMarkdownは見出しごと節を組み立てる`` () =
    // 発言と発言の間に空行が入らないと、見出しが前の本文へ吸着してMarkdownが壊れる。
    // 区切りは2件以上ある時にしか現れないので、2件を渡して全文を固定する。
    Assert.Equal(
        "# 代表的な発言\n\n"
        + "作中でユウカが実際に話した発言です。\n"
        + "ボイスの短いセリフだけでは掴めない、話の運び方と長い語りの組み立てが分かるものを選んでいます。\n"
        + "そのまま繰り返さず、言葉選びと話の展開の手本として使ってください。\n\n"
        + "## 予算の話\n\n本文\n\n"
        + "## 会計の話\n\n本文",
        quotesMarkdown "ユウカ" [ "## 予算の話\n\n本文"; "## 会計の話\n\n本文" ]
    )

/// character.mdの出どころとして添えるパス。
let private characterPath = fakeFile "character.md"

/// テンプレートの出どころとして添えるパス。
let private templatePath = fakeFile "SKILL.template.md"

[<Fact>]
let ``knowledgeSkillsMarkdownは生徒のナレッジのスキル名を並べる`` () =
    // 全てのスキルが参照するappellationは、本文では別の文が扱うので除く。
    Assert.Equal(
        "- costume-yuuka\n- costume-yuuka-track",
        knowledgeSkillsMarkdown
            characterPath
            [ "costume-yuuka"; "costume-yuuka-track"; "appellation" ]
    )

[<Fact>]
let ``生徒のナレッジが無いとKnowledgeSkillNotFoundになる`` () =
    // 参照先を挙げない壊れた文を書き出さない。
    Expect.raises (KnowledgeSkillNotFound characterPath) (fun () ->
        knowledgeSkillsMarkdown characterPath [ "appellation" ])

/// テンプレートの全てのプレースホルダを、
/// 差し込まれた値だけが並ぶ形で書き出すテンプレート。
/// 配線の取り違えがそのまま出力の順序の違いとして現れる。
[<Literal>]
let private template =
    "{{caller}}\n{{character}}\n{{playing}}\n{{appellation}}\n"
    + "{{costumes}}\n{{quotes}}\n{{knowledgeSkills}}\n"

/// キャラ呼称表のページのURL。
let private appellationSource = (Wikiru.pageUri "キャラ呼称表").AbsoluteUri

/// 呼ぶ側が先生を呼ぶ1件だけを持つ呼称表。
let private appellationOf (caller: string) : Appellation.Document =
    { Source = appellationSource
      Entries =
        [ { School = "ミレニアム"
            Club = Some "セミナー"
            Caller = caller
            Callee = "先生"
            CalleeNote = None
            Name = "先生"
            Note = None } ] }

/// フロントマターのknowledge:の行と本文を受け取って、character.mdとして読む。
let private characterOf (knowledge: string) (body: string) : Frontmatter.Frontmatter =
    Frontmatter.parse
        characterPath
        ("---\nname: yuuka\ndescription: Role-play as Yuuka\n"
         + $"knowledge: %s{knowledge}\n---\n%s{body}")

/// テンプレートへ差し込む値を一通り持つ、ユウカのrole-playスキル。
let private yuuka: RolePlay =
    { Caller = "ユウカ"
      CharacterPath = characterPath
      Character = characterOf "costume-yuuka, appellation" "\n早瀬ユウカの位置付け。\n"
      Costumes = [ costume "ユウカ" "おはよう" "注" ]
      Appearances = Map.empty
      Descriptions = Map.empty
      Quotes = [ "## 予算の話\n\n本文" ]
      Appellation = appellationOf "ユウカ" }

[<Fact>]
let ``renderSkillはフロントマターと差し込んだ本文を並べる`` () =
    Assert.Equal(
        "---\nname: yuuka\ndescription: Role-play as Yuuka\n"
        + "knowledge: costume-yuuka, appellation\n---\n"
        + "\nユウカ\n早瀬ユウカの位置付け。\n"
        + playingRules
        + $"\n出典: [キャラ呼称表 - ブルーアーカイブ(ブルアカ)攻略有志Wiki](%s{appellationSource})\n"
        + "\n| 相手 | 呼称 |\n| --- | --- |\n| 先生 | 先生 |\n\n"
        + costumesMarkdown yuuka.Descriptions yuuka.Appearances yuuka.Costumes
        + "\n"
        + quotesMarkdown "ユウカ" yuuka.Quotes
        + "\n- costume-yuuka\n",
        renderSkill templatePath template yuuka
    )

[<Fact>]
let ``発言と呼称表の行が無い生徒でも、その旨を書いて生成する`` () =
    // 実装されたばかりの生徒は、wikiruの呼称表へ行が足されるまでレコードを持たない。
    // 発言は手書きなので、用意していない生徒では見出しを残さずに節ごと消す。
    let skill =
        renderSkill
            templatePath
            template
            { yuuka with
                Quotes = []
                Appellation = appellationOf "ノア" }

    Assert.Contains("\n呼称表にはまだユウカの行がありません。\n", skill)
    Assert.DoesNotContain("| 相手 | 呼称 |", skill)
    Assert.DoesNotContain("代表的な発言", skill)

[<Fact>]
let ``writeSkillは出力先のディレクトリがまだ無くても書き出す`` () : Task =
    // 入力はinput/に置くので、新しい生徒ではplugins/の側のディレクトリが生成の前には無い。
    task {
        use root =
            new TemporaryDirectory(
                [ "input/role-play/SKILL.template.md", template
                  "input/role-play/skills/yuuka/character.md",
                  "---\nname: yuuka\ndescription: Role-play as Yuuka\n"
                  + "knowledge: costume-yuuka, appellation\n---\n\n早瀬ユウカの位置付け。\n"
                  "costume.json", JsonCodec.serialize (costume "ユウカ" "おはよう" "注")
                  "appellation.json", JsonCodec.serialize (appellationOf "ユウカ") ]
            )

        let! written =
            writeSkill
                "ユウカ"
                (root.Directory "input/role-play")
                (root.Directory "input/role-play/skills/yuuka")
                (root.File "appellation.json")
                [ root.File "costume.json" ]
                Map.empty
                (root.Directory "plugins/role-play/skills/yuuka")

        let output = root.File "plugins/role-play/skills/yuuka/SKILL.md"
        Assert.Equal<IAbsoluteFilePath list>([ output ], written)
        Assert.True(output.Exists)
    }

[<Fact>]
let ``本文の無いcharacter.mdはCharacterBodyNotFoundになる`` () =
    // 衣装とナレッジは0件で止まるのに本文だけ素通りすると、
    // その生徒の位置付けが黙って落ちた本文が生成される。
    Expect.raises (CharacterBodyNotFound characterPath) (fun () ->
        renderSkill
            templatePath
            template
            { yuuka with
                Character = characterOf "costume-yuuka" "" })

[<Fact>]
let ``衣装が無いとCostumeNotFoundになる`` () =
    // 衣装の節を1つも持たない本文を書き出さない。
    Expect.raises (CostumeNotFound "ユウカ") (fun () ->
        renderSkill templatePath template { yuuka with Costumes = [] })

[<Fact>]
let ``renderSkillはテンプレートのプレースホルダが欠けると止まる`` () =
    // 差し込むはずの内容が黙って落ちないようにする。
    Assert.Throws<Template.PlaceholderMismatch>(fun () ->
        renderSkill templatePath "{{caller}}\n" yuuka |> ignore)
