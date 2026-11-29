module BluePrompt.Test.TemplateSpec

open Xunit
open BluePrompt.Template
open BluePrompt.Test

[<Fact>]
let ``プレースホルダへ名前ごとの値を差し込む`` () =
    // 同じ名前が繰り返されれば、その全てへ差し込む。
    Assert.Equal(
        Ok "呼称と台詞と呼称\n",
        render
            (Map [ "appellation", "呼称"; "voice", "台詞" ])
            "{{appellation}}と{{voice}}と{{appellation}}\n"
    )

[<Fact>]
let ``値の無いプレースホルダはUnresolvedになる`` () =
    // プレースホルダの書き間違いで、差し込むはずの内容が黙って落ちるのを防ぐ。
    // 名前の対応が取れているプレースホルダがあっても、一部だけ差し込んだ結果は返さない。
    Assert.Equal(
        Error { Unresolved = [ "typo" ]; Unused = [] },
        render (Map [ "appellation", "呼称" ]) "{{appellation}}と{{typo}}"
    )

[<Fact>]
let ``テンプレートに無い名前へ渡した値はUnusedになる`` () =
    // テンプレートから消したプレースホルダへ値を渡し続けているのを見つける。
    Assert.Equal(
        Error
            { Unresolved = []
              Unused = [ "voice" ] },
        render (Map [ "voice", "台詞" ]) "本文だけのテンプレート"
    )

[<Fact>]
let ``差し込んだ値の中のプレースホルダは展開されない`` () =
    // 走査の対象をテンプレートだけに留めて、値の中身が二重に解釈されないようにする。
    let values = Map [ "appellation", "{{voice}}"; "voice", "展開された" ]

    Assert.Equal(Ok "{{voice}} 展開された", render values "{{appellation}} {{voice}}")

[<Fact>]
let ``renderOrFailは食い違ったテンプレートのパスを添えて止まる`` () =
    let templatePath = TestPaths.fakeFile "SKILL.template.md"

    Expect.raises
        (PlaceholderMismatch(
            templatePath,
            { Unresolved = []
              Unused = [ "appellation" ] }
        ))
        (fun () -> renderOrFail templatePath (Map [ "appellation", "呼称" ]) "本文だけ")
