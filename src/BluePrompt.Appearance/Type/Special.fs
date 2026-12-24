/// 特殊な見た目の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Special

open BluePrompt.Appearance.Vocabulary

/// 人外の肌の種類。色は肌そのものの色を表す。
/// 人の肌の濃淡は全体の肌の色に書く。
[<Struct>]
type InhumanSkinKind =
    | ColoredSkin
    | ColoredExtremities

let inhumanSkin: Vocabulary<Colored<InhumanSkinKind>> =
    colored (
        ofUnion (fun kind ->
            match kind with
            | ColoredSkin -> names "colored_skin" [ "skin" ]
            | ColoredExtremities -> names "colored_extremities" [ "extremities" ])
    )

/// 特殊な瞳の種類。色は瞳孔の色を表す。
[<Struct>]
type PupilKind =
    | Pupils
    | SlitPupils
    | HorizontalPupils
    | MismatchedPupils
    | SymbolShapedPupils
    | HeartShapedPupils
    | StarShapedPupils
    | CrossShapedPupils
    | RingedEyes
    | BrightPupils

let pupils: Vocabulary<Colored<PupilKind>> =
    colored (
        ofUnion (fun kind ->
            match kind with
            | Pupils -> names "pupils" [ "colored_pupils" ]
            | SlitPupils -> names "slit_pupils" []
            | HorizontalPupils -> names "horizontal_pupils" []
            | MismatchedPupils -> names "mismatched_pupils" []
            | SymbolShapedPupils -> names "symbol-shaped_pupils" []
            | HeartShapedPupils -> names "heart-shaped_pupils" []
            | StarShapedPupils -> names "star-shaped_pupils" []
            | CrossShapedPupils -> names "cross-shaped_pupils" []
            | RingedEyes -> names "ringed_eyes" []
            | BrightPupils -> names "bright_pupils" [])
    )

/// 特殊な瞳の種類の上位グラフ。
let pupilsHypernymy: Hypernymy<PupilKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ SymbolShapedPupils, [ HeartShapedPupils; StarShapedPupils; CrossShapedPupils ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 牙。
[<Struct>]
type Fang =
    | SingleFang
    | BothFangs
    | SkinFang
    | SharpTeeth

let fang: Vocabulary<Fang> =
    ofUnion (fun fang ->
        match fang with
        | SingleFang -> names "fang" []
        | BothFangs -> names "fangs" []
        | SkinFang -> names "skin_fang" []
        | SharpTeeth -> names "sharp_teeth" [])

/// 牙の上位グラフ。
let fangHypernymy: Hypernymy<Fang> =
    hypernymy
        { Danbooru = hypernymGraph [ SingleFang, [ SkinFang ] ]
          General = unrelated
          Ambiguous = unrelated }

/// ほくろ。位置ごとに別の値にする。
[<Struct>]
type Mole =
    | PlainMole
    | MoleUnderEye
    | MoleUnderMouth
    | MoleOnNeck
    | MoleOnBreast
    | MoleOnThigh

let mole: Vocabulary<Mole> =
    ofUnion (fun mole ->
        match mole with
        | PlainMole -> names "mole" []
        | MoleUnderEye -> names "mole_under_eye" []
        | MoleUnderMouth -> names "mole_under_mouth" []
        | MoleOnNeck -> names "mole_on_neck" []
        | MoleOnBreast -> names "mole_on_breast" []
        | MoleOnThigh -> names "mole_on_thigh" [])

/// ほくろの上位グラフ。
let moleHypernymy: Hypernymy<Mole> =
    /// 位置を言うほくろ。
    let located =
        [ MoleUnderEye; MoleUnderMouth; MoleOnNeck; MoleOnBreast; MoleOnThigh ]

    hypernymy
        { Danbooru = hypernymGraph [ PlainMole, located ]
          General = unrelated
          Ambiguous = unrelated }

/// そばかす、模様、日焼け跡。顔に貼ったシールもここに入れる。
[<Struct>]
type Marking =
    | Freckles
    | WhiskerMarkings
    | FacialMark
    | ForeheadMark
    | ForeheadJewel
    | BlushStickers
    | StickerOnFace
    | StarStickerOnFace
    | Tanlines
    | BagsUnderEyes

let marking: Vocabulary<Marking> =
    ofUnion (fun marking ->
        match marking with
        | Freckles -> names "freckles" []
        | WhiskerMarkings -> names "whisker_markings" []
        | FacialMark -> names "facial_mark" []
        | ForeheadMark -> names "forehead_mark" []
        | ForeheadJewel -> names "forehead_jewel" []
        | BlushStickers -> names "blush_stickers" []
        | StickerOnFace -> names "sticker_on_face" []
        // danbooruは頬の星のシールを、星の形があることだけを表すstar_(symbol)で書くことがある。
        // 衣服の柄にも使われる語だが、この枠の中では顔の印として読む。
        | StarStickerOnFace -> names "star_sticker_on_face" [ "star_sticker"; "star_(symbol)" ]
        | Tanlines -> names "tanlines" [ "tan_lines" ]
        | BagsUnderEyes -> names "bags_under_eyes" [])

/// そばかす、模様、日焼け跡の上位グラフ。
/// danbooruは`star_sticker`から`sticker`を含意させるだけで、`sticker_on_face`へは繋げていない。
let markingHypernymy: Hypernymy<Marking> =
    hypernymy
        { Danbooru = hypernymGraph [ FacialMark, [ WhiskerMarkings; ForeheadMark ] ]
          General = hypernymGraph [ StickerOnFace, [ StarStickerOnFace ] ]
          Ambiguous = unrelated }

/// 傷と包帯と絆創膏。位置ごとに別の値にする。
[<Struct>]
type Injury =
    | Scar
    | ScarOnFace
    | ScarAcrossEye
    | Bandages
    | BandagedHead
    | BandagedNeck
    | BandagedArm
    | BandagedLeg
    | Bandaid
    | BandaidOnFace
    | BandaidOnNose

let injury: Vocabulary<Injury> =
    ofUnion (fun injury ->
        match injury with
        | Scar -> names "scar" []
        | ScarOnFace -> names "scar_on_face" []
        | ScarAcrossEye -> names "scar_across_eye" []
        | Bandages -> names "bandages" []
        | BandagedHead -> names "bandaged_head" []
        | BandagedNeck -> names "bandaged_neck" []
        | BandagedArm -> names "bandaged_arm" []
        | BandagedLeg -> names "bandaged_leg" []
        | Bandaid -> names "bandaid" []
        | BandaidOnFace -> names "bandaid_on_face" []
        | BandaidOnNose -> names "bandaid_on_nose" [])

/// 傷と包帯と絆創膏の上位グラフ。
let injuryHypernymy: Hypernymy<Injury> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Scar, [ ScarOnFace ]
                  ScarOnFace, [ ScarAcrossEye ]
                  Bandages, [ BandagedHead; BandagedNeck; BandagedArm; BandagedLeg ]
                  Bandaid, [ BandaidOnFace ]
                  BandaidOnFace, [ BandaidOnNose ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 刺青。位置ごとに別の値にする。
[<Struct>]
type Tattoo =
    | PlainTattoo
    | FacialTattoo
    | ArmTattoo
    | ThighTattoo

let tattoo: Vocabulary<Tattoo> =
    ofUnion (fun tattoo ->
        match tattoo with
        | PlainTattoo -> names "tattoo" []
        | FacialTattoo -> names "facial_tattoo" []
        | ArmTattoo -> names "arm_tattoo" []
        | ThighTattoo -> names "thigh_tattoo" [])

/// 刺青の上位グラフ。
/// `thigh_tattoo`は、danbooruでは`tattoo`を含意しない。
let tattooHypernymy: Hypernymy<Tattoo> =
    hypernymy
        { Danbooru = hypernymGraph [ PlainTattoo, [ FacialTattoo; ArmTattoo ] ]
          General = hypernymGraph [ PlainTattoo, [ ThighTattoo ] ]
          Ambiguous = unrelated }

/// 部位の枠には収まらない、人外の部位。
[<Struct>]
type InhumanPart =
    | HeadWings
    | SingleHeadWing
    | SnakeHair
    | Fins
    | HeadFins
    | ExtraEyes

let inhumanPart: Vocabulary<InhumanPart> =
    ofUnion (fun part ->
        match part with
        | HeadWings -> names "head_wings" []
        | SingleHeadWing -> names "single_head_wing" []
        | SnakeHair -> names "snake_hair" []
        | Fins -> names "fins" []
        | HeadFins -> names "head_fins" []
        | ExtraEyes -> names "extra_eyes" [])

/// 人外の部位の上位グラフ。
let inhumanPartHypernymy: Hypernymy<InhumanPart> =
    hypernymy
        { Danbooru = hypernymGraph [ HeadWings, [ SingleHeadWing ]; Fins, [ HeadFins ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 機械の部位。機械のヘイローや尾は、ヘイローや尾の枠の値として書く。
[<Struct>]
type MechanicalPart =
    | MechanicalArms
    | MechanicalHands
    | MechanicalLegs
    | RobotJoints

let mechanicalPart: Vocabulary<MechanicalPart> =
    ofUnion (fun part ->
        match part with
        | MechanicalArms -> names "mechanical_arms" []
        | MechanicalHands -> names "mechanical_hands" []
        | MechanicalLegs -> names "mechanical_legs" []
        | RobotJoints -> names "robot_joints" [])

/// 化粧とネイルの種類。
[<Struct>]
type MakeupKind =
    | Makeup
    | Lipstick
    | Eyeshadow
    | Eyeliner
    | NailPolish
    | LongFingernails

/// danbooruは口紅と爪の色を`red_lips`と`black_nails`のように書くので、
/// 色を剥がした残りの語を別の表記として読む。
let makeup: Vocabulary<Colored<MakeupKind>> =
    colored (
        ofUnion (fun kind ->
            match kind with
            | Makeup -> names "makeup" []
            | Lipstick -> names "lipstick" [ "lips" ]
            | Eyeshadow -> names "eyeshadow" []
            | Eyeliner -> names "eyeliner" []
            | NailPolish -> names "nail_polish" [ "nails" ]
            | LongFingernails -> names "long_fingernails" [])
    )

/// 化粧とネイルの種類の上位グラフ。
let makeupHypernymy: Hypernymy<MakeupKind> =
    hypernymy
        { Danbooru = hypernymGraph [ Makeup, [ Lipstick; Eyeshadow; Eyeliner ] ]
          General = unrelated
          Ambiguous = unrelated }

/// そのキャラクターに固有の小道具。身に着けていて、持ち物とも衣服とも言えないもの。
[<Struct>]
type SignatureProp =
    | FakeMustache
    | LeafOnHead
    | FakeFacialHair

let signatureProp: Vocabulary<SignatureProp> =
    ofUnion (fun prop ->
        match prop with
        | FakeMustache -> names "fake_mustache" []
        | LeafOnHead -> names "leaf_on_head" [ "leaf" ]
        | FakeFacialHair -> names "fake_facial_hair" [])

/// 固有の小道具の上位グラフ。
let signaturePropHypernymy: Hypernymy<SignatureProp> =
    hypernymy
        { Danbooru = hypernymGraph [ FakeFacialHair, [ FakeMustache ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 特殊な見た目。
/// ごく少数のキャラクターにしか無い特徴で、部位の枠へ入れても大半が空になるものを分けている。
/// どの部位にあるのかは、`mole_under_eye`のように値そのものが表す。
/// 固有を先に、衣装を後に並べる。
type Special =
    {
        /// 人外の肌。固有。
        InhumanSkin: Colored<InhumanSkinKind> list
        /// 特殊な瞳。固有。
        Pupils: Colored<PupilKind> list
        /// 牙。固有。
        Fangs: Fang list
        /// ほくろ。固有。
        Moles: Mole list
        /// そばかす、模様、日焼け跡。固有。
        Markings: Marking list
        /// 傷と包帯と絆創膏。怪我として描かれていれば固有で、衣装の一部なら衣装として扱う。
        Injuries: Injury list
        /// 刺青。固有。
        Tattoos: Tattoo list
        /// その他の人外の部位。固有。
        InhumanParts: InhumanPart list
        /// 機械の部位。固有。
        MechanicalParts: MechanicalPart list
        /// 化粧とネイル。衣装。
        Makeup: Colored<MakeupKind> list
        /// 固有の小道具。衣装。
        SignatureProps: SignatureProp list
    }
