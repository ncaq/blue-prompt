module BluePrompt.Test.AppellationSpec

open Falco.Markup
open Xunit
open BluePrompt
open BluePrompt.Appellation
open BluePrompt.Test
open BluePrompt.Test.HtmlFixture

/// 取得した時と同じ前処理を掛けて、HTML文字列をparseへ渡す。
let private parseHtml = parseWikiru parse

/// 呼称表のテーブルを見出し行付きで組み立てる。
let private appellationTable (rows: XmlNode list) : XmlNode =
    Elem.table
        []
        [ Elem.thead
              []
              [ Elem.tr
                    []
                    [ Elem.th [] [ Text.raw "キャラクター" ]
                      Elem.th [] [ Text.raw "相手" ]
                      Elem.th [] [ Text.raw "呼称" ] ] ]
          Elem.tbody [] rows ]

/// 呼称表の1行。キャラクターと相手と呼称の3つのセルが並ぶ。
/// キャラクターのセルが結合されている行など、
/// セルの並びそのものが主題の行は展開したまま書く。
let private appellationRow (caller: string) (callee: XmlNode list) (name: XmlNode list) : XmlNode =
    Elem.tr [] [ Elem.td [] [ Text.raw caller ]; Elem.td [] callee; Elem.td [] name ]

/// 相手も呼称も文字だけの1行。
let private textRow (caller: string) (callee: string) (name: string) : XmlNode =
    appellationRow caller [ Text.raw callee ] [ Text.raw name ]

/// 本文を包む#body。
let private bodyDiv (content: XmlNode list) : XmlNode = Elem.div [ Attr.id "body" ] content

/// 脚注の定義が並ぶ#body外の#note。
let private noteDiv (content: XmlNode list) : XmlNode = Elem.div [ Attr.id "note" ] content

/// キャラクター1人分の呼称表を、見出しの階層を添えて#bodyへ収める。
/// 学校と部活の名前は呼称の読み取りに関わらないため固定する。
let private characterBody (character: string) (rows: XmlNode list) : XmlNode =
    bodyDiv [ Text.h2 "学校"; Text.h3 "部活"; Text.h4 character; appellationTable rows ]

/// キャラクター1人分の呼称表だけからなるページを読む。
let private parseRows (character: string) (rows: XmlNode list) : Entry list =
    parseHtml (renderNode (characterBody character rows))

/// 本文中の脚注の参照。titleは定義を辿れない時の代替になる。
let private noteReference (index: int) (title: string option) : XmlNode =
    Elem.a
        ([ Attr.href $"#notefoot_%d{index}"; Attr.class' "note_super" ]
         @ Option.toList (Option.map Attr.title title))
        [ Text.raw $"*%d{index}" ]

/// #noteに並ぶ脚注の定義。アンカーの後ろへ本文のspanが続く。
let private noteDefinition (index: int) (text: string) : XmlNode list =
    [ Elem.a
          [ Attr.id $"notefoot_%d{index}"
            Attr.href $"#notetext_%d{index}"
            Attr.class' "note_super" ]
          [ Text.raw $"*%d{index}" ]
      Elem.span [ Attr.class' "small" ] [ Text.raw text ] ]

/// characterBodyの見出しとtextRowの既定の中身に合わせた、呼称のレコードの土台。
/// テストが確かめる欄だけを上書きして使う。
let private entry: Entry =
    { School = "学校"
      Club = Some "部活"
      Caller = "ホシノ"
      Callee = "自分"
      CalleeNote = None
      Name = "私"
      Note = None }

[<Fact>]
let ``見出しの階層が学校と部活とキャラクターへ対応付く`` () =
    let html =
        renderNode (
            bodyDiv
                [ Elem.h2
                      []
                      [ Text.raw "アビドス高等学校 "
                        Elem.a [ Attr.class' "anchor_super"; Attr.href "#a" ] [ Text.raw "†" ] ]
                  Text.h3 "対策委員会"
                  Text.h4 "ホシノ"
                  appellationTable [ textRow "ホシノ" "自分" "私" ]
                  // 連邦生徒会はh2直下にキャラクターのh4が並び、前の学校の部活を持ち越さない。
                  Text.h2 "連邦生徒会"
                  Text.h4 "リン"
                  appellationTable [ textRow "リン" "自分" "私" ] ]
        )

    Assert.Equal<Entry list>(
        [ { entry with
              School = "アビドス高等学校"
              Club = Some "対策委員会" }
          { entry with
              School = "連邦生徒会"
              Club = None
              Caller = "リン" } ],
        parseHtml html
    )

[<Fact>]
let ``呼称は読点とbr要素のどちらでも区切られる`` () =
    let rows =
        [ appellationRow "ホシノ" [ Text.raw "自分" ] [ Text.raw "私、おじさん"; spacerBreak; Text.raw "わし" ] ]

    Assert.Equal<string list>([ "私"; "おじさん"; "わし" ], parseRows "ホシノ" rows |> List.map _.Name)

[<Fact>]
let ``脚注は#noteの定義から呼称の注釈として解決される`` () =
    let html =
        renderSiblings
            [ characterBody
                  "ホシノ"
                  [ appellationRow
                        "ホシノ"
                        [ Elem.a [ Attr.href "#Nonomi" ] [ Text.raw "ノノミ" ] ]
                        [ Text.raw "ノノミちゃん"
                          spacerBreak
                          Text.raw "十六夜ノノミさん"
                          noteReference 1 (Some "初対面時") ] ]
              noteDiv (noteDefinition 1 "初対面のとき" @ [ Elem.br [] ]) ]

    // 本文へ*1の文字が混入せず、注釈はtitle属性ではなく#noteの定義を正とする。
    Assert.Equal<Entry list>(
        [ { entry with
              Callee = "ノノミ"
              Name = "ノノミちゃん" }
          { entry with
              Callee = "ノノミ"
              Name = "十六夜ノノミさん"
              Note = Some "初対面のとき" } ],
        parseHtml html
    )

[<Fact>]
let ``脚注の定義を辿れない場合はtitle属性で代替する`` () =
    let rows =
        [ appellationRow
              "ホシノ"
              [ Text.raw "ヒフミ" ]
              [ Text.raw "ファウストさん"; noteReference 9 (Some "覆面時") ] ]

    Assert.Equal<Entry list>(
        [ { entry with
              Callee = "ヒフミ"
              Name = "ファウストさん"
              Note = Some "覆面時" } ],
        parseRows "ホシノ" rows
    )

[<Fact>]
let ``脚注定義の本文は次の脚注アンカーを巻き込まない`` () =
    // 脚注定義の区切りのbrが欠けたマークアップでも、
    // 次の脚注の定義が前の脚注の本文へ混入してはいけない。
    let html =
        renderSiblings
            [ characterBody
                  "ホシノ"
                  [ appellationRow
                        "ホシノ"
                        [ Text.raw "ノノミ" ]
                        [ Text.raw "十六夜ノノミさん"; noteReference 1 None ] ]
              noteDiv (noteDefinition 1 "初対面のとき" @ noteDefinition 2 "変装中" @ [ Elem.br [] ]) ]

    Assert.Equal<string option list>([ Some "初対面のとき" ], parseHtml html |> List.map _.Note)

[<Fact>]
let ``相手の名前に付いた脚注はCalleeNoteとして解決される`` () =
    let rows =
        [ appellationRow
              "ノノミ"
              [ Text.raw "Mr.ニコライ"; noteReference 10 (Some "モモフレンズ") ]
              [ Text.raw "ミスター・ニコライ" ] ]

    Assert.Equal<Entry list>(
        [ { entry with
              Caller = "ノノミ"
              Callee = "Mr.ニコライ"
              CalleeNote = Some "モモフレンズ"
              Name = "ミスター・ニコライ" } ],
        parseRows "ノノミ" rows
    )

[<Fact>]
let ``キャラクターの見出しより前にあるテーブルは読み飛ばされる`` () =
    // ページ冒頭の目次テーブルはどのキャラクターにも属さない。
    let html =
        renderNode (
            bodyDiv
                [ Elem.table [] [ Elem.tr [] [ Elem.td [] [ Text.raw "Table of Contents" ] ] ]
                  Text.h2 "学校"
                  Text.h3 "部活"
                  Text.h4 "ホシノ"
                  appellationTable [ textRow "ホシノ" "自分" "私" ] ]
        )

    Assert.Equal<Entry list>([ entry ], parseHtml html)

[<Fact>]
let ``rowspanで結合されたキャラクター列の継続行も相手と呼称として読める`` () =
    // キャラクター列は先頭行だけに置かれ、2行目以降は相手と呼称の2セルになる。
    let rows =
        [ Elem.tr
              []
              [ Elem.td [ Attr.rowspan "2" ] [ Text.raw "ホシノ" ]
                Elem.td [] [ Text.raw "自分" ]
                Elem.td [] [ Text.raw "私" ] ]
          Elem.tr [] [ Elem.td [] [ Text.raw "シロコ" ]; Elem.td [] [ Text.raw "シロコちゃん" ] ] ]

    Assert.Equal<Entry list>(
        [ entry
          { entry with
              Callee = "シロコ"
              Name = "シロコちゃん" } ],
        parseRows "ホシノ" rows
    )

[<Fact>]
let ``見出し行が無いテーブルも呼称表として読める`` () =
    // 一部のキャラクターのテーブルは見出し行を持たない。
    let html =
        renderNode (
            bodyDiv
                [ Text.h2 "学校"
                  Text.h3 "部活"
                  Text.h4 "カナエ"
                  Elem.table [] [ textRow "カナエ" "自分" "私" ] ]
        )

    Assert.Equal<Entry list>([ { entry with Caller = "カナエ" } ], parseHtml html)

[<Fact>]
let ``Callerはセルではなくキャラクターのh4見出しから取る`` () =
    // キャラクター列のセルはアイコン画像や略称が入って揺れる。
    let rows =
        [ Elem.tr
              []
              [ Elem.td [] [ Elem.img [ Attr.alt "女将_icon.png" ]; spacerBreak; Text.raw "女将" ]
                Elem.td [] [ Text.raw "柴大将" ]
                Elem.td [] [ Text.raw "大将" ] ] ]

    Assert.Equal<string list>([ "スズメ亭の女将" ], parseRows "スズメ亭の女将" rows |> List.map _.Caller)

[<Fact>]
let ``呼称が空の行は落ちる`` () =
    // 呼称のセルが空の行は記録が無いだけなのでレコードにしない。
    let rows = [ appellationRow "ミスズ" [ Text.raw "自分" ] []; textRow "ミスズ" "カンナ" "公安局長" ]

    Assert.Equal<string list>([ "カンナ" ], parseRows "ミスズ" rows |> List.map _.Callee)

[<Fact>]
let ``セル内に入れ子のテーブルがあっても外側の行だけが読まれる`` () =
    // trの走査が子孫全体に及ぶと、内側のテーブルの行が外側の行としても読まれ、
    // セル数の食い違いでRowShapeErrorになるか同じ行が二重にレコード化される。
    // さらに#body tableのセレクタは入れ子のテーブル自体にも一致するため、
    // 独立したテーブルとして重ねて読まれる経路もある。
    let nestedTable = Elem.table [] [ Elem.tr [] [ Elem.td [] [] ] ]

    let rows =
        [ appellationRow "ホシノ" [ Text.raw "シロコ" ] [ Text.raw "シロコちゃん"; nestedTable ] ]

    Assert.Equal<Entry list>(
        [ { entry with
              Callee = "シロコ"
              Name = "シロコちゃん" } ],
        parseRows "ホシノ" rows
    )

[<Fact>]
let ``本文がレイアウトのテーブルのセルの中にあっても呼称表は読まれる`` () =
    // wikiruは#bodyごと、ページ全体を組むレイアウトのテーブルのセルへ入れている。
    // 入れ子のテーブルの判定が#bodyの外の祖先まで見ると、全ての呼称表を内側と判定して読み飛ばす。
    let body = characterBody "ホシノ" [ textRow "ホシノ" "自分" "私" ]

    let html =
        renderNode (
            Elem.table [] [ Elem.tr [] [ Elem.td [] [ Text.raw "サイドバー" ]; Elem.td [] [ body ] ] ]
        )

    Assert.Equal<Entry list>([ entry ], parseHtml html)

[<Fact>]
let ``名前が編集リンクになっている未作成ページの相手は名前が残る`` () =
    // wikiruは、個別ページがまだ無い相手の名前そのものを編集フォームへのリンクにする。
    // リンクごと読み飛ばすと、相手の名前が空のレコードになる。
    let name =
        Elem.span
            [ Attr.class' "noexists" ]
            [ Elem.a [ Attr.href "./?cmd=edit&amp;page=X&amp;refer=Y" ] [ Text.raw "キョウコ" ] ]

    let rows = [ appellationRow "コノカ" [ name ] [ Text.raw "キョウコちゃん" ] ]

    Assert.Equal<string list>([ "キョウコ" ], parseRows "コノカ" rows |> List.map _.Callee)

[<Fact>]
let ``同じ呼称が複数行に現れても1件にまとまり差分のある呼称は残る`` () =
    // wiki側の編集ミスで同じ行が2度書かれることがあり、
    // そのまま残すとJSONにもMarkdownにも同じ呼称が重複して出る。
    let rows = [ textRow "チナツ" "セナ" "セナ部長、部長"; textRow "チナツ" "セナ" "セナ部長、部長、先輩" ]

    Assert.Equal<string list>([ "セナ部長"; "部長"; "先輩" ], parseRows "チナツ" rows |> List.map _.Name)

[<Fact>]
let ``注釈だけが異なる呼称は別レコードとして残る`` () =
    // 重複除去はレコードの完全一致だけを潰す。
    // 注釈が違えば別の事実なので、まとめずに両方残す。
    let html =
        renderSiblings
            [ characterBody
                  "チナツ"
                  [ appellationRow "チナツ" [ Text.raw "セナ" ] [ Text.raw "部長"; noteReference 1 None ]
                    textRow "チナツ" "セナ" "部長" ]
              noteDiv (noteDefinition 1 "正式な役職" @ [ Elem.br [] ]) ]

    Assert.Equal<(string * string option) list>(
        [ "部長", Some "正式な役職"; "部長", None ],
        parseHtml html |> List.map (fun entry -> entry.Name, entry.Note)
    )

[<Fact>]
let ``セル数が想定外の行はRowShapeErrorになる`` () =
    Expect.raises (RowShapeError("ホシノ", 1)) (fun () ->
        parseRows "ホシノ" [ Elem.tr [] [ Elem.td [] [ Text.raw "自分" ] ] ])

[<Fact>]
let ``呼称を1件も得られない場合はEntryNotFoundになる`` () =
    Expect.raises EntryNotFound (fun () -> parseHtml (renderNode (bodyDiv [ Text.h2 "学校" ])))

/// ホシノがノノミを呼ぶ2つの呼称。片方は使う条件の注釈を持つ。
let private nonomiEntries: Entry list =
    [ { entry with
          Callee = "ノノミ"
          Name = "ノノミちゃん" }
      { entry with
          Callee = "ノノミ"
          Name = "十六夜ノノミさん"
          Note = Some "初対面時" } ]

[<Fact>]
let ``toReferenceMarkdownは階層見出しと括弧書きの注釈で組み立てる`` () =
    // 部活の無い学校ではh3を挟まずキャラクターの見出しが続く。
    let entries =
        nonomiEntries
        @ [ { entry with
                School = "連邦生徒会"
                Club = None
                Caller = "リン" } ]

    Assert.Equal(
        "## 学校\n\n"
        + "### 部活\n\n"
        + "#### ホシノ\n\n"
        + "| キャラクター | 相手 | 呼称 |\n"
        + "| --- | --- | --- |\n"
        + "| ホシノ | ノノミ | ノノミちゃん、十六夜ノノミさん(初対面時) |\n\n"
        + "## 連邦生徒会\n\n"
        + "#### リン\n\n"
        + "| キャラクター | 相手 | 呼称 |\n"
        + "| --- | --- | --- |\n"
        + "| リン | 自分 | 私 |\n",
        toReferenceMarkdown entries
    )

[<Fact>]
let ``toCallerMarkdownは指定キャラクターだけを相手と呼称の2列で組み立てる`` () =
    // 他のキャラクターのレコードは出力に含まれない。
    let entries =
        nonomiEntries
        @ [ { entry with
                Caller = "シロコ"
                Callee = "ホシノ"
                Name = "ホシノ" } ]

    Assert.Equal(
        Some("| 相手 | 呼称 |\n" + "| --- | --- |\n" + "| ノノミ | ノノミちゃん、十六夜ノノミさん(初対面時) |\n"),
        toCallerMarkdown "ホシノ" entries
    )

[<Fact>]
let ``JSONはcamelCaseのキーとnullのoptionで書かれて読み戻せる`` () =
    // キーの名前はスキルの本文が読み手へ説明しているので、書式ごと固定する。
    let document =
        { Source = "https://bluearchive.wikiru.jp/?example"
          Entries =
            [ { entry with
                  Club = None
                  CalleeNote = Some "補足" } ] }

    let json = JsonCodec.serialize document

    Assert.Equal(
        """{
  "source": "https://bluearchive.wikiru.jp/?example",
  "entries": [
    {
      "school": "学校",
      "club": null,
      "caller": "ホシノ",
      "callee": "自分",
      "calleeNote": "補足",
      "name": "私",
      "note": null
    }
  ]
}
""",
        json
    )

    Assert.Equal(document, JsonCodec.deserialize<Document> json)
