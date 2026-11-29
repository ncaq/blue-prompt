module BluePrompt.Test.OpenWebuiKnowledgeSpec

open System
open System.Text
open Xunit
open BluePrompt
open BluePrompt.OpenWebuiKnowledge
open BluePrompt.Test.TestPaths

/// Markdownの参照ファイルと、Markdownではない参照ファイルへリンクするスキル。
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

/// ファイルを置いたスキルディレクトリからKnowledgeコレクションの定義を組み立てる。
let private buildFrom (files: (string * string) list) : Knowledge =
    use directory = new TemporaryDirectory(files)
    buildKnowledge directory.Path

/// reference.mdの中身を受け取って、そこから作られる断片のファイル名を並べる。
/// SKILL.mdの本文の断片は、どの中身でも変わらないので除く。
let private referenceFileNames (reference: string) : string list =
    (buildFrom [ "SKILL.md", skillMd; "reference.md", reference; "reference.json", "{}" ]).Files
    |> List.choose (fun file ->
        match file.FileName.Name with
        | "appellation-SKILL.md" -> None
        | name -> Some name)

[<Fact>]
let ``SKILL.mdの本文とMarkdownの参照ファイルがKnowledgeになる`` () =
    let knowledge =
        buildFrom
            [ "SKILL.md", skillMd
              "reference.md", "## 学校\n\n中身。\n"
              "reference.json", """{"entries":[]}""" ]

    Assert.Equal(
        { Form =
            { Name = "appellation"
              Description = "呼称の一覧を引くスキル。" }
          Files =
            [ // フロントマターはClaude Codeがスキルを選ぶための情報なので、本文だけを持ち込む。
              { FileName = Paths.parseRelativeFile "appellation-SKILL.md"
                Content =
                  "呼び方を調べるためのスキルです。\n\n"
                  + "- [reference.md](./reference.md): 呼称一覧\n"
                  + "- [reference.json](./reference.json): 機械読み出し用JSON\n" }
              { FileName = Paths.parseRelativeFile "appellation-reference.md"
                Content = "## 学校\n\n中身。\n" }
              // スクリプトで引くためのJSONはOpen WebUIでは実行する主体がおらず、
              // 埋め込んでも役に立たないので含めない。
              ] },
        knowledge
    )

/// 単体では分割の上限に収まり、2つ並べると超える大きさの節を作る。
/// 上限の値を変えてもテストの意図が保たれるように、定数から大きさを導く。
let private section (name: string) : string =
    let line = "呼称の行。\n"
    let lineCount = maxFragmentBytes * 3 / 4 / Encoding.UTF8.GetByteCount line

    $"## %s{name}\n\n" + String.replicate lineCount line

/// 見出しの並びと、そこから作られる断片のファイル名。
let private fragmentNames: (string list * string list) list =
    [ // 大きな参照ファイルは見出しの単位のファイルへ分かれる。
      [ "学校A"; "学校B" ], [ "appellation-reference-学校A.md"; "appellation-reference-学校B.md" ]
      // 同じ見出しが繰り返されても、2つ目以降へ連番が付いて衝突しない。
      [ "同じ名前"; "同じ名前" ], [ "appellation-reference-同じ名前.md"; "appellation-reference-同じ名前-2.md" ]
      // ファイル名に使えない文字は見出しから落とされる。
      [ "対策委員会/補習"; "普通" ], [ "appellation-reference-対策委員会-補習.md"; "appellation-reference-普通.md" ] ]

[<Fact>]
let ``断片のファイル名は見出しから重複なく組み立てられる`` () =
    Assert.Equal<(string list * string list) list>(
        fragmentNames,
        fragmentNames
        |> List.map (fun (headings, _) ->
            headings, referenceFileNames (headings |> List.map section |> String.concat ""))
    )

[<Fact>]
let ``ファイル名に使えない文字はコレクションの名前からも落とされる`` () =
    // コレクションの名前はフロントマターという入力に由来するため、
    // 区切り文字が残ると生成物のディレクトリの外へ書き出せてしまう。
    let skill =
        "---\nname: ../../escape\ndescription: 外へ出るスキル。\n---\n\n呼び方を調べるためのスキルです。\n"

    // 書き出しは生成物のディレクトリへ足されるため、階層を持たない1つの名前でなければならない。
    Assert.Equal<string list>(
        [ "..-..-escape-SKILL.md" ],
        (buildFrom [ "SKILL.md", skill ]).Files |> List.map _.FileName.PathDisplay
    )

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

    Assert.All(
        referenceFileNames (headings |> List.map section |> String.concat ""),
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

    match referenceFileNames (section (shared + "前半") + section (shared + "後半")) with
    // 切り詰めた時点で同じ名前になるため、先着以外へ連番が足される。
    | [ first; second ] ->
        Assert.Equal(first.Replace(".md", "-2.md", StringComparison.Ordinal), second)
    | names -> Assert.Fail $"断片が2つではありません: %A{names}"

[<Fact>]
let ``出典の行は全ての断片へ配られる`` () =
    let source = "出典: [ユウカ（体操服） - ブルーアーカイブ(ブルアカ)攻略有志Wiki](https://example.com/yuuka)"

    let knowledge =
        buildFrom
            [ "SKILL.md", skillMd
              "reference.md", $"%s{source}\n\n" + section "学校A" + section "学校B"
              "reference.json", "{}" ]

    // 記事名が本文に入ることで、衣装違いのような似た文書を検索で区別できる。
    // 出典の行だけの短い断片は、検索結果の枠を実データから奪うので作らない。
    Assert.Equal<(string * bool) list>(
        [ "appellation-SKILL.md", false
          "appellation-reference-学校A.md", true
          "appellation-reference-学校B.md", true ],
        knowledge.Files
        |> List.map (fun file ->
            file.FileName.Name, file.Content.StartsWith(source, StringComparison.Ordinal))
    )
