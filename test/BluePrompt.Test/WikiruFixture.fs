/// wikiruのページを模したテストの入力から、記事の木を読む足場。
/// 記事の木の読み方のテストと、スキルの組み立てのテストが、同じ読み方で入力を作る。
module BluePrompt.Test.WikiruFixture

open Falco.Markup
open BluePrompt
open BluePrompt.Article
open BluePrompt.Test.HtmlFixture

/// 本文の中身から、ノイズを除いて整えた記事を読む。
let articleOf (noise: string list) (content: XmlNode list) : Article =
    let document = parseBody content
    WikiruDom.removeNoise noise document
    document |> WikiruArticle.readArticle |> WikiruArticle.prepare

/// 見出しと段落の並びだけの記事。節の規則を確かめる足場。
let section (level: int) (title: string) (body: string list) : Block list =
    Heading(level, [ Text title ])
    :: List.map (fun text -> Paragraph [ Text text ]) body

/// 脚注を持たない記事。
let articleOfBlocks (blocks: Block list) : Article = { Blocks = blocks; Footnotes = [] }
