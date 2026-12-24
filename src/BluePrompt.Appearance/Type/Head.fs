/// 頭の型と語彙。
/// 髪の値の型はHairに、頭に身に着けるものの型はHeadwearに分けている。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Head

open BluePrompt.Appearance.Vocabulary

/// ヘイローの形。
[<Struct>]
type HaloKind =
    | Halo
    | MechanicalHalo
    | WingedHalo
    | RectangularHalo
    | StarHalo
    | CrossHalo
    | SnowflakeHalo
    | MeltingHalo
    | LiquidHalo
    | BloodHalo
    | MulticoloredHalo
    | TwoToneHalo

let halo: Vocabulary<Colored<HaloKind>> =
    colored (
        ofUnion (fun kind ->
            match kind with
            | Halo -> names "halo" []
            | MechanicalHalo -> names "mechanical_halo" []
            | WingedHalo -> names "winged_halo" []
            | RectangularHalo -> names "rectangular_halo" []
            | StarHalo -> names "star_halo" []
            | CrossHalo -> names "cross_halo" []
            | SnowflakeHalo -> names "snowflake_halo" []
            | MeltingHalo -> names "melting_halo" []
            | LiquidHalo -> names "liquid_halo" []
            | BloodHalo -> names "blood_halo" []
            | MulticoloredHalo -> names "multicolored_halo" []
            | TwoToneHalo -> names "two-tone_halo" [])
    )

/// ヘイローの形の上位グラフ。
/// `snowflake_halo`だけは、danbooruで`halo`を含意しない。
let haloHypernymy: Hypernymy<HaloKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Halo,
                  [ MechanicalHalo
                    WingedHalo
                    RectangularHalo
                    StarHalo
                    CrossHalo
                    MeltingHalo
                    LiquidHalo
                    MulticoloredHalo ]
                  LiquidHalo, [ BloodHalo ]
                  MulticoloredHalo, [ TwoToneHalo ] ]
          General = hypernymGraph [ Halo, [ SnowflakeHalo ] ]
          Ambiguous = unrelated }

/// 耳の種類。人の耳なら書かない。
/// 付け耳は体ではないので頭の装着物に入れる。
[<Struct>]
type Ears =
    | AnimalEars
    | CatEars
    | DogEars
    | FoxEars
    | WolfEars
    | RabbitEars
    | TigerEars
    | MouseEars
    | RaccoonEars
    | PointyEars
    | WeaselEars
    | LopRabbitEars

let ears: Vocabulary<Ears> =
    ofUnion (fun ears ->
        match ears with
        | AnimalEars -> names "animal_ears" []
        | CatEars -> names "cat_ears" []
        | DogEars -> names "dog_ears" []
        | FoxEars -> names "fox_ears" []
        | WolfEars -> names "wolf_ears" []
        | RabbitEars -> names "rabbit_ears" [ "bunny_ears" ]
        | TigerEars -> names "tiger_ears" []
        | MouseEars -> names "mouse_ears" []
        | RaccoonEars -> names "raccoon_ears" []
        | PointyEars -> names "pointy_ears" []
        | WeaselEars -> names "weasel_ears" []
        | LopRabbitEars -> names "lop_rabbit_ears" [])

/// 耳の種類の上位グラフ。
/// `pointy_ears`は獣耳ではないので、辺を持たない。
let earsHypernymy: Hypernymy<Ears> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ AnimalEars,
                  [ CatEars
                    DogEars
                    FoxEars
                    WolfEars
                    RabbitEars
                    TigerEars
                    MouseEars
                    RaccoonEars
                    WeaselEars ]
                  RabbitEars, [ LopRabbitEars ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 耳の種類とは別に付く、耳の特徴。
[<Struct>]
type EarTrait =
    | AnimalEarFluff
    | ExtraEars
    | FloppyEars
    | ColoredInnerAnimalEars

let earTrait: Vocabulary<EarTrait> =
    ofUnion (fun earTrait ->
        match earTrait with
        | AnimalEarFluff -> names "animal_ear_fluff" []
        | ExtraEars -> names "extra_ears" []
        | FloppyEars -> names "floppy_ears" []
        | ColoredInnerAnimalEars -> names "colored_inner_animal_ears" [])

/// 角の種類。
[<Struct>]
type HornKind =
    | Horns
    | DemonHorns
    | DragonHorns
    | CurledHorns
    | SingleHorn
    | CurvedHorns
    | SkinCoveredHorns
    | BrokenHorn
    | MultipleHorns
    | MulticoloredHorns
    | TwoToneHorns
    | GradientHorns

let horns: Vocabulary<Colored<HornKind>> =
    colored (
        ofUnion (fun kind ->
            match kind with
            | Horns -> names "horns" []
            | DemonHorns -> names "demon_horns" []
            | DragonHorns -> names "dragon_horns" []
            | CurledHorns -> names "curled_horns" []
            | SingleHorn -> names "single_horn" []
            | CurvedHorns -> names "curved_horns" []
            | SkinCoveredHorns -> names "skin-covered_horns" []
            | BrokenHorn -> names "broken_horn" []
            | MultipleHorns -> names "multiple_horns" []
            | MulticoloredHorns -> names "multicolored_horns" []
            | TwoToneHorns -> names "two-tone_horns" []
            | GradientHorns -> names "gradient_horns" [])
    )

/// 角の種類の上位グラフ。
/// `curved_horns`だけは、danbooruで`horns`を含意しない。
let hornsHypernymy: Hypernymy<HornKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Horns,
                  [ DemonHorns
                    DragonHorns
                    CurledHorns
                    SingleHorn
                    SkinCoveredHorns
                    BrokenHorn
                    MultipleHorns
                    MulticoloredHorns ]
                  MulticoloredHorns, [ TwoToneHorns; GradientHorns ] ]
          General = hypernymGraph [ Horns, [ CurvedHorns ] ]
          Ambiguous = unrelated }

/// 頭。
/// 髪は全体にかかる色と長さと質を先に、アホ毛や前髪のような部分を後に書く。
type Head =
    {
        /// ヘイロー。固有。頭より上に浮かんでいるので先頭に置く。
        Halo: Colored<HaloKind> list
        /// 髪色。固有。語彙はhairColor。2色以上の髪は色を並べ、入り方を髪の配色に書く。
        HairColor: Color list
        /// 髪の配色。固有。
        HairColoring: HairColoring list
        /// 髪の長さ。固有。
        HairLength: HairLength option
        /// 髪質。固有。
        HairTexture: HairTexture list
        /// 髪型。固有。
        Hairstyle: Hairstyle list
        /// アホ毛。固有。
        Ahoge: Ahoge option
        /// 前髪。固有。
        Bangs: Bangs list
        /// 横髪。固有。
        Sidelocks: Sidelocks option
        /// 耳。固有。
        Ears: Ears list
        /// 耳の特徴。固有。
        EarTraits: EarTrait list
        /// 角。固有。
        Horns: Colored<HornKind> list
        /// かぶり物。衣装。
        Headwear: Garment<HeadwearKind> list
        /// かぶり物の飾り。衣装。
        HatOrnaments: Garment<HatOrnamentKind> list
        /// 髪飾り。衣装。
        HairOrnaments: Garment<HairOrnamentKind> list
        /// 頭の装着物。衣装。
        HeadGear: Garment<HeadGear> list
        /// 付け耳の動物の種類。衣装。語彙はears。
        /// 付け耳であることは頭の装着物のFakeAnimalEarsが表し、ここには何の耳なのかだけを書く。
        /// 体の耳の枠と分けてあるので、付け耳が固有の耳として読まれることは無い。
        FakeEars: Ears list
        /// 頭に上げた眼鏡やゴーグル。衣装。着方にOnHeadを持たせる。
        EyewearOnHead: Garment<FaceWearKind> list
    }
