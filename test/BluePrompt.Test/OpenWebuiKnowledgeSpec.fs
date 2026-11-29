module BluePrompt.Test.OpenWebuiKnowledgeSpec

open System.IO
open System.Text
open Singulink.IO
open Xunit
open BluePrompt
open BluePrompt.OpenWebuiKnowledge
open BluePrompt.Test

/// スキルディレクトリをテスト用の一時ディレクトリへ組み立てる。
let private makeSkillDirectory (files: (string * string) list) : IAbsoluteDirectoryPath =
    let directory = TestPaths.temporaryDirectory ()
    directory.Create()

    for fileName, content in files do
        File.WriteAllText((directory + Paths.parseRelativeFile fileName).PathExport, content)

    directory

[<Literal>]
let private skillMd =
    """---
name: appellation
description: 呼称の一覧を引くスキル。
---

呼び方を調べるためのスキルです。

- [reference.md](./reference.md): 呼称一覧
- [reference.json](./reference.json): 機械読み出し用JSON
"""

[<Fact>]
let ``フロントマターがKnowledgeFormへ対応付く`` () =
    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", "## 学校\n\n中身。\n"
              "reference.json", "{}" ]

    let knowledge = buildKnowledge directory

    Assert.Equal("appellation", knowledge.Form.Name)
    Assert.Equal("呼称の一覧を引くスキル。", knowledge.Form.Description)

[<Fact>]
let ``SKILL_mdとMarkdownの参照ファイルがファイルになる`` () =
    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", "## 学校\n\n中身。\n"
              "reference.json", "{}" ]

    let fileNames = (buildKnowledge directory).Files |> List.map _.FileName.Name

    Assert.Equal<string list>([ "appellation-SKILL.md"; "appellation-reference.md" ], fileNames)

[<Fact>]
let ``Markdown以外の参照ファイルはKnowledgeへ含めない`` () =
    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", "## 学校\n\n中身。\n"
              "reference.json", """{"entries":[]}""" ]

    let contents = (buildKnowledge directory).Files |> List.map _.Content

    // スクリプトで引くためのJSONはOpen WebUIでは実行する主体がおらず、埋め込んでも役に立たない。
    Assert.DoesNotContain(contents, fun content -> content.Contains "entries")

[<Fact>]
let ``フロントマターはKnowledgeのファイルへ持ち込まない`` () =
    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", "## 学校\n\n中身。\n"
              "reference.json", "{}" ]

    let skill =
        (buildKnowledge directory).Files
        |> List.find (fun file -> file.FileName.Name = "appellation-SKILL.md")

    Assert.DoesNotContain("description:", skill.Content)
    Assert.StartsWith("呼び方を調べるためのスキルです。", skill.Content)

/// 単体では分割の上限に収まり、2つ並べると超える大きさの節を作る。
/// 上限の値を変えてもテストの意図が保たれるように、定数から大きさを導く。
let private section (name: string) =
    let line = "呼称の行。\n"

    let lineCount = maxFragmentBytes * 3 / 4 / Encoding.UTF8.GetByteCount line

    $"## %s{name}\n\n" + String.replicate lineCount line

[<Fact>]
let ``大きな参照ファイルは見出しの単位のファイルへ分かれる`` () =
    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", section "学校A" + section "学校B"
              "reference.json", "{}" ]

    let fileNames = (buildKnowledge directory).Files |> List.map _.FileName.Name

    Assert.Equal<string list>(
        [ "appellation-SKILL.md"
          "appellation-reference-学校A.md"
          "appellation-reference-学校B.md" ],
        fileNames
    )

[<Fact>]
let ``同じ見出しが繰り返されてもファイル名は衝突しない`` () =
    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", section "同じ名前" + section "同じ名前"
              "reference.json", "{}" ]

    let fileNames = (buildKnowledge directory).Files |> List.map _.FileName.Name

    Assert.Equal<string list>(
        [ "appellation-SKILL.md"
          "appellation-reference-同じ名前.md"
          "appellation-reference-同じ名前-2.md" ],
        fileNames
    )

[<Fact>]
let ``ファイル名に使えない文字は見出しから落とされる`` () =
    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", section "対策委員会/補習" + section "普通"
              "reference.json", "{}" ]

    let fileNames = (buildKnowledge directory).Files |> List.map _.FileName.Name

    Assert.Contains("appellation-reference-対策委員会-補習.md", fileNames)

[<Fact>]
let ``ファイル名に使えない文字はコレクションの名前からも落とされる`` () =
    // `toFileNameBase`は見出しだけをサニタイズしていて、
    // コレクションの名前と参照ファイル名から作る先頭部分は素通りする。
    // どちらもフロントマターとリンクという入力に由来するため、
    // 区切り文字が混ざると生成物のディレクトリの外へ書き出せてしまう。
    let skill =
        """---
name: ../../escape
description: 外へ出るスキル。
---

呼び方を調べるためのスキルです。
"""

    let directory = makeSkillDirectory [ "SKILL.md", skill ]

    let files = (buildKnowledge directory).Files

    // 書き出しは生成物のディレクトリへ足されるため、階層を持たない1つの名前でなければならない。
    Assert.All(files, fun file -> Assert.Equal(file.FileName.Name, file.FileName.PathDisplay))

/// ファイルシステムが受け付ける名前の上限。
[<Literal>]
let private maxFileSystemNameBytes = 255

[<Fact>]
let ``長い見出しのファイル名は文字を壊さずに詰められる`` () =
    // 4バイトの文字を並べた見出しで、切り詰めの位置を1バイトずつずらす。
    // コード単位を1つずつ削る実装では、
    // 先頭に置くASCIIの長さによってはサロゲートペアの途中で切れて、
    // 単独のサロゲートを含む名前ができてしまう。
    let headings =
        List.init 4 (fun padding -> String.replicate padding "a" + String.replicate 60 "🌸")

    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", headings |> List.map section |> String.concat ""
              "reference.json", "{}" ]

    let fileNames = (buildKnowledge directory).Files |> List.map _.FileName.Name

    Assert.All(
        fileNames,
        fun fileName ->
            // 拡張子と連番を足してもファイルシステムの上限に収まる。
            Assert.True(Encoding.UTF8.GetByteCount fileName <= maxFileSystemNameBytes)
            // 文字の途中で切れていれば、UTF-8への往復で置換文字へ化けて一致しなくなる。
            Assert.Equal(fileName, Encoding.UTF8.GetString(Encoding.UTF8.GetBytes fileName))
    )

[<Fact>]
let ``切り詰めで同じ名前になる見出しには連番が付く`` () =
    // 上限より長く、上限までは同じ見出しを2つ並べる。
    let shared = String.replicate 300 "a"

    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", section (shared + "前半") + section (shared + "後半")
              "reference.json", "{}" ]

    let fileNames =
        (buildKnowledge directory).Files
        |> List.choose (fun file ->
            if file.FileName.Name.Contains "reference" then
                Some file.FileName.Name
            else
                None)

    // 切り詰めた時点で同じ名前になるため、先着以外へ連番が足される。
    Assert.Equal(2, List.length fileNames)
    Assert.Equal(2, fileNames |> List.distinct |> List.length)
    Assert.EndsWith("-2.md", List.last fileNames)

[<Fact>]
let ``KnowledgeFormはJSONへ往復できる`` () =
    let form =
        { Name = "appellation"
          Description = "呼称の一覧を引くスキル。" }

    Assert.Equal(form, ofJson (toJson form))

[<Fact>]
let ``出典の行は全ての断片へ配られる`` () =
    let source = "出典: [ユウカ（体操服） - ブルーアーカイブ(ブルアカ)攻略有志Wiki](https://example.com/yuuka)"

    let directory =
        makeSkillDirectory
            [ "SKILL.md", skillMd
              "reference.md", $"%s{source}\n\n" + section "学校A" + section "学校B"
              "reference.json", "{}" ]

    let fragments =
        (buildKnowledge directory).Files
        |> List.filter (fun file -> file.FileName.Name.Contains "reference")

    // 記事名が本文に入ることで、衣装違いのような似た文書を検索で区別できる。
    Assert.All(fragments, fun file -> Assert.StartsWith(source, file.Content))
    // 出典の行だけの短い断片は、検索結果の枠を実データから奪うので作らない。
    Assert.Equal<string list>(
        [ "appellation-reference-学校A.md"; "appellation-reference-学校B.md" ],
        fragments |> List.map _.FileName.Name
    )
