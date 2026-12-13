module BluePrompt.Test.SkillReferenceSpec

open Singulink.IO
open Xunit
open BluePrompt
open BluePrompt.SkillReference
open BluePrompt.Test.TestPaths

/// 本文と、そこから拾う参照ファイルの相対パス。
let private linkTargets: (string * string list) list =
    [ // スキーム付きのURLとページ内アンカーは参照ファイルではない。
      "[wiki](https://example.com/?page) [節](#anchor) [normal.md](./normal.md)", [ "normal.md" ]
      // `./`有りと無しは同じファイルなので1つにまとまる。
      "[a](reference.md) [b](./reference.md)", [ "reference.md" ]
      // リンクの書き方を説明する本文が、存在しない参照ファイルとして止まらないようにする。
      "`[x](inline.md)`\n\n```\n[y](block.md)\n```\n", []
      // 脚注の定義をリンク参照の定義として読むと、脚注の本文が参照先になる。
      "本文[^1]。\n\n[^1]: 注釈\n", []
      // 表示名の括弧やtitleがあっても参照先を読み違えない。
      """[a [b] c](nested.md) [t](titled.md "題名")""", [ "nested.md"; "titled.md" ] ]

[<Fact>]
let ``本文のリンクから参照ファイルだけを拾う`` () =
    Assert.Equal<(string * string list) list>(
        linkTargets,
        linkTargets |> List.map (fun (body, _) -> body, localLinkTargets body)
    )

[<Fact>]
let ``サブディレクトリの参照ファイルも解決される`` () =
    use directory = new TemporaryDirectory([ "sub/data.md", "# 入れ子\n\n中身。\n" ])

    // 実際のパスは書かれた相対パスをスキルディレクトリへ足したもの。
    Assert.Equal<(IRelativeFilePath * IAbsoluteFilePath) list>(
        [ Paths.parseRelativeFile "sub/data.md", directory.File "sub/data.md" ],
        resolveReferences directory.Path (directory.File "SKILL.md") "[data.md](./sub/data.md)"
    )

/// スキルディレクトリのdata.mdだけが実在する時に、解決できない参照。
/// 内容はスキルディレクトリの外へ運ばれるため、スキルディレクトリの外のファイルは読ませない。
let private unresolvable: string list =
    [ // 存在しないファイル。
      "[missing.md](./missing.md)"
      // ディレクトリを遡る参照。
      "[outside.md](../outside.md)"
      // 畳めばスキルディレクトリの中を指すが、`..`を持つ相対パスはそもそも読まない。
      // 外へ出ないことを、畳んだ結果ではなく書かれた形で言えるようにするため。
      "[data.md](sub/../data.md)"
      // 絶対パスは`.`と`..`を持たない相対パスとして読めないので、スキルディレクトリへ足す前に止まる。
      "[passwd](/etc/passwd)" ]

[<Fact>]
let ``解決できない参照はSkillFormatErrorになる`` () =
    use directory = new TemporaryDirectory([ "data.md", "# 中身\n" ])

    Assert.All(
        unresolvable,
        fun body ->
            Assert.Throws<SkillFile.SkillFormatError>(fun () ->
                resolveReferences directory.Path (directory.File "SKILL.md") body |> ignore)
            |> ignore
    )
