module BluePrompt.Test.AppearanceReaderSpec

open Xunit
open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Reader

/// タグと頻度の組を観測にする。
let private observe (pairs: (string * float) list) : Observation list =
    pairs |> List.map (fun (tag, frequency) -> { Tag = tag; Frequency = frequency })

/// 読み取った見た目を書き出して、枠と値の並びとして見比べられるようにする。
let private rendered (threshold: float) (pairs: (string * float) list) : string =
    BluePrompt.Appearance.Writer.render (read threshold (observe pairs)).Appearance

[<Fact>]
let ``閾値以上のタグを枠へ入れ、同じ種類の値を畳む`` () =
    Assert.Equal(
        String.concat
            "\n"
            [ "- 頭"
              "  - ヘイロー: `black_halo`"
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
        rendered 0.4 [ "very_long_hair", 0.49; "long_hair", 0.89 ]
    )

[<Fact>]
let ``見た目ではないタグと読めなかったタグを分けて結果へ残す`` () =
    // 語彙に無いタグの例には、語彙へ足される見込みの無い、作った語を使う。
    let reading =
        read 0.4 (observe [ "halo", 0.9; "1girl", 0.8; "word_outside_vocabulary", 0.5 ])

    Assert.Equal<(string * string) list>(
        [ "halo", "ヘイロー" ],
        reading.Placed |> List.map (fun (observation, label) -> observation.Tag, label)
    )

    // 見た目ではないタグは、読めなかったタグとは分けて、理由と一緒に残す。
    Assert.Equal<(string * string) list>(
        [ "1girl", "人数と関係" ],
        reading.Ignored
        |> List.map (fun (observation, reason) -> observation.Tag, reason)
    )

    // 語彙に無いタグは、読めなかったタグとして残る。
    Assert.Equal<string list>([ "word_outside_vocabulary" ], reading.Unread |> List.map _.Tag)

[<Fact>]
let ``水着とセーラー服とパジャマは色や細部が付いていても衣装の系統として読む`` () =
    // 種類だけのタグと色の付いたタグは、1つの値に畳まれる。
    Assert.Equal(
        String.concat "\n" [ "- 全体"; "  - 衣装の系統: `black_swimsuit, serafuku, polka_dot_pajamas`" ],
        rendered
            0.4
            [ "swimsuit", 0.9
              "serafuku", 0.8
              "pajamas", 0.7
              "black_swimsuit", 0.6
              "polka_dot_pajamas", 0.5 ]
    )

    // ビキニやワンピース水着のような具体的な形は、上衣の種類として読む。
    Assert.Equal(
        String.concat
            "\n"
            [ "- 全体"
              "  - 衣装の系統: `swimsuit`"
              "- 胸"
              "  - 上衣: `black_bikini, school_swimsuit`" ],
        rendered 0.4 [ "swimsuit", 0.9; "black_bikini", 0.8; "school_swimsuit", 0.7 ]
    )

[<Fact>]
let ``衣装全体の話は全体の枠へ入れる`` () =
    // 単独のハイレグは衣装全体の切れ込みの深さで、衣服に付いたハイレグはその衣服の細部になる。
    Assert.Equal(
        String.concat
            "\n"
            [ "- 全体"
              "  - 衣装の系統: `highleg`"
              "  - 重ね着: `bikini_under_clothes`"
              "- 胸"
              "  - 上衣: `highleg_leotard`" ],
        rendered 0.4 [ "highleg", 0.9; "bikini_under_clothes", 0.8; "highleg_leotard", 0.7 ]
    )

[<Fact>]
let ``置き場所をタグだけでは決められないものは保留へ入れる`` () =
    // リボンと蝶結びは髪か首か胸かが決まらず、フリルと縞はどの衣服のものかが決まらない。
    // 色と細部は、決まらないままでも保つ。
    Assert.Equal(
        String.concat
            "\n"
            [ "- 胸"
              "  - 上衣: `striped_bikini`"
              "- 置き場所の保留"
              "  - 小物: `blue_striped_bow, ribbon, jewelry`"
              "  - 服の状態: `open_clothes`"
              "  - 細部: `frilled, striped, strapless`" ],
        rendered
            0.4
            [ "bow", 0.9
              "blue_bow", 0.85
              "frills", 0.8
              "striped_bow", 0.75
              "ribbon", 0.7
              "striped_clothes", 0.65
              "jewelry", 0.6
              "open_clothes", 0.55
              "strapless", 0.5
              // 衣服に付いた細部は、その衣服の値として読む。
              "striped_bikini", 0.45 ]
    )

[<Fact>]
let ``位置を言わない鈴は髪飾りとして読む`` () =
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪飾り: `hair_bell`"; "- 首"; "  - 首元: `neck_bell`" ],
        rendered 0.4 [ "bell", 0.9; "neck_bell", 0.8 ]
    )

[<Fact>]
let ``付け耳のタグが一緒にあれば耳の種類を付け耳として読む`` () =
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 耳: `fox_ears`" ],
        rendered 0.4 [ "fox_ears", 0.8 ]
    )

    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 頭の装着物: `fake_animal_ears`"; "  - 付け耳の種類: `rabbit_ears`" ],
        rendered 0.4 [ "rabbit_ears", 0.8; "fake_animal_ears", 0.7 ]
    )

[<Fact>]
let ``頭に上げた眼鏡と背中に下げたかぶり物は着方で枠を分ける`` () =
    let reading =
        read 0.4 (observe [ "goggles_on_head", 0.8; "hat_on_back", 0.7; "mask", 0.6 ])

    Assert.Equal<Garment<FaceWearKind> list>(
        [ wear Goggles |> withWearing [ OnHead ] ],
        reading.Appearance.Head.EyewearOnHead
    )

    Assert.Equal<Garment<HeadwearKind> list>(
        [ wear Hat |> withWearing [ OnBack ] ],
        reading.Appearance.Back.HeadwearOnBack
    )

    // 仮面は頭へ上げる眼鏡ではないので、顔の装着物のまま残る。
    Assert.Equal<Garment<FaceWearKind> list>([ wear Mask ], reading.Appearance.Face.FaceWear)

[<Fact>]
let ``頭に上げた眼鏡のタグが一緒にあれば眼鏡の種類を頭の側へ移す`` () =
    // レイのように、帽子の上へ橙色のレンズのサングラスを上げている姿。
    // 頭に上げていることと、眼鏡の種類と色は、別々のタグとして観測される。
    Assert.Equal(
        String.concat
            "\n"
            [ "- 頭"; "  - 頭に上げた眼鏡: `sunglasses_on_head, orange_tinted_eyewear_on_head`" ],
        rendered
            0.4
            [ "eyewear_on_headwear", 0.56
              "sunglasses", 0.46
              "tinted_eyewear", 0.44
              "orange-tinted_eyewear", 0.42 ]
    )

    // 頭に上げたタグが無ければ、眼鏡は顔に着けているものとして読む。
    Assert.Equal(
        String.concat "\n" [ "- 顔"; "  - 顔の装着物: `sunglasses`" ],
        rendered 0.4 [ "sunglasses", 0.46 ]
    )

    // 種類の分かるタグが無ければ、種類を言わない眼鏡のまま残す。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 頭に上げた眼鏡: `glasses_on_head`" ],
        rendered 0.4 [ "eyewear_on_head", 0.5 ]
    )

[<Fact>]
let ``頭に上げた仮面は眼鏡として読まず、顔の眼鏡も頭へ移さない`` () =
    // 仮面を頭に上げて、顔には眼鏡を掛けている姿。
    // 頭に上げているのは眼鏡ではないので、顔の眼鏡は顔に残る。
    // 仮面は頭に上げた眼鏡の枠へ入れず、着方を付けたまま顔の装着物に残す。
    Assert.Equal(
        String.concat "\n" [ "- 顔"; "  - 顔の装着物: `glasses, fox_mask, mask_on_head`" ],
        rendered 0.4 [ "glasses", 0.8; "fox_mask", 0.7; "mask_on_head", 0.6 ]
    )
