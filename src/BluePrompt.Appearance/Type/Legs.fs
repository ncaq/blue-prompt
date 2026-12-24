/// 脚の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Legs

open BluePrompt.Appearance.Vocabulary

/// レッグウェアの種類。
/// 左右で違うものはキャラクターの特定に強く効くので、専用の種類を持つ。
[<Struct>]
type LegwearKind =
    | Pantyhose
    | Thighhighs
    | SingleThighhigh
    | Kneehighs
    | Socks
    | LooseSocks
    | Leggings
    | LegWarmers
    | MismatchedLegwear
    | AsymmetricalLegwear
    | ThighbandPantyhose
    | SeamedLegwear

let legwear: Vocabulary<Garment<LegwearKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Pantyhose -> names "pantyhose" [ "tights" ]
            | Thighhighs -> names "thighhighs" [ "thigh_highs" ]
            | SingleThighhigh -> names "single_thighhigh" []
            | Kneehighs -> names "kneehighs" [ "knee_highs" ]
            | Socks -> names "socks" []
            | LooseSocks -> names "loose_socks" []
            | Leggings -> names "leggings" []
            | LegWarmers -> names "leg_warmers" []
            | MismatchedLegwear -> names "mismatched_legwear" []
            | AsymmetricalLegwear -> names "asymmetrical_legwear" []
            | ThighbandPantyhose -> names "thighband_pantyhose" []
            | SeamedLegwear -> names "seamed_legwear" [])
    )

/// レッグウェアの種類の上位グラフ。
let legwearHypernymy: Hypernymy<LegwearKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Pantyhose, [ ThighbandPantyhose ]
                  Thighhighs, [ SingleThighhigh ]
                  Socks, [ Kneehighs; LooseSocks ]
                  AsymmetricalLegwear, [ MismatchedLegwear ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 脚の小物の種類。
[<Struct>]
type LegAccessoryKind =
    | ThighStrap
    | ThighHolster
    | GarterStraps
    | LegRibbon
    | KneePads
    | Anklet

let legAccessory: Vocabulary<Garment<LegAccessoryKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | ThighStrap -> names "thigh_strap" []
            | ThighHolster -> names "thigh_holster" []
            | GarterStraps -> names "garter_straps" []
            | LegRibbon -> names "leg_ribbon" []
            | KneePads -> names "knee_pads" []
            | Anklet -> names "anklet" [])
    )

/// 脚の露出。
[<Struct>]
type LegExposure =
    | Thighs
    | ZettaiRyouiki
    | BareLegs

let legExposure: Vocabulary<LegExposure> =
    ofUnion (fun exposure ->
        match exposure with
        | Thighs -> names "thighs" []
        | ZettaiRyouiki -> names "zettai_ryouiki" []
        | BareLegs -> names "bare_legs" [])

/// 脚。付け根の腰の後に置く。
type Legs =
    {
        /// レッグウェア。衣装。
        Legwear: Garment<LegwearKind> list
        /// 脚の小物。衣装。
        LegAccessories: Garment<LegAccessoryKind> list
        /// 脚の露出。衣装。
        LegExposure: LegExposure list
    }
