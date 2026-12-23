module BluePrompt.Test.AppearanceSpec

open Microsoft.FSharp.Reflection
open Xunit
open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Vocabulary
open BluePrompt.Test

/// 表記が重なる語彙を作るための型。
/// 語彙はケースの一覧をリフレクションで取るので、privateにはできない。
[<Struct>]
type Clash =
    | First
    | Second

/// 色を持てるものを作る。
/// ColoredとGarmentはフィールドの名前が重なるので、レコード式のままでは型が決まらない。
let private tinted (kind: 'T) (color: Color option) : Colored<'T> = { Kind = kind; Color = color }

/// 身に着けるものを作る。
let private worn
    (kind: 'T)
    (color: Color option)
    (details: Detail list)
    (wearing: Wearing list)
    : Garment<'T> =
    { Kind = kind
      Color = color
      Details = details
      Wearing = wearing }

[<Fact>]
let ``別の表記で読んだ値は正規の表記で書き出される`` () =
    Assert.Equal(Some Grey, hairColor.TryParse "gray_hair")
    Assert.Equal("grey_hair", hairColor.Render Grey)
    // 黄色の髪だけは正規の表記が色の名前と違う。
    Assert.Equal(Some Yellow, hairColor.TryParse "yellow_hair")
    Assert.Equal("blonde_hair", hairColor.Render Yellow)

[<Fact>]
let ``語の区切りと大文字小文字の揺れは同じ表記として読む`` () =
    Assert.Equal(Some TwoToneHair, hairColoring.TryParse "Two Tone Hair")
    Assert.Equal("two-tone_hair", hairColoring.Render TwoToneHair)

[<Fact>]
let ``知らない表記は読めない`` () =
    Assert.Equal(None, hairLength.TryParse "tall_hair")

[<Fact>]
let ``2つのケースが同じ表記を持つ語彙は作れない`` () =
    Expect.raises (VocabularyError "Clashの表記が重なっています: same") (fun () ->
        ofUnion (fun clash ->
            match clash with
            | First -> names "same" []
            | Second -> names "other" [ "same" ]))

[<Fact>]
let ``上位グラフは辺を辿った先の値まで上位の値として返す`` () =
    let graph =
        hypernymGraph [ LongHair, [ VeryLongHair ]; VeryLongHair, [ AbsurdlyLongHair ] ]

    Assert.Equal<Set<HairLength>>(Set [ LongHair; VeryLongHair ], uppers graph AbsurdlyLongHair)
    // 値そのものと、辺で繋がっていない値は、上位の値に入らない。
    Assert.Equal<Set<HairLength>>(Set.empty, uppers graph LongHair)
    Assert.Equal<Set<HairLength>>(Set.empty, uppers graph ShortHair)

[<Fact>]
let ``循環する上位グラフは作れない`` () =
    Expect.raises (VocabularyError "Clashの上位グラフが循環しています: First, Second") (fun () ->
        hypernymGraph [ First, [ Second ]; Second, [ First ] ])

[<Fact>]
let ``同じ辺を2つのグラフへ書いた上位グラフの組は作れない`` () =
    Expect.raises (VocabularyError "Clashの上位グラフの辺が重なっています: SecondからFirst") (fun () ->
        hypernymy
            { Danbooru = hypernymGraph [ First, [ Second ] ]
              General = hypernymGraph [ First, [ Second ] ]
              Ambiguous = unrelated })

[<Fact>]
let ``合わせると循環する上位グラフの組は作れない`` () =
    Expect.raises (VocabularyError "Clashの上位グラフが循環しています: First, Second") (fun () ->
        hypernymy
            { Danbooru = hypernymGraph [ First, [ Second ] ]
              General = hypernymGraph [ Second, [ First ] ]
              Ambiguous = unrelated })

[<Fact>]
let ``合わせた上位グラフは由来の違う辺を跨いで辿る`` () =
    // `under-rim_eyewear`から`semi-rimless_eyewear`はdanbooru由来で、そこから`glasses`は一般グラフ。
    Assert.Equal<Set<FaceWearKind>>(
        Set [ SemiRimlessGlasses ],
        uppers faceWearHypernymy.Danbooru UnderRimEyewear
    )

    Assert.Equal<Set<FaceWearKind>>(
        Set [ SemiRimlessGlasses; Glasses ],
        uppers (combined faceWearHypernymy) UnderRimEyewear
    )

[<Fact>]
let ``色を持てるものは種類だけでも色付きでも読める`` () =
    Assert.Equal(Some(tinted Halo None), halo.TryParse "halo")
    Assert.Equal(Some(tinted Halo (Some Blue)), halo.TryParse "blue_halo")
    Assert.Equal("blue_halo", halo.Render(tinted Halo (Some Blue)))

[<Fact>]
let ``種類だけの値と色付きの値は1つに畳まれる`` () =
    let values = [ "halo"; "green_halo"; "winged_halo" ] |> List.choose halo.TryParse

    Assert.Equal<Colored<HaloKind> list>(
        [ tinted Halo (Some Green); tinted WingedHalo None ],
        mergeColored values
    )

[<Fact>]
let ``枠の中でだけ通じる語も色付きで読んで正規の表記にする`` () =
    // danbooruは髪飾りの花の色をwhite_flowerと書く。
    let flower = hairOrnament.TryParse "white_flower"
    Assert.Equal(Some(worn HairFlower (Some White) [] []), flower)
    Assert.Equal(Some "white_hair_flower", flower |> Option.map hairOrnament.Render)

    // 眼鏡の縁の色は色の後ろがハイフンで繋がる。
    Assert.Equal(Some(worn Glasses (Some Black) [] []), faceWear.TryParse "black-framed_eyewear")

    // 口紅の色は唇の色として書かれる。
    Assert.Equal(Some(tinted Lipstick (Some Red)), makeup.TryParse "red_lips")

[<Fact>]
let ``身に着けるものは色と細部と着方を付いているだけ読む`` () =
    Assert.Equal(
        Some(worn Bikini (Some Black) [ SideTie; Frilled ] []),
        top.TryParse "black_side-tie_frilled_bikini"
    )

    // 細部の並びは書いた順が値になり、並びの違う表記は別の値として読んで、そのまま書き出す。
    let reversed = top.TryParse "black_frilled_side-tie_bikini"
    Assert.Equal(Some(worn Bikini (Some Black) [ Frilled; SideTie ] []), reversed)
    Assert.Equal(Some "black_frilled_side-tie_bikini", reversed |> Option.map top.Render)

    // 同じ細部が重なった表記は、1つとして読む。
    Assert.Equal(Some(worn Bikini None [ Frilled ] []), top.TryParse "frilled_frills_bikini")

    // 種類の名前が複数の語からなっていても、前の語を細部として剥がさない。
    Assert.Equal(
        Some(worn OnePieceSwimsuit (Some White) [] []),
        top.TryParse "white_one-piece_swimsuit"
    )

    // 色を2つ重ねた表記は読まない。
    Assert.Equal(None, top.TryParse "white_black_shirt")

    // 着方は種類の後ろに付く。
    Assert.Equal(Some(worn Coat None [] [ OnShoulders ]), top.TryParse "coat_on_shoulders")

    Assert.Equal(
        Some(worn Mask (Some Black) [] [ PulledDown ]),
        faceWear.TryParse "black_mask_pull"
    )

    Assert.Equal(
        "black_fur-trimmed_coat_on_shoulders",
        top.Render(worn Coat (Some Black) [ FurTrimmed ] [ OnShoulders ])
    )

    // 小物も衣服と同じく細部を持てる。
    Assert.Equal(Some(worn Hairband None [ Striped ] []), hairOrnament.TryParse "striped_hairband")

[<Fact>]
let ``頭に上げた眼鏡と背中に下げた帽子は種類を保ったまま着方で表す`` () =
    Assert.Equal(Some(worn SkiGoggles None [] [ OnHead ]), faceWear.TryParse "ski_goggles_on_head")

    // danbooruの種類を言わない表記も、同じ形の値として読む。
    Assert.Equal(Some(worn Glasses None [] [ OnHead ]), faceWear.TryParse "eyewear_on_head")

    Assert.Equal("straw_hat_on_back", headwear.Render(worn StrawHat None [] [ OnBack ]))

[<Fact>]
let ``持ち物は持ち方を落として何を持っているかだけにする`` () =
    Assert.Equal(Some(tinted Book None), belonging.TryParse "holding_book")
    Assert.Equal("book", belonging.Render(tinted Book None))
    // 持ち物も色を持てる。
    Assert.Equal(Some(tinted Bag (Some Red)), belonging.TryParse "red_bag")

[<Fact>]
let ``1つの衣服を複数のタグで書いた入力は1つの正規の表記になる`` () =
    let tops =
        [ "white_shirt"; "collared_shirt"; "white_jacket"; "open_jacket" ]
        |> List.choose top.TryParse
        |> mergeGarments

    Assert.Equal<string list>(
        [ "white_collared_shirt"; "white_open_jacket" ],
        tops |> List.map top.Render
    )

    // 正規の表記は読み直しても同じ値に戻る。
    Assert.Equal<Garment<TopKind> list>(
        tops,
        tops |> List.map top.Render |> List.choose top.TryParse
    )

/// 値を持たないケースだけの判別共用体の、全てのケース。
let private allCases<'T> () : 'T list =
    FSharpType.GetUnionCases typeof<'T>
    |> List.ofArray
    |> List.map (fun case -> unbox<'T> (FSharpValue.MakeUnion(case, [||])))

/// 身に着けるものの語彙で、書き出した表記を読み直すと別の値になる表記。
/// 全ての種類へ、色と細部と着方を1つずつ付けた値で確かめる。
/// 種類の表記が、別の種類へ色や細部や着方を付けた表記と同じ文字列になっていると、
/// 読み直した時に種類の表記が先に当たって、元の値へ戻らない。
let private unstable (vocabulary: Vocabulary<Garment<'T>>) : string list =
    let modifiers =
        (allCases<Color> () |> List.map (fun color -> Some color, [], []))
        @ (allCases<Detail> () |> List.map (fun detail -> None, [ detail ], []))
        @ (allCases<Wearing> () |> List.map (fun wearing -> None, [], [ wearing ]))

    List.allPairs (allCases<'T> ()) ((None, [], []) :: modifiers)
    |> List.choose (fun (kind, (color, details, wearing)) ->
        let value = worn kind color details wearing
        let text = vocabulary.Render value

        if vocabulary.TryParse text = Some value then
            None
        else
            Some text)

[<Fact>]
let ``獣耳の付いたヘッドホンはヘッドホンへ細部を付けた値として読む`` () =
    Assert.Equal(
        Some(worn Headphones None [ AnimalEar ] []),
        headGear.TryParse "animal_ear_headphones"
    )

    Assert.Equal("cat_ear_headphones", headGear.Render(worn Headphones None [ CatEar ] []))

[<Fact>]
let ``身に着けるものの表記は読み直すと元の値へ戻る`` () =
    Assert.Equal<string list>(
        [],
        List.concat
            [ unstable headwear
              unstable hatOrnament
              unstable hairOrnament
              unstable headGear
              unstable faceWear
              unstable earrings
              unstable collar
              unstable neckwear
              unstable shoulderAccessory
              unstable top
              unstable chestAccessory
              unstable backAccessory
              unstable sleeves
              unstable armAccessory
              unstable gloves
              unstable bottom
              unstable waistAccessory
              unstable legwear
              unstable legAccessory
              unstable shoes
              unstable pendingItem
              unstable outfitStyle ]
    )

[<Fact>]
let ``全ての語彙が表記の重なり無く作れる`` () =
    // 語彙はモジュールの初期化で作られるので、どれか1つでも表記が重なっていれば、
    // このモジュールの値に触った時点で初期化が失敗する。
    Assert.Equal("shoes", shoes.Render(worn Shoes None [] []))
