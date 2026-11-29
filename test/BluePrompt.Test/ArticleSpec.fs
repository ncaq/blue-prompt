module BluePrompt.Test.ArticleSpec

open System
open Xunit
open BluePrompt.Article

/// 置いた位置の名前をラベルにした脚注の参照だけを持つ並び。
let private reference (position: string) : Inline list = [ FootnoteReference position ]

/// 置いた位置の名前をラベルにした脚注の参照だけを持つ段落。
let private paragraph (position: string) : Block = Paragraph(reference position)

/// 並びを持てる全ての位置へ、脚注の参照を1つずつ置いたブロックの並び。
let private everywhere: Block list =
    [ Heading(2, reference "見出し")
      paragraph "段落"
      Caption(reference "小見出し")
      BulletList [ [ paragraph "箇条書き" ] ]
      OrderedList [ [ paragraph "番号付きの箇条書き" ] ]
      Quote [ paragraph "引用" ]
      Tabs [ reference "タブのラベル", [ paragraph "タブの中身" ] ]
      Table
          { Rows =
              [ [ { IsHeader = false
                    RowSpan = 1
                    ColumnSpan = 1
                    Content = [ paragraph "表のセル" ] } ] ] }
      Items
          [ { Title = None
              Items =
                [ [ Key
                        { Inlines = reference "項目のキー"
                          Blocks = [ paragraph "項目のキーの入れ子" ] }
                    Value(
                        "列名",
                        { Inlines = reference "項目の値"
                          Blocks = [ paragraph "項目の値の入れ子" ] }
                    ) ] ] } ]
      Paragraph
          [ Strong(reference "太字の内側")
            Emphasis(reference "強調の内側")
            Strikethrough(reference "取り消し線の内側")
            Link(Uri "https://example.com/", reference "リンクの内側") ] ]

[<Fact>]
let ``脚注の参照はどの位置に置かれていても拾われる`` () =
    // 辿り忘れた位置があると、そこからしか参照されない脚注の定義が、
    // 参照されていないものとして黙って落ちる。
    Assert.Equal<Set<string>>(
        Set.ofList
            [ "見出し"
              "段落"
              "小見出し"
              "箇条書き"
              "番号付きの箇条書き"
              "引用"
              "タブのラベル"
              "タブの中身"
              "表のセル"
              "項目のキー"
              "項目のキーの入れ子"
              "項目の値"
              "項目の値の入れ子"
              "太字の内側"
              "強調の内側"
              "取り消し線の内側"
              "リンクの内側" ],
        footnoteLabels everywhere
    )
