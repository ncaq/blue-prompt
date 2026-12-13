module BluePrompt.Test.SchoolSpec

open System
open Falco.Markup
open Xunit
open BluePrompt.School
open BluePrompt.Test
open BluePrompt.Test.HtmlFixture

/// 取得した時と同じ前処理を掛けて、HTML文字列をparseへ渡す。
let private parseHtml = parseWikiru parse

/// 生徒1人分のカードの外枠を、ページと同じ1行1列のテーブルとして組み立てる。
let private cardFrame (content: XmlNode list) : XmlNode =
    Elem.div
        [ Attr.class' "ie5" ]
        [ Elem.table
              [ Attr.class' "style_table" ]
              [ Elem.tbody [] [ Elem.tr [] [ Elem.td [ Attr.class' "style_td" ] content ] ] ] ]

/// 生徒1人分のカードを組み立てる。
/// レアリティ・アイコン画像・名前をbrで縦へ並べ、
/// アイコンと名前の双方が同じリンク先を指している。
/// アイコンの代替文字は実物と同じく名前とは別の文字列で、名前として読まれてはいけない。
let private cardTo (href: string) (rarity: string) (name: string) : XmlNode =
    cardFrame
        [ Text.raw rarity
          spacerBreak
          Elem.a
              [ Attr.href href ]
              [ Elem.img [ Attr.src "icon.png"; Attr.alt $"%s{name}_icon.png" ] ]
          spacerBreak
          Elem.a
              [ Attr.href href ]
              [ Elem.span [] [ Text.raw name; spacerBreak; Text.raw "&nbsp;" ] ] ]

/// wikiruのページへの相対リンク。
let private pageLink (page: string) : string = $"./?%s{Uri.EscapeDataString page}"

/// 生徒1人分のカードを、個別ページへのリンク付きで組み立てる。
let private card (rarity: string) (page: string) (name: string) : XmlNode =
    cardTo (pageLink page) rarity name

/// 本文の中身を#bodyで包んで読む。
let private entriesOf (content: XmlNode list) : Entry list =
    parseHtml (renderNode (Elem.div [ Attr.id "body" ] content))

/// テストが確かめる欄だけを上書きして使う、所属のレコードの土台。
let private entry: Entry =
    { School = "学校"
      Club = None
      Rarity = "★3"
      Name = "ホシノ"
      Page = None }

[<Fact>]
let ``見出しの階層が学校と部活へ対応付く`` () =
    let content =
        [ Elem.h2
              []
              [ Text.raw "アビドス高等学校 "
                Elem.a [ Attr.class' "anchor_super"; Attr.href "#a" ] [ Text.raw "†" ] ]
          Text.h3 "対策委員会"
          card "★3" "ホシノ" "ホシノ"
          // 連邦生徒会はh2直下にカードが並び、前の学校の部活を持ち越さない。
          Text.h2 "連邦生徒会"
          card "NPC" "リン" "リン" ]

    Assert.Equal<Entry list>(
        [ { entry with
              School = "アビドス高等学校"
              Club = Some "対策委員会" }
          { entry with
              School = "連邦生徒会"
              Rarity = "NPC"
              Name = "リン" } ],
        entriesOf content
    )

/// カードのリンク先と、そこから読むページ名。名前は全て「ホシノ」のカードで確かめる。
let private linkedPages: (string * string option) list =
    [ // 名前と食い違うページ名は、個別ページを引く手掛かりとして残す。
      pageLink "カイテンジャー", Some "カイテンジャー"
      // カイテンジャーの5人は同じページの別の節を指す。節のidは落としてページ名だけを残す。
      pageLink "カイテンジャー" + "#red", Some "カイテンジャー"
      // 節へのリンクの`#`とページ名の中の`%23`は、デコードより前でなければ見分けられない。
      pageLink "A#B", Some "A#B"
      // 名前と同じページ名は繰り返さない。
      pageLink "ホシノ", None
      // 「名前(ページ名: )」という壊れた表記を出さない。
      "./?", None
      // 絶対URLやInterWikiの記法ではページ名を復元できない。
      "https://bluearchive.wikiru.jp/?" + Uri.EscapeDataString "カイテンジャー", None ]

[<Fact>]
let ``リンク先のページ名は名前と食い違う時だけPageに入る`` () =
    let read (href: string) : string * string option =
        let entry = List.exactlyOne (entriesOf [ Text.h2 "学校"; cardTo href "★3" "ホシノ" ])
        entry.Name, entry.Page

    // どのリンク先でも、名前はアイコンの代替文字ではなくカードの表示名から読む。
    Assert.Equal<(string * (string * string option)) list>(
        linkedPages |> List.map (fun (href, page) -> href, ("ホシノ", page)),
        linkedPages |> List.map (fun (href, _) -> href, read href)
    )

[<Fact>]
let ``名前が編集リンクになっている未作成ページの生徒は名前だけを持つ`` () =
    // wikiruは、個別ページがまだ無い生徒の名前そのものを編集フォームへのリンクにする。
    // リンクごと読み飛ばすと名前が空になって、カードとして読めずに止まる。
    // wikiruのhrefは`&`を実体参照で書くため、入力も実物どおりにする。
    let page = Uri.EscapeDataString "キョウコ"
    let refer = Uri.EscapeDataString "学校別"
    let editHref = $"./?cmd=edit&amp;page=%s{page}&amp;refer=%s{refer}"

    let name =
        Elem.span [ Attr.class' "noexists" ] [ Elem.a [ Attr.href editHref ] [ Text.raw "キョウコ" ] ]

    // 編集フォームはページではないので、ページ名としては読まない。
    Assert.Equal<Entry list>(
        [ { entry with
              Rarity = "NPC"
              Name = "キョウコ" } ],
        entriesOf [ Text.h2 "学校"; cardFrame [ Text.raw "NPC"; Elem.br []; name ] ]
    )

[<Fact>]
let ``名前へネタバレ隠しで添えた改行と字下げは1つの空白へ潰れる`` () =
    // アキラのカードは表示名のミリアの後ろへ、ネタバレ隠しのプラグインで本名を添えている。
    // プラグインのマークアップは改行と字下げをテキストノードに持つ。
    let spoiler =
        Elem.span
            [ Attr.class' "plugin-spoiler" ]
            [ Text.raw "\n    "
              Elem.input [ Attr.class' "spoiler-check"; Attr.type' "checkbox" ]
              Text.raw "\n"
              Elem.label [ Attr.class' "spoiler-overlay" ] []
              Text.raw "\n    (アキラ)\n" ]

    let card =
        cardFrame
            [ Text.raw "NPC"
              spacerBreak
              Elem.a
                  [ Attr.href (pageLink "アキラ") ]
                  [ Elem.span [] [ Text.raw "ミリア"; spoiler; spacerBreak; Text.raw "&nbsp;" ] ] ]

    Assert.Equal<Entry list>(
        [ { entry with
              Rarity = "NPC"
              Name = "ミリア (アキラ)"
              Page = Some "アキラ" } ],
        entriesOf [ Text.h2 "学校"; card ]
    )

[<Fact>]
let ``学校の見出しより前のセルは読み飛ばされる`` () =
    // ページ上部には他の一覧ページへのナビゲーションが置かれている。
    let content =
        [ Elem.table [] [ Elem.tr [] [ Elem.td [] [ Text.raw "攻撃属性別" ] ] ]
          Text.h2 "学校"
          card "★3" "ホシノ" "ホシノ" ]

    Assert.Equal<Entry list>([ entry ], entriesOf content)

[<Fact>]
let ``カードを並べる外枠のセルは読まれない`` () =
    // カードがレイアウト用のテーブルへ入ると、外枠のtdも同じ走査に掛かる。
    let content =
        [ Text.h2 "学校"
          Elem.table
              []
              [ Elem.tr
                    []
                    [ Elem.td
                          [ Attr.class' "style_td" ]
                          [ card "★3" "ホシノ" "ホシノ"; card "★3" "シロコ" "シロコ" ] ] ] ]

    Assert.Equal<Entry list>([ entry; { entry with Name = "シロコ" } ], entriesOf content)

/// カードではないセルを1つだけ持つテーブル。
let private plainTable (text: string) : XmlNode =
    Elem.table [] [ Elem.tr [] [ Elem.td [ Attr.class' "style_td" ] [ Text.raw text ] ] ]

[<Fact>]
let ``学校の見出しより後ろのカード以外のテーブルはCellShapeErrorになる`` () =
    // 欠けた一覧で生成物を上書きしないため、読めないセルは黙って飛ばさず止まる。
    Expect.raises (CellShapeError "注意書き") (fun () ->
        entriesOf [ Text.h2 "学校"; card "★3" "ホシノ" "ホシノ"; plainTable "注意書き" ])

[<Fact>]
let ``名前を読めないセルはCellShapeErrorになる`` () =
    // レアリティだけでbrも名前も無いセルは、カードとして読めていない。
    Expect.raises (CellShapeError "★3") (fun () -> entriesOf [ Text.h2 "学校"; plainTable "★3" ])

[<Fact>]
let ``生徒を1件も得られない場合はEntryNotFoundになる`` () =
    Expect.raises EntryNotFound (fun () -> entriesOf [ Text.h2 "学校" ])

[<Fact>]
let ``toReferenceMarkdownは学校ごとの1つのテーブルへまとめる`` () =
    let entries =
        [ { entry with
              School = "アビドス高等学校"
              Club = Some "対策委員会" }
          { entry with
              School = "アビドス高等学校"
              Club = Some "生徒会|執行部"
              Rarity = "NPC"
              Name = "ユメ" }
          { entry with
              School = "連邦生徒会"
              Rarity = "NPC"
              Name = "連邦生徒会長"
              Page = Some "スモモ" } ]

    Assert.Equal(
        "## アビドス高等学校\n"
        + "\n"
        + "| 部活・組織 | レアリティ | 生徒 |\n"
        + "| --- | --- | --- |\n"
        + "| 対策委員会 | ★3 | ホシノ |\n"
        // セルの中の縦棒は、列の区切りとして読まれないようにエスケープする。
        + "| 生徒会\\|執行部 | NPC | ユメ |\n"
        + "\n"
        + "## 連邦生徒会\n"
        + "\n"
        + "| 部活・組織 | レアリティ | 生徒 |\n"
        + "| --- | --- | --- |\n"
        // 部活の無い所属では部活のセルが空になり、
        // 名前と食い違うページ名は名前の後ろへ添える。
        + "|  | NPC | 連邦生徒会長(ページ名: スモモ) |\n",
        toReferenceMarkdown entries
    )
