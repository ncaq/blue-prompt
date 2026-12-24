/// 肩の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Shoulders

open BluePrompt.Appearance.Vocabulary

/// 肩の小物。肩に羽織った上着は衣服の本体なので胸の上衣に入れる。
[<Struct>]
type ShoulderAccessory =
    | Epaulettes
    | ShoulderArmor
    | ShoulderPads

let shoulderAccessory: Vocabulary<Garment<ShoulderAccessory>> =
    garment
    <| ofUnion (fun accessory ->
        match accessory with
        | Epaulettes -> names "epaulettes" []
        | ShoulderArmor -> names "shoulder_armor" [ "pauldrons" ]
        | ShoulderPads -> names "shoulder_pads" [])

/// 肩の露出。
[<Struct>]
type ShoulderExposure =
    | BareShoulders
    | OffShoulders
    | ShoulderCutout

let shoulderExposure: Vocabulary<ShoulderExposure> =
    ofUnion (fun exposure ->
        match exposure with
        | BareShoulders -> names "bare_shoulders" []
        | OffShoulders -> names "off_shoulder" []
        | ShoulderCutout -> names "shoulder_cutout" [])

/// 肩。
type Shoulders =
    {
        /// 肩の小物。衣装。
        ShoulderAccessories: Garment<ShoulderAccessory> list
        /// 肩の露出。衣装。
        ShoulderExposure: ShoulderExposure list
    }
