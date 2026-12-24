/// 髪の配色から横髪までの、髪の値の型と語彙。頭の型が使う。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Hair

open BluePrompt.Appearance.Vocabulary

/// 髪の配色。2色以上の髪の、色の入り方。
[<Struct>]
type HairColoring =
    | MulticoloredHair
    | ColoredInnerHair
    | TwoToneHair
    | StreakedHair
    | GradientHair

let hairColoring: Vocabulary<HairColoring> =
    ofUnion (fun coloring ->
        match coloring with
        | MulticoloredHair -> names "multicolored_hair" []
        | ColoredInnerHair -> names "colored_inner_hair" []
        | TwoToneHair -> names "two-tone_hair" []
        | StreakedHair -> names "streaked_hair" []
        | GradientHair -> names "gradient_hair" [])

/// 髪の配色の上位グラフ。
let hairColoringHypernymy: Hypernymy<HairColoring> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ MulticoloredHair, [ ColoredInnerHair; TwoToneHair; StreakedHair; GradientHair ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 髪の長さ。短い方から長い方への順。
/// 値は1つに決まるので、`long_hair, very_long_hair`のような併記はどちらか1つにする。
[<Struct>]
type HairLength =
    | ShortHair
    | MediumHair
    | LongHair
    | VeryLongHair
    | AbsurdlyLongHair

let hairLength: Vocabulary<HairLength> =
    ofUnion (fun length ->
        match length with
        | ShortHair -> names "short_hair" []
        | MediumHair -> names "medium_hair" [ "shoulder-length_hair" ]
        | LongHair -> names "long_hair" []
        | VeryLongHair -> names "very_long_hair" []
        | AbsurdlyLongHair -> names "absurdly_long_hair" [])

/// 髪の長さの上位グラフ。
/// danbooruは`long_hair`を腰までの髪、`very_long_hair`を腰より長く床までの髪、
/// `absurdly_long_hair`を床より長い髪と定めていて、定義の上では段どうしが両立しない。
/// 一方で長い方から短い方への含意があるので、長い方のタグが付いた投稿には短い方のタグも必ず付く。
/// どの段が正しいのかは観測された頻度で分けるので、どちらの辺も曖昧グラフへ置く。
/// `short_hair`と`medium_hair`は含意で繋がっていないので、辺を持たない。
let hairLengthHypernymy: Hypernymy<HairLength> =
    hypernymy
        { Danbooru = unrelated
          General = unrelated
          Ambiguous =
            hypernymGraph [ LongHair, [ VeryLongHair ]; VeryLongHair, [ AbsurdlyLongHair ] ] }

/// 髪質。
[<Struct>]
type HairTexture =
    | WavyHair
    | CurlyHair
    | MessyHair
    | StraightHair
    | FluffyHair

let hairTexture: Vocabulary<HairTexture> =
    ofUnion (fun texture ->
        match texture with
        | WavyHair -> names "wavy_hair" []
        | CurlyHair -> names "curly_hair" []
        | MessyHair -> names "messy_hair" []
        | StraightHair -> names "straight_hair" []
        | FluffyHair -> names "fluffy_hair" [])

/// 髪型。結い方と切り方。
[<Struct>]
type Hairstyle =
    | Twintails
    | LowTwintails
    | Ponytail
    | SidePonytail
    | OneSideUp
    | TwoSideUp
    | HairBun
    | DoubleBun
    | Braid
    | TwinBraids
    | BobCut
    | HimeCut
    | HairPulledBack
    | SingleSideBun
    | SingleBraid
    | SideBraid
    | BraidOverShoulder
    | LowPonytail
    | LowTwinBraids
    | ShortTwintails
    | DrillHair
    | TwinDrills
    | HalfUpdo
    | WolfCut
    | HairBehindEar
    | HairOnHorn
    | FeatherHair
    | FlowerShapedHair

let hairstyle: Vocabulary<Hairstyle> =
    ofUnion (fun style ->
        match style with
        | Twintails -> names "twintails" [ "twin_tails" ]
        | LowTwintails -> names "low_twintails" []
        | Ponytail -> names "ponytail" []
        | SidePonytail -> names "side_ponytail" []
        | OneSideUp -> names "one_side_up" []
        | TwoSideUp -> names "two_side_up" []
        | HairBun -> names "hair_bun" [ "single_hair_bun" ]
        | DoubleBun -> names "double_bun" []
        | Braid -> names "braid" []
        | TwinBraids -> names "twin_braids" []
        | BobCut -> names "bob_cut" []
        | HimeCut -> names "hime_cut" []
        | HairPulledBack -> names "hair_pulled_back" []
        | SingleSideBun -> names "single_side_bun" []
        | SingleBraid -> names "single_braid" []
        | SideBraid -> names "side_braid" []
        | BraidOverShoulder -> names "braid_over_shoulder" []
        | LowPonytail -> names "low_ponytail" []
        | LowTwinBraids -> names "low_twin_braids" []
        | ShortTwintails -> names "short_twintails" []
        | DrillHair -> names "drill_hair" []
        | TwinDrills -> names "twin_drills" []
        | HalfUpdo -> names "half_updo" []
        | WolfCut -> names "wolf_cut" []
        | HairBehindEar -> names "hair_behind_ear" []
        | HairOnHorn -> names "hair_on_horn" []
        | FeatherHair -> names "feather_hair" []
        | FlowerShapedHair -> names "flower-shaped_hair" [])

/// 髪型の上位グラフ。
/// `side_ponytail`と`braid_over_shoulder`は、danbooruでは`ponytail`と`braid`を含意しない。
let hairstyleHypernymy: Hypernymy<Hairstyle> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Twintails, [ LowTwintails; ShortTwintails ]
                  Ponytail, [ LowPonytail ]
                  HairBun, [ DoubleBun; SingleSideBun ]
                  Braid, [ TwinBraids; SingleBraid; SideBraid ]
                  TwinBraids, [ LowTwinBraids ]
                  DrillHair, [ TwinDrills ] ]
          General = hypernymGraph [ Ponytail, [ SidePonytail ]; Braid, [ BraidOverShoulder ] ]
          Ambiguous = unrelated }

/// アホ毛。
[<Struct>]
type Ahoge =
    | PlainAhoge
    | HugeAhoge
    | AntennaHair

let ahoge: Vocabulary<Ahoge> =
    ofUnion (fun ahoge ->
        match ahoge with
        | PlainAhoge -> names "ahoge" []
        | HugeAhoge -> names "huge_ahoge" []
        | AntennaHair -> names "antenna_hair" [])

/// アホ毛の上位グラフ。
/// `ahoge`は大きさを言わない語で、`huge_ahoge`と両立しない段を表してはいないので、曖昧グラフには置かない。
let ahogeHypernymy: Hypernymy<Ahoge> =
    hypernymy
        { Danbooru = hypernymGraph [ PlainAhoge, [ HugeAhoge ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 前髪。目にかかる髪も前髪の一部としてここに入れる。
[<Struct>]
type Bangs =
    | BluntBangs
    | PartedBangs
    | SweptBangs
    | AsymmetricalBangs
    | HairBetweenEyes
    | HairOverOneEye
    | HairOverEyes
    | HairIntakes
    | CrossedBangs
    | DoublePartedBangs
    | Forehead

let bangs: Vocabulary<Bangs> =
    ofUnion (fun bangs ->
        match bangs with
        | BluntBangs -> names "blunt_bangs" []
        | PartedBangs -> names "parted_bangs" []
        | SweptBangs -> names "swept_bangs" []
        | AsymmetricalBangs -> names "asymmetrical_bangs" []
        | HairBetweenEyes -> names "hair_between_eyes" [ "long_hair_between_eyes" ]
        | HairOverOneEye -> names "hair_over_one_eye" []
        | HairOverEyes -> names "hair_over_eyes" []
        | HairIntakes -> names "hair_intakes" []
        | CrossedBangs -> names "crossed_bangs" []
        | DoublePartedBangs -> names "double-parted_bangs" []
        | Forehead -> names "forehead" [])

/// 横髪。
[<Struct>]
type Sidelocks =
    | PlainSidelocks
    | AsymmetricalSidelocks

let sidelocks: Vocabulary<Sidelocks> =
    ofUnion (fun sidelocks ->
        match sidelocks with
        | PlainSidelocks -> names "sidelocks" []
        | AsymmetricalSidelocks -> names "asymmetrical_sidelocks" [])

/// 横髪の上位グラフ。
let sidelocksHypernymy: Hypernymy<Sidelocks> =
    hypernymy
        { Danbooru = hypernymGraph [ PlainSidelocks, [ AsymmetricalSidelocks ] ]
          General = unrelated
          Ambiguous = unrelated }
