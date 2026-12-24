/// 胸の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Chest

open BluePrompt.Appearance.Vocabulary

/// 胸の大きさ。小さい方から大きい方への順。
[<Struct>]
type BreastSize =
    | FlatChest
    | SmallBreasts
    | MediumBreasts
    | LargeBreasts
    | HugeBreasts

let breastSize: Vocabulary<BreastSize> =
    ofUnion (fun size ->
        match size with
        | FlatChest -> names "flat_chest" []
        | SmallBreasts -> names "small_breasts" []
        | MediumBreasts -> names "medium_breasts" []
        | LargeBreasts -> names "large_breasts" []
        | HugeBreasts -> names "huge_breasts" [])

/// 上衣の種類。上半身を覆う衣服の本体。
/// ワンピース、着物、レオタード、ワンピース水着のような一続きの衣服もここに入れる。
[<Struct>]
type TopKind =
    | Shirt
    | TShirt
    | GymShirt
    | Blouse
    | CropTop
    | TankTop
    | Camisole
    | Sweater
    | Cardigan
    | Vest
    | Hoodie
    | Jacket
    | TrackJacket
    | Blazer
    | Sukajan
    | Coat
    | LabCoat
    | Haori
    | Capelet
    | Cape
    | Apron
    | MaidApron
    | Dress
    | Qipao
    | PinaforeDress
    | Sundress
    | Kimono
    | Yukata
    | Habit
    | Leotard
    | Bodysuit
    | Bikini
    | OnePieceSwimsuit
    | CasualOnePieceSwimsuit
    | SchoolSwimsuit
    | CompetitionSwimsuit
    | AbydosHighSchoolSwimsuit
    | RashGuard
    | Bra
    | SportsBra
    | SweaterVest
    | Shrug
    | Shawl
    | Bandeau
    | Robe
    | Jersey
    | BikeJersey
    | BaseballJersey
    | HawaiianShirt
    | BulletproofVest
    | Onesie
    | DressSwimsuit

let top: Vocabulary<Garment<TopKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Shirt -> names "shirt" []
            | TShirt -> names "t-shirt" [ "tshirt" ]
            | GymShirt -> names "gym_shirt" []
            | Blouse -> names "blouse" []
            | CropTop -> names "crop_top" []
            | TankTop -> names "tank_top" []
            | Camisole -> names "camisole" []
            | Sweater -> names "sweater" []
            | Cardigan -> names "cardigan" []
            | Vest -> names "vest" []
            | Hoodie -> names "hoodie" []
            | Jacket -> names "jacket" []
            | TrackJacket -> names "track_jacket" []
            | Blazer -> names "blazer" []
            | Sukajan -> names "sukajan" []
            | Coat -> names "coat" []
            | LabCoat -> names "lab_coat" [ "labcoat" ]
            | Haori -> names "haori" []
            | Capelet -> names "capelet" []
            | Cape -> names "cape" []
            | Apron -> names "apron" []
            | MaidApron -> names "maid_apron" []
            | Dress -> names "dress" []
            | Qipao -> names "qipao" [ "china_dress" ]
            | PinaforeDress -> names "pinafore_dress" []
            | Sundress -> names "sundress" []
            | Kimono -> names "kimono" []
            | Yukata -> names "yukata" [ "bath_yukata" ]
            | Habit -> names "habit" []
            | Leotard -> names "leotard" []
            | Bodysuit -> names "bodysuit" []
            // 種類を言わない`top`をビキニとして読むのは、観測に基づく読み替え。
            // 今のスナップショットで頻度0.2以上の`top`は`front-tie_top`と`o-ring_top`だけで、
            // どれも服の間からビキニの上を見せている水着の衣装に付いている。
            // 水着ではない汎用の上衣の`white_top`のようなタグが現れたら、この読み替えを見直す。
            | Bikini -> names "bikini" [ "bikini_top"; "top" ]
            | OnePieceSwimsuit -> names "one-piece_swimsuit" []
            | CasualOnePieceSwimsuit -> names "casual_one-piece_swimsuit" []
            | SchoolSwimsuit -> names "school_swimsuit" [ "old_school_swimsuit" ]
            | CompetitionSwimsuit -> names "competition_swimsuit" []
            | AbydosHighSchoolSwimsuit -> names "abydos_high_school_swimsuit" []
            | RashGuard -> names "rash_guard" []
            | Bra -> names "bra" []
            | SportsBra -> names "sports_bra" []
            | SweaterVest -> names "sweater_vest" []
            | Shrug -> names "shrug_(clothing)" [ "shrug" ]
            | Shawl -> names "shawl" []
            | Bandeau -> names "bandeau" []
            | Robe -> names "robe" []
            | Jersey -> names "jersey" []
            | BikeJersey -> names "bike_jersey" []
            | BaseballJersey -> names "baseball_jersey" []
            | HawaiianShirt -> names "hawaiian_shirt" []
            | BulletproofVest -> names "bulletproof_vest" []
            | Onesie -> names "onesie" []
            | DressSwimsuit -> names "dress_swimsuit" [])
    )

/// 上衣の種類の上位グラフ。
/// danbooruは`school_swimsuit`から`swimsuit`を含意させるだけで、`one-piece_swimsuit`へは繋げていない。
/// `abydos_high_school_swimsuit`は、danbooruのwikiがワンピース水着だと説明している。
let topHypernymy: Hypernymy<TopKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Shirt, [ TShirt; GymShirt; Blouse; HawaiianShirt ]
                  Jacket, [ TrackJacket; Blazer; Sukajan ]
                  Apron, [ MaidApron ]
                  Dress, [ Qipao; PinaforeDress; Sundress ]
                  Kimono, [ Yukata ]
                  OnePieceSwimsuit, [ CasualOnePieceSwimsuit; CompetitionSwimsuit ]
                  Jersey, [ BaseballJersey ] ]
          General =
            hypernymGraph
                [ Coat, [ LabCoat ]
                  OnePieceSwimsuit, [ SchoolSwimsuit; AbydosHighSchoolSwimsuit ]
                  Bra, [ SportsBra ]
                  Vest, [ SweaterVest ]
                  Jersey, [ BikeJersey ] ]
          Ambiguous = unrelated }

/// 胸の小物の種類。
[<Struct>]
type ChestAccessoryKind =
    | Brooch
    | Badge
    | IdCard
    | NameTag
    | Lanyard
    | ChestHarness
    | ChestBow
    | ChestRibbon
    | Tassel

let chestAccessory: Vocabulary<Garment<ChestAccessoryKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Brooch -> names "brooch" []
            | Badge -> names "badge" []
            | IdCard -> names "id_card" []
            | NameTag -> names "name_tag" []
            | Lanyard -> names "lanyard" []
            | ChestHarness -> names "chest_harness" []
            | ChestBow -> names "chest_bow" []
            | ChestRibbon -> names "chest_ribbon" []
            | Tassel -> names "tassel" [])
    )

/// 胸の露出。
[<Struct>]
type ChestExposure =
    | Collarbone
    | Cleavage
    | CleavageCutout
    | PlungingNeckline
    | CenterOpening
    | BreastCurtain
    | ButtonGap
    | SeeThroughCleavage
    | Sideboob
    | Underboob
    | LowNeckline
    | FullCleavage

let chestExposure: Vocabulary<ChestExposure> =
    ofUnion (fun exposure ->
        match exposure with
        | Collarbone -> names "collarbone" []
        | Cleavage -> names "cleavage" []
        | CleavageCutout -> names "cleavage_cutout" []
        | PlungingNeckline -> names "plunging_neckline" []
        | CenterOpening -> names "center_opening" []
        | BreastCurtain -> names "breast_curtain" []
        | ButtonGap -> names "button_gap" []
        | SeeThroughCleavage -> names "see-through_cleavage" []
        | Sideboob -> names "sideboob" []
        | Underboob -> names "underboob" []
        | LowNeckline -> names "low_neckline" []
        | FullCleavage -> names "full_cleavage" [])

/// 胸の露出の上位グラフ。
let chestExposureHypernymy: Hypernymy<ChestExposure> =
    hypernymy
        { Danbooru = hypernymGraph [ Cleavage, [ FullCleavage ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 胸。体の前側の、肩より下で腹より上の部分。
type Chest =
    {
        /// 胸の大きさ。固有。
        BreastSize: BreastSize option
        /// 上衣。衣装。重ね着は内側から外側へ並べる。
        Tops: Garment<TopKind> list
        /// 胸の小物。衣装。
        ChestAccessories: Garment<ChestAccessoryKind> list
        /// 胸の露出。衣装。
        ChestExposure: ChestExposure list
    }
