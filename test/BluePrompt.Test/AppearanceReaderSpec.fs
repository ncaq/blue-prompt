module BluePrompt.Test.AppearanceReaderSpec

open Xunit
open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Reader
open BluePrompt.Appearance.Slot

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
        rendered 0.4 [ "short_hair", 0.49; "long_hair", 0.89 ]
    )

[<Fact>]
let ``一緒に観測された上位の値は下位の値へ寄せる`` () =
    // マキのように、2つのお団子があれば、種類を言わないお団子は言い直しでしかない。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪型: `double_bun`"; "  - 耳: `cat_ears`" ],
        rendered 0.4 [ "hair_bun", 0.59; "double_bun", 0.56; "animal_ears", 0.49; "cat_ears", 0.43 ]
    )

    // 辺を辿った先の上位の値も寄せる。
    Assert.Equal(
        "- 持ち物: `assault_rifle`",
        rendered 0.4 [ "gun", 0.9; "rifle", 0.7; "assault_rifle", 0.6 ]
    )

    // 下位の値が観測されていなければ、上位の値のまま残す。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪型: `hair_bun`" ],
        rendered 0.4 [ "hair_bun", 0.59; "double_bun", 0.39 ]
    )

[<Fact>]
let ``danbooruに含意の無い上位の値も一般グラフで下位の値へ寄せる`` () =
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪型: `side_ponytail`" ],
        rendered 0.4 [ "side_ponytail", 0.7; "ponytail", 0.5 ]
    )

    // 由来の違う辺を跨いでも寄せる。
    // `under-rim_eyewear`から`semi-rimless_eyewear`はdanbooru由来で、そこから`glasses`は一般グラフ。
    Assert.Equal(
        String.concat "\n" [ "- 顔"; "  - 顔の装着物: `under-rim_eyewear`" ],
        rendered 0.4 [ "glasses", 0.8; "under-rim_eyewear", 0.5 ]
    )

[<Fact>]
let ``上位の値に付いた色と細部と着方は下位の値へ移る`` () =
    // 色は種類を言わないタグの側に付いて観測されることが多い。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 角: `black_demon_horns`" ],
        rendered 0.4 [ "horns", 0.9; "black_horns", 0.6; "demon_horns", 0.5 ]
    )

    Assert.Equal(
        String.concat "\n" [ "- 胸"; "  - 上衣: `blue_open_track_jacket_partially_removed`" ],
        rendered
            0.4
            [ "jacket", 0.9
              "open_jacket", 0.7
              "track_jacket", 0.6
              "blue_jacket", 0.5
              "jacket_partially_removed", 0.45 ]
    )

    // 下位の値が複数あれば、その全てへ寄せる。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - かぶり物: `white_straw_hat, white_sun_hat`" ],
        rendered 0.4 [ "hat", 0.9; "straw_hat", 0.7; "white_hat", 0.6; "sun_hat", 0.5 ]
    )

[<Fact>]
let ``色が食い違う上位の値は別の物かもしれないので寄せない`` () =
    Assert.Equal(
        String.concat "\n" [ "- 胸"; "  - 上衣: `black_jacket, blue_track_jacket`" ],
        rendered 0.4 [ "black_jacket", 0.6; "blue_track_jacket", 0.5 ]
    )

[<Fact>]
let ``値が1つに決まる枠でも上位の値を下位の値へ寄せる`` () =
    // danbooruの含意がある組では、上位の値の頻度が必ず下位の値以上になる。
    // 寄せずに最も頻度の高い値を選ぶと、下位の値が選ばれることが無い。
    Assert.Equal(
        String.concat
            "\n"
            [ "- 頭"; "  - 横髪: `asymmetrical_sidelocks`"; "- 腰"; "  - 尾の本数: `two_tails`" ],
        rendered
            0.4
            [ "sidelocks", 0.8
              "multiple_tails", 0.76
              "two_tails", 0.68
              "asymmetrical_sidelocks", 0.45 ]
    )

[<Fact>]
let ``曖昧グラフで繋がった値は上位の値に対する頻度の割合で段を決める`` () =
    // `long_hair`が付いた投稿の3割以上に`very_long_hair`も付いていれば、長い方を採る。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪の長さ: `very_long_hair`" ],
        rendered 0.4 [ "very_long_hair", 0.49; "long_hair", 0.89 ]
    )

    // 3割に届かなければ、閾値以上でも短い方を採る。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪の長さ: `long_hair`" ],
        rendered 0.2 [ "very_long_hair", 0.25; "long_hair", 0.9 ]
    )

    // 値を並べて持つ枠でも同じように決めて、採らなかった下位の値は残さない。
    Assert.Equal(
        String.concat "\n" [ "- 腕"; "  - 袖: `sleeves_past_wrists`" ],
        rendered 0.2 [ "sleeves_past_wrists", 0.9; "sleeves_past_fingers", 0.25 ]
    )

    // 採った下位の値は、一般グラフで繋がったさらに上位の値も寄せる。
    Assert.Equal(
        String.concat "\n" [ "- 腕"; "  - 袖: `sleeves_past_fingers`" ],
        rendered
            0.4
            [ "long_sleeves", 0.48
              "sleeves_past_wrists", 0.44
              "sleeves_past_fingers", 0.4 ]
    )

[<Fact>]
let ``曖昧グラフの下位の値は閾値に届かなくても割合が足りれば採る`` () =
    // マコトのように、足元まで届く髪でも`very_long_hair`まで付くのは投稿の一部になる。
    let reading =
        read 0.4 (observe [ "long_hair", 0.84; "halo", 0.8; "very_long_hair", 0.28 ])

    Assert.Equal(Some VeryLongHair, reading.Appearance.Head.HairLength)

    // 採った閾値未満のタグも、枠へ入れたタグとして結果へ残す。
    Assert.Equal<(string * string) list>(
        [ "long_hair", "髪の長さ"; "halo", "ヘイロー"; "very_long_hair", "髪の長さ" ],
        reading.Placed |> List.map (fun (observation, label) -> observation.Tag, label)
    )

    // ヒマリのように、割合が足りなければ採らない。採らなかった閾値未満のタグは結果へ残さない。
    let waist = read 0.4 (observe [ "long_hair", 0.86; "very_long_hair", 0.23 ])
    Assert.Equal(Some LongHair, waist.Appearance.Head.HairLength)

    Assert.Equal<string list>(
        [ "long_hair" ],
        waist.Placed |> List.map (fun (observation, _) -> observation.Tag)
    )

    // 上位の値が閾値に届いていなければ、割合が足りていても採らない。
    Assert.Equal("", rendered 0.4 [ "long_hair", 0.3; "very_long_hair", 0.25 ])

    // 割合で採るのは曖昧グラフの下位の値だけで、他のグラフの下位の値は閾値で決まる。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪型: `hair_bun`" ],
        rendered 0.4 [ "hair_bun", 0.5; "double_bun", 0.39 ]
    )

[<Fact>]
let ``曖昧グラフの段を2つ跨ぐ時は1段ずつ比べる`` () =
    // `absurdly_long_hair`は`long_hair`の3割に届かないが、すぐ上の段の`very_long_hair`の3割には届く。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪の長さ: `absurdly_long_hair`" ],
        rendered 0.4 [ "long_hair", 0.9; "very_long_hair", 0.6; "absurdly_long_hair", 0.2 ]
    )

    // 間の段を採らなければ、その下の段も採らない。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 髪の長さ: `long_hair`" ],
        rendered 0.4 [ "long_hair", 0.9; "very_long_hair", 0.2; "absurdly_long_hair", 0.15 ]
    )

[<Fact>]
let ``細部も一緒に付いた下位の細部へ寄せる`` () =
    Assert.Equal(
        String.concat
            "\n"
            [ "- 胸"
              "  - 上衣: `grey_vertical-striped_kimono`"
              "- 置き場所の保留"
              "  - 細部: `center_frills`" ],
        rendered
            0.4
            [ "kimono", 0.9
              "striped_kimono", 0.7
              "frills", 0.65
              "grey_kimono", 0.6
              "vertical-striped_kimono", 0.5
              "center_frills", 0.45 ]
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

    // 付け耳の種類へ移す前に、種類を言わない獣耳は兎耳へ寄せてある。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - 頭の装着物: `fake_animal_ears`"; "  - 付け耳の種類: `rabbit_ears`" ],
        rendered 0.4 [ "animal_ears", 0.9; "rabbit_ears", 0.8; "fake_animal_ears", 0.7 ]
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
let ``背中に下げたかぶり物は頭のかぶり物の種類へ寄せない`` () =
    // ベレー帽をかぶって、別の帽子を背中に下げている姿。
    // 頭と背中は別の枠なので、背中の帽子の種類を頭のベレー帽から作り出さない。
    Assert.Equal(
        String.concat "\n" [ "- 頭"; "  - かぶり物: `beret`"; "- 背中"; "  - 背中に下げたかぶり物: `hat_on_back`" ],
        rendered 0.4 [ "hat", 0.9; "beret", 0.7; "hat_on_back", 0.5 ]
    )

    // 背中の枠の中では寄せる。
    Assert.Equal(
        String.concat "\n" [ "- 背中"; "  - 背中に下げたかぶり物: `straw_hat_on_back`" ],
        rendered 0.4 [ "hat_on_back", 0.7; "straw_hat_on_back", 0.5 ]
    )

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
    // 種類を言わない仮面の着方は、上位グラフで狐の面へ寄る。
    Assert.Equal(
        String.concat "\n" [ "- 顔"; "  - 顔の装着物: `glasses, fox_mask_on_head`" ],
        rendered 0.4 [ "glasses", 0.8; "fox_mask", 0.7; "mask_on_head", 0.6 ]
    )
