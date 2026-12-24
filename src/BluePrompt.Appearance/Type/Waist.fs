/// 腰の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Waist

open BluePrompt.Appearance.Vocabulary

/// 尾の種類。
[<Struct>]
type TailKind =
    | Tail
    | DemonTail
    | CatTail
    | DogTail
    | FoxTail
    | WolfTail
    | RabbitTail
    | TigerTail
    | MouseTail
    | RaccoonTail
    | MechanicalTail
    | WeaselTail
    | DragonTail
    | FishTail
    | CetaceanTail
    | SharpTail

let tail: Vocabulary<Colored<TailKind>> =
    colored (
        ofUnion (fun kind ->
            match kind with
            | Tail -> names "tail" []
            | DemonTail -> names "demon_tail" []
            | CatTail -> names "cat_tail" []
            | DogTail -> names "dog_tail" []
            | FoxTail -> names "fox_tail" []
            | WolfTail -> names "wolf_tail" []
            | RabbitTail -> names "rabbit_tail" []
            | TigerTail -> names "tiger_tail" []
            | MouseTail -> names "mouse_tail" []
            | RaccoonTail -> names "raccoon_tail" []
            | MechanicalTail -> names "mechanical_tail" []
            | WeaselTail -> names "weasel_tail" []
            | DragonTail -> names "dragon_tail" []
            | FishTail -> names "fish_tail" []
            | CetaceanTail -> names "cetacean_tail" []
            | SharpTail -> names "sharp_tail" [])
    )

/// 尾の種類の上位グラフ。
/// `sharp_tail`は先の尖った尾のことだが、danbooruでは`tail`を含意しない。
let tailHypernymy: Hypernymy<TailKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Tail,
                  [ DemonTail
                    CatTail
                    DogTail
                    FoxTail
                    WolfTail
                    RabbitTail
                    TigerTail
                    MouseTail
                    RaccoonTail
                    MechanicalTail
                    WeaselTail
                    DragonTail
                    FishTail ]
                  FishTail, [ CetaceanTail ] ]
          General = hypernymGraph [ Tail, [ SharpTail ] ]
          Ambiguous = unrelated }

/// 尾の本数。1本なら書かない。
[<Struct>]
type TailCount =
    | TwoTails
    | MultipleTails

let tailCount: Vocabulary<TailCount> =
    ofUnion (fun count ->
        match count with
        | TwoTails -> names "two_tails" []
        | MultipleTails -> names "multiple_tails" [])

/// 尾の本数の上位グラフ。
let tailCountHypernymy: Hypernymy<TailCount> =
    hypernymy
        { Danbooru = hypernymGraph [ MultipleTails, [ TwoTails ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 下衣の種類。下半身を覆う衣服の本体。
[<Struct>]
type BottomKind =
    | Skirt
    | Miniskirt
    | LongSkirt
    | PencilSkirt
    | HakamaSkirt
    | Hakama
    | Shorts
    | ShortShorts
    | BikeShorts
    | Buruma
    | Bloomers
    | Pants
    | YogaPants
    | BikiniBottom
    | Sarong
    | BikiniSkirt
    | ShowgirlSkirt
    | GymShorts

let bottom: Vocabulary<Garment<BottomKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Skirt -> names "skirt" []
            | Miniskirt -> names "miniskirt" [ "mini_skirt" ]
            | LongSkirt -> names "long_skirt" []
            | PencilSkirt -> names "pencil_skirt" []
            | HakamaSkirt -> names "hakama_skirt" []
            | Hakama -> names "hakama" []
            | Shorts -> names "shorts" []
            | ShortShorts -> names "short_shorts" []
            | BikeShorts -> names "bike_shorts" []
            | Buruma -> names "buruma" []
            | Bloomers -> names "bloomers" []
            | Pants -> names "pants" [ "trousers" ]
            | YogaPants -> names "yoga_pants" []
            | BikiniBottom -> names "bikini_bottom" [ "bikini_bottom_only" ]
            | Sarong -> names "sarong" []
            | BikiniSkirt -> names "bikini_skirt" []
            | ShowgirlSkirt -> names "showgirl_skirt" []
            | GymShorts -> names "gym_shorts" [])
    )

/// 下衣の種類の上位グラフ。
/// `bike_shorts`は、danbooruでは`shorts`を含意しない。
let bottomHypernymy: Hypernymy<BottomKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Skirt, [ Miniskirt; LongSkirt; PencilSkirt; HakamaSkirt ]
                  Hakama, [ HakamaSkirt ]
                  Shorts, [ ShortShorts; GymShorts ]
                  Pants, [ YogaPants ] ]
          General = hypernymGraph [ Shorts, [ BikeShorts ] ]
          Ambiguous = unrelated }

/// 腰の小物の種類。着物の帯もここに入れる。
[<Struct>]
type WaistAccessoryKind =
    | Belt
    | RopeBelt
    | Obi
    | Sash
    | WaistBow
    | WaistApron
    | BeltPouch
    | Holster
    | Obijime
    | PelvicCurtain
    | FakeTail

let waistAccessory: Vocabulary<Garment<WaistAccessoryKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Belt -> names "belt" []
            | RopeBelt -> names "rope_belt" []
            | Obi -> names "obi" []
            | Sash -> names "sash" []
            | WaistBow -> names "waist_bow" []
            | WaistApron -> names "waist_apron" []
            | BeltPouch -> names "belt_pouch" []
            | Holster -> names "holster" []
            | Obijime -> names "obijime" []
            | PelvicCurtain -> names "pelvic_curtain" []
            | FakeTail -> names "fake_tail" [])
    )

/// 腰の小物の種類の上位グラフ。
/// `rope_belt`は、danbooruでは`belt`を含意しない。
let waistAccessoryHypernymy: Hypernymy<WaistAccessoryKind> =
    hypernymy
        { Danbooru = hypernymGraph [ Sash, [ Obi ] ]
          General = hypernymGraph [ Belt, [ RopeBelt ] ]
          Ambiguous = unrelated }

/// 腰の露出。
[<Struct>]
type WaistExposure =
    | BareHips
    | HipVent

let waistExposure: Vocabulary<WaistExposure> =
    ofUnion (fun exposure ->
        match exposure with
        | BareHips -> names "bare_hips" []
        | HipVent -> names "hip_vent" [])

/// 腰。
type Waist =
    {
        /// 尾。固有。腰の後ろから生えているので腰に書く。
        Tail: Colored<TailKind> list
        /// 尾の本数。固有。
        TailCount: TailCount option
        /// 下衣。衣装。上衣が一続きの衣服の時は空になる。
        Bottoms: Garment<BottomKind> list
        /// 腰の小物。衣装。
        WaistAccessories: Garment<WaistAccessoryKind> list
        /// 腰の露出。衣装。
        WaistExposure: WaistExposure list
    }
