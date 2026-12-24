/// 背中の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Back

open BluePrompt.Appearance.Vocabulary

/// 翼の種類。
[<Struct>]
type WingKind =
    | Wings
    | FeatheredWings
    | AngelWings
    | DemonWings
    | BatWings
    | MechanicalWings

let wings: Vocabulary<Colored<WingKind>> =
    colored (
        ofUnion (fun kind ->
            match kind with
            | Wings -> names "wings" []
            | FeatheredWings -> names "feathered_wings" []
            | AngelWings -> names "angel_wings" []
            | DemonWings -> names "demon_wings" []
            | BatWings -> names "bat_wings" []
            | MechanicalWings -> names "mechanical_wings" [])
    )

/// 翼の種類の上位グラフ。
/// danbooruのwikiは`angel_wings`を白い羽の翼だと説明しているが、`feathered_wings`への含意は無い。
let wingsHypernymy: Hypernymy<WingKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Wings, [ FeatheredWings; AngelWings; DemonWings; BatWings; MechanicalWings ] ]
          General = hypernymGraph [ FeatheredWings, [ AngelWings ] ]
          Ambiguous = unrelated }

/// 翼の種類とは別に付く、翼の特徴。生えている位置と数と大きさ。
[<Struct>]
type WingTrait =
    | LowWings
    | SingleWing
    | MiniWings

let wingTrait: Vocabulary<WingTrait> =
    ofUnion (fun wingTrait ->
        match wingTrait with
        | LowWings -> names "low_wings" []
        | SingleWing -> names "single_wing" []
        | MiniWings -> names "mini_wings" [])

/// 背中の小物の種類。下ろしたフードは頭ではなくここに入れる。
[<Struct>]
type BackAccessoryKind =
    | BackBow
    | HoodDown
    | WingOrnament

let backAccessory: Vocabulary<Garment<BackAccessoryKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | BackBow -> names "back_bow" []
            | HoodDown -> names "hood_down" []
            | WingOrnament -> names "wing_ornament" [])
    )

/// 背中の露出。
[<Struct>]
type BackExposure =
    | BareBack
    | BackCutout
    | BacklessOutfit

let backExposure: Vocabulary<BackExposure> =
    ofUnion (fun exposure ->
        match exposure with
        | BareBack -> names "bare_back" []
        | BackCutout -> names "back_cutout" []
        | BacklessOutfit -> names "backless_outfit" [])

/// 背中。前を先に読むので胸の後に置く。
type Back =
    {
        /// 翼。固有。
        Wings: Colored<WingKind> list
        /// 翼の特徴。固有。
        WingTraits: WingTrait list
        /// 背中の小物。衣装。
        BackAccessories: Garment<BackAccessoryKind> list
        /// 背中に下げたかぶり物。衣装。語彙はheadwearで、着方にOnBackを持たせる。
        HeadwearOnBack: Garment<HeadwearKind> list
        /// 背中の露出。衣装。
        BackExposure: BackExposure list
    }
