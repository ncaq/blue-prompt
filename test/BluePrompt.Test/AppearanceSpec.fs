module BluePrompt.Test.AppearanceSpec

open Xunit
open BluePrompt.Appearance
open BluePrompt.Vocabulary
open BluePrompt.Test

/// 表記が重なる語彙を作るための型。
/// 語彙はケースの一覧をリフレクションで取るので、privateにはできない。
[<Struct>]
type Clash =
    | First
    | Second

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
let ``色を持てるものは種類だけでも色付きでも読める`` () =
    Assert.Equal(Some { Kind = Halo; Color = None }, halo.TryParse "halo")
    Assert.Equal(Some { Kind = Halo; Color = Some Blue }, halo.TryParse "blue_halo")
    Assert.Equal("blue_halo", halo.Render { Kind = Halo; Color = Some Blue })

[<Fact>]
let ``枠の中でだけ通じる語も色付きで読んで正規の表記にする`` () =
    // danbooruは髪飾りの花の色をwhite_flowerと書く。
    let flower = hairOrnament.TryParse "white_flower"

    Assert.Equal(
        Some
            { Kind = HairFlower
              Color = Some White },
        flower
    )

    Assert.Equal(Some "white_hair_flower", flower |> Option.map hairOrnament.Render)

    // 眼鏡の縁の色は色の後ろがハイフンで繋がる。
    Assert.Equal(
        Some { Kind = Glasses; Color = Some Black },
        faceWear.TryParse "black-framed_eyewear"
    )

[<Fact>]
let ``種類だけの値と色付きの値は1つに畳まれる`` () =
    let values =
        [ "necktie"; "blue_necktie"; "black_choker" ] |> List.choose neckwear.TryParse

    Assert.Equal<Colored<NeckwearKind> list>(
        [ { Kind = Necktie; Color = Some Blue }; { Kind = Choker; Color = Some Black } ],
        mergeColored values
    )

[<Fact>]
let ``衣服は色と細部を付いているだけ読む`` () =
    Assert.Equal(
        Some
            { Kind = Bikini
              Color = Some Black
              Details = [ SideTie; Frilled ] },
        top.TryParse "black_side-tie_frilled_bikini"
    )

    // 種類の名前が複数の語からなっていても、前の語を細部として剥がさない。
    Assert.Equal(
        Some
            { Kind = OnePieceSwimsuit
              Color = Some White
              Details = [] },
        top.TryParse "white_one-piece_swimsuit"
    )

    // 色を2つ重ねた表記は読まない。
    Assert.Equal(None, top.TryParse "white_black_shirt")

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

[<Fact>]
let ``全ての語彙が表記の重なり無く作れる`` () =
    // 語彙はモジュールの初期化で作られるので、どれか1つでも表記が重なっていれば、
    // このモジュールの値に触った時点で初期化が失敗する。
    Assert.Equal("shoes", shoes.Render { Kind = Shoes; Color = None })
