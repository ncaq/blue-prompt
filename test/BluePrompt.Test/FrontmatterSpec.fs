module BluePrompt.Test.FrontmatterSpec

open Xunit
open BluePrompt
open BluePrompt.Test

/// 内容の出どころとして添えるパス。
let private path = TestPaths.fakeFile "character.md"

/// 内容をフロントマターと本文へ読む。
let private parse (content: string) : Frontmatter.Frontmatter = Frontmatter.parse path content

[<Fact>]
let ``フロントマターの項目と本文が読まれる`` () =
    // 値はYAMLとして読むので、引用符で囲めば区切りのコロンや先頭の記号も値として書ける。
    // Rawは解釈せずにそのまま持つ。
    // role-playスキルの本文はこれを生成物へ写すため、
    // このリポジトリが読まない項目を書き足しても落ちてはいけない。
    let raw =
        "---\nname: yuuka\ndescription: \"Role-play: [Yuuka]\"\n"
        + "knowledge: costume-yuuka, appellation\nuser-invocable: false\n---"

    let expected: Frontmatter.Frontmatter =
        { Name = "yuuka"
          Description = "Role-play: [Yuuka]"
          Knowledge = [ "costume-yuuka"; "appellation" ]
          Body = "本文"
          Raw = raw }

    Assert.Equal(expected, parse (raw + "\n\n本文\n"))

[<Fact>]
let ``knowledgeを書かないフロントマターは紐付けを持たない`` () =
    Assert.Empty((parse "---\nname: yuuka\ndescription: desc\n---\n\n本文\n").Knowledge)

[<Fact>]
let ``CRLFのファイルでもフロントマターと本文が分かれる`` () =
    let frontmatter =
        parse "---\r\nname: yuuka\r\ndescription: Role-play as Yuuka\r\n---\r\n\r\n本文\r\n"

    Assert.Equal("---\nname: yuuka\ndescription: Role-play as Yuuka\n---", frontmatter.Raw)
    Assert.Equal("本文", frontmatter.Body)

/// 読めないフロントマターの内容。
let private broken: string list =
    [ // フロントマターが無い。
      "本文だけ\n"
      // 閉じの区切り行が無い。開始だけを見て通すと、フロントマターの全体が本文として流れ込む。
      "---\nname: yuuka\n\n本文\n"
      // YAMLとして読めない。
      "---\nname: [yuuka\ndescription: desc\n---\n\n本文\n"
      // 必須のdescriptionが無い。
      "---\nname: yuuka\n---\n\n本文\n" ]

[<Fact>]
let ``読めないフロントマターはSkillFormatErrorになる`` () =
    Assert.All(
        broken,
        fun content ->
            Assert.Throws<SkillFile.SkillFormatError>(fun () -> parse content |> ignore)
            |> ignore
    )

[<Fact>]
let ``補足は別名と本文を持つ`` () =
    let expected: Frontmatter.Supplement =
        { Aliases = [ "ミリア"; "慈愛の怪盗" ]
          Body = "本文" }

    Assert.Equal(expected, Frontmatter.parseSupplement path "---\naliases: ミリア, 慈愛の怪盗\n---\n\n本文\n")

[<Fact>]
let ``補足の項目は全て省略できる`` () =
    let expected: Frontmatter.Supplement = { Aliases = []; Body = "" }
    Assert.Equal(expected, Frontmatter.parseSupplement path "---\n---\n")

[<Fact>]
let ``区切り行の無い補足はSkillFormatErrorになる`` () =
    Assert.Throws<SkillFile.SkillFormatError>(fun () ->
        Frontmatter.parseSupplement path "本文だけ\n" |> ignore)
    |> ignore

[<Fact>]
let ``stripはフロントマターを落として本文だけを残す`` () =
    Assert.Equal("本文", Frontmatter.strip "---\nname: yuuka\n---\n\n本文\n")
    // フロントマターの無い内容はそのまま返す。
    Assert.Equal("本文だけ\n", Frontmatter.strip "本文だけ\n")
