module BluePrompt.Test.AppearanceReaderSpec

open Xunit
open BluePrompt.Appearance
open BluePrompt.AppearanceReader

/// タグと頻度の組を観測にする。
let private observe (pairs: (string * float) list) : Observation list =
    pairs |> List.map (fun (tag, frequency) -> { Tag = tag; Frequency = frequency })

/// 読み取った見た目を書き出して、枠と値の並びとして見比べられるようにする。
let private rendered (threshold: float) (pairs: (string * float) list) : string =
    BluePrompt.AppearanceWriter.render (read threshold (observe pairs)).Appearance

[<Fact>]
let ``閾値以上のタグを枠へ入れ、同じ種類の値を畳む`` () =
    Assert.Equal(
        String.concat
            "\n"
            [ "- 頭"
              "  - 光輪: `black_halo`"
              "  - 髪色: `purple_hair`"
              "- 胸"
              "  - 上衣: `black_shirt, blue_track_jacket`"
              "- 腰"
              "  - 下衣: `blue_buruma`" ],
        rendered
            0.4
            [ "halo", 0.9
              "shirt", 0.85
              "buruma", 0.76
              "purple_hair", 0.71
              "black_shirt", 0.61
              "track_jacket", 0.58
              "blue_buruma", 0.54
              "black_halo", 0.5
              "blue_track_jacket", 0.45
              // 閾値に届かないタグは読まない。
              "twintails", 0.39 ]
    )

[<Fact>]
let ``値が1つに決まる枠は最も頻度の高い値を残す`` () =
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪の長さ: `long_hair`" ],
        rendered 0.3 [ "very_long_hair", 0.49; "long_hair", 0.89 ]
    )

[<Fact>]
let ``読めなかったタグと枠を決められなかったタグを結果へ残す`` () =
    let reading =
        read
            0.3
            (observe [ "halo", 0.9; "1girl", 0.8; "swimsuit", 0.7; "bow", 0.6; "jewelry", 0.5 ])

    Assert.Equal<(string * string) list>(
        [ "halo", "光輪" ],
        reading.Placed |> List.map (fun (observation, label) -> observation.Tag, label)
    )

    // 見た目ではないタグは、読めなかったタグとは分けて、理由と一緒に残す。
    Assert.Equal<(string * string) list>(
        [ "1girl", "人数と関係" ],
        reading.Ignored
        |> List.map (fun (observation, reason) -> observation.Tag, reason)
    )

    Assert.Equal<string list>([ "jewelry" ], reading.Unread |> List.map _.Tag)

    // 複数の枠の語彙で読めるタグは、どの枠か決められないので入れない。
    Assert.Equal<(string * string list) list>(
        [ "swimsuit", [ "衣装の系統"; "上衣" ]; "bow", [ "髪飾り"; "胸の小物" ] ],
        reading.Ambiguous
        |> List.map (fun (observation, labels) -> observation.Tag, labels)
    )

[<Fact>]
let ``付け耳のタグが一緒にあれば耳の種類を付け耳として読む`` () =
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 耳: `fox_ears`" ],
        rendered 0.3 [ "fox_ears", 0.8 ]
    )

    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 頭の装着物: `fake_animal_ears`"; "  - 付け耳の種類: `rabbit_ears`" ],
        rendered 0.3 [ "rabbit_ears", 0.8; "fake_animal_ears", 0.7 ]
    )

[<Fact>]
let ``頭に上げた眼鏡と背中に下げたかぶり物は着方で枠を分ける`` () =
    let reading =
        read 0.3 (observe [ "goggles_on_head", 0.8; "hat_on_back", 0.7; "glasses", 0.6 ])

    Assert.Equal<Garment<FaceWearKind> list>(
        [ wear Goggles |> withWearing [ OnHead ] ],
        reading.Appearance.Head.EyewearOnHead
    )

    Assert.Equal<Garment<HeadwearKind> list>(
        [ wear Hat |> withWearing [ OnBack ] ],
        reading.Appearance.Back.HeadwearOnBack
    )

    Assert.Equal<Garment<FaceWearKind> list>([ wear Glasses ], reading.Appearance.Face.FaceWear)
