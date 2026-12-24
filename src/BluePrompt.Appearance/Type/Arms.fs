/// 腕の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Arms

open BluePrompt.Appearance.Vocabulary

/// 袖。上衣の一部だが、腕の位置にあるので腕の枠に入れる。
[<Struct>]
type SleeveKind =
    | PlainSleeves
    | LongSleeves
    | ShortSleeves
    | NoSleeves
    | WideSleeves
    | PuffyShortSleeves
    | PuffyLongSleeves
    | JulietSleeves
    | RaglanSleeves
    | DetachedSleeves
    | SleevesPastWrists
    | SleevesPastFingers
    | SleevesRolledUp
    | PuffySleeves

let sleeves: Vocabulary<Garment<SleeveKind>> =
    garment
    <| ofUnion (fun sleeves ->
        match sleeves with
        | PlainSleeves -> names "sleeves" []
        | LongSleeves -> names "long_sleeves" []
        | ShortSleeves -> names "short_sleeves" []
        | NoSleeves -> names "sleeveless" []
        | WideSleeves -> names "wide_sleeves" []
        | PuffyShortSleeves -> names "puffy_short_sleeves" []
        | PuffyLongSleeves -> names "puffy_long_sleeves" []
        | JulietSleeves -> names "juliet_sleeves" []
        | RaglanSleeves -> names "raglan_sleeves" []
        | DetachedSleeves -> names "detached_sleeves" []
        | SleevesPastWrists -> names "sleeves_past_wrists" []
        | SleevesPastFingers -> names "sleeves_past_fingers" []
        | SleevesRolledUp -> names "sleeves_rolled_up" []
        | PuffySleeves -> names "puffy_sleeves" [])

/// 袖の上位グラフ。
/// danbooruは`sleeves_past_wrists`を手の途中までの袖、`sleeves_past_fingers`を手を全て覆う袖と定めていて、
/// 定義の上では両立しないが、長い方から短い方への含意がある。
/// 髪の長さと同じく、どちらが正しいのかを頻度で分けるので、曖昧グラフへ置く。
/// `sleeves_past_wrists`は、danbooruでは`long_sleeves`を含意しない。
let sleevesHypernymy: Hypernymy<SleeveKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ LongSleeves, [ PuffyLongSleeves; JulietSleeves ]
                  ShortSleeves, [ PuffyShortSleeves ]
                  PuffySleeves, [ PuffyShortSleeves; PuffyLongSleeves; JulietSleeves ] ]
          General = hypernymGraph [ LongSleeves, [ SleevesPastWrists ] ]
          Ambiguous = hypernymGraph [ SleevesPastWrists, [ SleevesPastFingers ] ] }

/// 腕の装身具の種類。上腕から手首への順。
[<Struct>]
type ArmAccessoryKind =
    | Armband
    | Armlet
    | ArmWarmers
    | WristCuffs
    | Wristband
    | Bracelet
    | Wristwatch
    | WristScrunchie
    | Cuffs

let armAccessory: Vocabulary<Garment<ArmAccessoryKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Armband -> names "armband" []
            | Armlet -> names "armlet" []
            | ArmWarmers -> names "arm_warmers" []
            | WristCuffs -> names "wrist_cuffs" []
            | Wristband -> names "wristband" []
            | Bracelet -> names "bracelet" []
            | Wristwatch -> names "wristwatch" [ "watch" ]
            | WristScrunchie -> names "wrist_scrunchie" []
            | Cuffs -> names "cuffs" [])
    )

/// 手袋の種類。
[<Struct>]
type GloveKind =
    | Gloves
    | ElbowGloves
    | FingerlessGloves
    | HalfGloves
    | SingleGlove
    | BridalGauntlets
    | AsymmetricalGloves
    | Mittens
    | SingleElbowGlove
    | UnderElbowGloves

let gloves: Vocabulary<Garment<GloveKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Gloves -> names "gloves" []
            | ElbowGloves -> names "elbow_gloves" []
            | FingerlessGloves -> names "fingerless_gloves" []
            | HalfGloves -> names "half_gloves" []
            | SingleGlove -> names "single_glove" []
            | BridalGauntlets -> names "bridal_gauntlets" []
            | AsymmetricalGloves -> names "asymmetrical_gloves" []
            | Mittens -> names "mittens" []
            | SingleElbowGlove -> names "single_elbow_glove" []
            | UnderElbowGloves -> names "under-elbow_gloves" [])
    )

/// 手袋の種類の上位グラフ。
let glovesHypernymy: Hypernymy<GloveKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Gloves,
                  [ ElbowGloves
                    FingerlessGloves
                    HalfGloves
                    SingleGlove
                    AsymmetricalGloves
                    UnderElbowGloves ]
                  ElbowGloves, [ SingleElbowGlove ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 腕の露出。
[<Struct>]
type ArmExposure =
    | BareArms
    | Armpits

let armExposure: Vocabulary<ArmExposure> =
    ofUnion (fun exposure ->
        match exposure with
        | BareArms -> names "bare_arms" []
        | Armpits -> names "armpits" [])

/// 腕。
/// 肩から腰の高さまで伸びているので、付け根の肩と胸と背中を読み終えた後、腹より先に置く。
type Arms =
    {
        /// 袖。衣装。
        Sleeves: Garment<SleeveKind> list
        /// 腕の装身具。衣装。
        ArmAccessories: Garment<ArmAccessoryKind> list
        /// 手袋。衣装。
        Gloves: Garment<GloveKind> list
        /// 腕の露出。衣装。
        ArmExposure: ArmExposure list
    }
