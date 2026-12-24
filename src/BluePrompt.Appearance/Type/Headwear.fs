/// 頭に身に着けるものの型と語彙。頭の型が使う。
/// 眼鏡と仮面は、顔に着けていれば顔の枠に、頭に上げていれば頭の枠に入るので、ここに置く。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Headwear

open BluePrompt.Appearance.Vocabulary

/// かぶり物の種類。
[<Struct>]
type HeadwearKind =
    | Hat
    | Beret
    | PeakedCap
    | BaseballCap
    | VisorCap
    | GarrisonCap
    | ShakoCap
    | CabbieHat
    | BucketHat
    | SunHat
    | StrawHat
    | WitchHat
    | PoliceHat
    | NurseCap
    | Beanie
    | HardHat
    | Helmet
    | Hood
    | AnimalHood
    | HeadScarf
    | Veil
    | MaidHeaddress
    | Tiara
    | Crown
    | TopHat
    | MiniHat
    | MiniTopHat
    | NewsboyCap
    | MilitaryHat
    | Papakha
    | CombatHelmet
    | AltynHelmet
    | NunHeaddress

let headwear: Vocabulary<Garment<HeadwearKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Hat -> names "hat" [ "headwear" ]
            | Beret -> names "beret" []
            | PeakedCap -> names "peaked_cap" []
            | BaseballCap -> names "baseball_cap" []
            | VisorCap -> names "visor_cap" []
            | GarrisonCap -> names "garrison_cap" []
            | ShakoCap -> names "shako_cap" []
            | CabbieHat -> names "cabbie_hat" []
            | BucketHat -> names "bucket_hat" []
            | SunHat -> names "sun_hat" []
            | StrawHat -> names "straw_hat" []
            | WitchHat -> names "witch_hat" []
            | PoliceHat -> names "police_hat" []
            | NurseCap -> names "nurse_cap" []
            | Beanie -> names "beanie" []
            | HardHat -> names "hard_hat" []
            | Helmet -> names "helmet" []
            | Hood -> names "hood" [ "hood_up" ]
            | AnimalHood -> names "animal_hood" []
            | HeadScarf -> names "head_scarf" [ "headscarf" ]
            | Veil -> names "veil" []
            | MaidHeaddress -> names "maid_headdress" []
            | Tiara -> names "tiara" []
            | Crown -> names "crown" []
            | TopHat -> names "top_hat" []
            | MiniHat -> names "mini_hat" []
            | MiniTopHat -> names "mini_top_hat" []
            | NewsboyCap -> names "newsboy_cap" []
            | MilitaryHat -> names "military_hat" []
            | Papakha -> names "papakha" []
            | CombatHelmet -> names "combat_helmet" []
            | AltynHelmet -> names "altyn_helmet" []
            | NunHeaddress -> names "nun_headdress" [])
    )

/// かぶり物の種類の上位グラフ。
/// `visor_cap`と`cabbie_hat`は、danbooruでは`hat`を含意しない。
let headwearHypernymy: Hypernymy<HeadwearKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Hat,
                  [ Beret
                    PeakedCap
                    BaseballCap
                    GarrisonCap
                    ShakoCap
                    BucketHat
                    SunHat
                    StrawHat
                    WitchHat
                    PoliceHat
                    NurseCap
                    Beanie
                    TopHat
                    MiniHat
                    NewsboyCap
                    MilitaryHat
                    Papakha ]
                  TopHat, [ MiniTopHat ]
                  MiniHat, [ MiniTopHat ]
                  Helmet, [ HardHat; CombatHelmet ]
                  CombatHelmet, [ AltynHelmet ]
                  Hood, [ AnimalHood ] ]
          General = hypernymGraph [ Hat, [ VisorCap; CabbieHat ] ]
          Ambiguous = unrelated }

/// かぶり物に付いている飾りの種類。
[<Struct>]
type HatOrnamentKind =
    | HatOrnament
    | StarHatOrnament
    | HatFlower
    | HatRibbon
    | HatBow
    | HatFeather

let hatOrnament: Vocabulary<Garment<HatOrnamentKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | HatOrnament -> names "hat_ornament" []
            | StarHatOrnament -> names "star_hat_ornament" []
            | HatFlower -> names "hat_flower" []
            | HatRibbon -> names "hat_ribbon" []
            | HatBow -> names "hat_bow" []
            | HatFeather -> names "hat_feather" [])
    )

/// かぶり物の飾りの種類の上位グラフ。
/// 花やリボンは、danbooruでは`hat_ornament`を含意しない別の種類として扱われている。
let hatOrnamentHypernymy: Hypernymy<HatOrnamentKind> =
    hypernymy
        { Danbooru = hypernymGraph [ HatOrnament, [ StarHatOrnament ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 髪飾りの種類。
[<Struct>]
type HairOrnamentKind =
    | HairOrnament
    | Hairclip
    | Hairpin
    | Hairband
    | HairRibbon
    | HairBow
    | HairFlower
    | HairScrunchie
    | HairBobbles
    | HairTubes
    | HairBell
    | Kanzashi
    | CrossHairOrnament
    | StarHairOrnament
    | ButterflyHairOrnament
    | HeartHairOrnament
    | SnowflakeHairOrnament
    | CrescentHairOrnament
    | WingHairOrnament
    | RabbitHairOrnament
    | FoxHairOrnament
    | PillHairOrnament
    | BandaidHairOrnament
    | BunCover
    | RibbonInBraid

/// 花とリボンと蝶結びは、danbooruでは`hair_flower, white_flower`のように、
/// 髪飾りであることと色を別のタグで書く。
/// この枠の中では髪飾りだと分かっているので、色を付けた側の語も別の表記として読む。
let hairOrnament: Vocabulary<Garment<HairOrnamentKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | HairOrnament -> names "hair_ornament" []
            | Hairclip -> names "hairclip" [ "hair_clip" ]
            | Hairpin -> names "hairpin" [ "hair_pin" ]
            | Hairband -> names "hairband" [ "headband" ]
            | HairRibbon -> names "hair_ribbon" []
            | HairBow -> names "hair_bow" []
            | HairFlower -> names "hair_flower" [ "flower" ]
            | HairScrunchie -> names "hair_scrunchie" [ "scrunchie" ]
            | HairBobbles -> names "hair_bobbles" []
            | HairTubes -> names "hair_tubes" []
            | HairBell -> names "hair_bell" [ "bell"; "jingle_bell" ]
            | Kanzashi -> names "kanzashi" []
            | CrossHairOrnament -> names "cross_hair_ornament" []
            | StarHairOrnament -> names "star_hair_ornament" []
            | ButterflyHairOrnament -> names "butterfly_hair_ornament" []
            | HeartHairOrnament -> names "heart_hair_ornament" []
            | SnowflakeHairOrnament -> names "snowflake_hair_ornament" []
            | CrescentHairOrnament -> names "crescent_hair_ornament" []
            | WingHairOrnament -> names "wing_hair_ornament" []
            | RabbitHairOrnament -> names "rabbit_hair_ornament" []
            | FoxHairOrnament -> names "fox_hair_ornament" []
            | PillHairOrnament -> names "pill_hair_ornament" []
            | BandaidHairOrnament -> names "bandaid_hair_ornament" []
            | BunCover -> names "bun_cover" []
            | RibbonInBraid -> names "ribbon_in_braid" [])
    )

/// 髪飾りの種類の上位グラフ。
/// カチューシャとリボンと蝶結びは、danbooruでは`hair_ornament`を含意しない別の種類として扱われていて、
/// `hair_ornament`が一緒に観測されても、別の飾りを指していることがあるので辺にしない。
/// `hairpin`と`hair_tubes`と`fox_hair_ornament`は、髪飾りの一種だが含意が無いので一般グラフで補う。
let hairOrnamentHypernymy: Hypernymy<HairOrnamentKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ HairOrnament,
                  [ Hairclip
                    HairFlower
                    HairScrunchie
                    HairBobbles
                    HairBell
                    Kanzashi
                    CrossHairOrnament
                    StarHairOrnament
                    ButterflyHairOrnament
                    HeartHairOrnament
                    SnowflakeHairOrnament
                    CrescentHairOrnament
                    WingHairOrnament
                    RabbitHairOrnament
                    PillHairOrnament
                    BandaidHairOrnament ]
                  HairRibbon, [ RibbonInBraid ] ]
          General = hypernymGraph [ HairOrnament, [ Hairpin; HairTubes; FoxHairOrnament ] ]
          Ambiguous = unrelated }

/// 眼鏡と仮面の種類。眼鏡の色は縁の色を表す。
/// 顔に着けていれば顔の装着物に、頭に上げていれば頭の枠に入れるので、頭の枠より前に置く。
[<Struct>]
type FaceWearKind =
    | Glasses
    | SemiRimlessGlasses
    | RoundGlasses
    | Sunglasses
    | Goggles
    | SkiGoggles
    | Monocle
    | Eyepatch
    | Mask
    | MouthMask
    | FoxMask
    | TintedEyewear
    | UnderRimEyewear
    | TeardropFramedGlasses
    | HeadMountedDisplay

/// danbooruは眼鏡の縁の色を`black-framed_eyewear`と書くので、
/// 色を剥がした残りの`framed_eyewear`を眼鏡の別の表記として読む。
/// 頭に上げたものは`ski_goggles_on_head`のように、着方を後ろへ付けた表記になる。
let faceWear: Vocabulary<Garment<FaceWearKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Glasses -> names "glasses" [ "framed_eyewear"; "eyewear" ]
            | SemiRimlessGlasses -> names "semi-rimless_eyewear" [ "semi-rimless_glasses" ]
            | RoundGlasses -> names "round_eyewear" [ "round_glasses" ]
            | Sunglasses -> names "sunglasses" []
            | Goggles -> names "goggles" []
            | SkiGoggles -> names "ski_goggles" []
            | Monocle -> names "monocle" []
            | Eyepatch -> names "eyepatch" []
            | Mask -> names "mask" []
            | MouthMask -> names "mouth_mask" []
            | FoxMask -> names "fox_mask" []
            | TintedEyewear -> names "tinted_eyewear" []
            | UnderRimEyewear -> names "under-rim_eyewear" []
            | TeardropFramedGlasses -> names "teardrop-framed_glasses" []
            | HeadMountedDisplay -> names "head-mounted_display" [])
    )

/// 眼鏡と仮面の種類の上位グラフ。
/// Glassesは`eyewear_on_head`や`black-framed_eyewear`の`eyewear`も読むので、
/// 種類を言わない眼鏡の値を兼ねている。
/// danbooruは眼鏡の種類のタグから`glasses`を含意させていないので、
/// 眼鏡とゴーグルの種類は全て、一般グラフでGlassesの下へ置く。
/// `eyewear_on_head, sunglasses`のように、
/// 頭に上げていることと眼鏡の種類が別々のタグとして観測された時に、1つの値へ寄せられる。
let faceWearHypernymy: Hypernymy<FaceWearKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ SemiRimlessGlasses, [ UnderRimEyewear ]
                  Goggles, [ SkiGoggles ]
                  Mask, [ MouthMask; FoxMask ] ]
          General =
            hypernymGraph
                [ Glasses,
                  [ SemiRimlessGlasses
                    RoundGlasses
                    Sunglasses
                    Goggles
                    TintedEyewear
                    TeardropFramedGlasses ] ]
          Ambiguous = unrelated }

/// 頭の装着物。かぶり物でも髪飾りでも眼鏡でもない、頭に着けるもの。
/// 付け耳もここに入れる。
/// 獣耳の付いたヘッドホンは種類を分けずに、ヘッドホンへ細部のAnimalEarかCatEarを付けて表す。
/// 種類としても持つと、`animal_ear_headphones`が2つの値の表記になってしまう。
[<Struct>]
type HeadGear =
    | Headphones
    | Headset
    | FakeAnimalEars
    | MechanicalHeadgear
    | EarTag
    | Earmuffs
    | FakeAntlers
    | FloatingHeadgear

let headGear: Vocabulary<Garment<HeadGear>> =
    garment
    <| ofUnion (fun gear ->
        match gear with
        | Headphones -> names "headphones" []
        | Headset -> names "headset" []
        | FakeAnimalEars -> names "fake_animal_ears" []
        | MechanicalHeadgear -> names "headgear" []
        | EarTag -> names "ear_tag" []
        | Earmuffs -> names "earmuffs" []
        | FakeAntlers -> names "fake_antlers" []
        | FloatingHeadgear -> names "floating_headgear" [])

/// 頭の装着物の上位グラフ。
let headGearHypernymy: Hypernymy<HeadGear> =
    hypernymy
        { Danbooru = hypernymGraph [ MechanicalHeadgear, [ FloatingHeadgear ] ]
          General = unrelated
          Ambiguous = unrelated }
