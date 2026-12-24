/// 全体の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Whole

open BluePrompt.Appearance.Vocabulary

/// 種族。角や獣耳から分かることが多いが、まとめた呼び方があれば書く。
[<Struct>]
type Species =
    | CatGirl
    | DemonGirl
    | DogGirl
    | FoxGirl
    | MouseGirl
    | RabbitGirl
    | RaccoonGirl
    | TigerGirl
    | WeaselGirl
    | WolfGirl
    | DragonGirl
    | Oni

let species: Vocabulary<Species> =
    ofUnion (fun species ->
        match species with
        | CatGirl -> names "cat_girl" [ "catgirl" ]
        | DemonGirl -> names "demon_girl" []
        | DogGirl -> names "dog_girl" []
        | FoxGirl -> names "fox_girl" []
        | MouseGirl -> names "mouse_girl" []
        | RabbitGirl -> names "rabbit_girl" [ "bunny_girl" ]
        | RaccoonGirl -> names "raccoon_girl" [ "tanuki_girl" ]
        | TigerGirl -> names "tiger_girl" []
        | WeaselGirl -> names "weasel_girl" []
        | WolfGirl -> names "wolf_girl" []
        | DragonGirl -> names "dragon_girl" []
        | Oni -> names "oni" [])

/// 体格。腰幅や太ももの太さのような部分の形も、体全体の釣り合いの話としてここに入れる。
[<Struct>]
type Build =
    | Petite
    | Tall
    | MatureFemale
    | Curvy
    | Plump
    | Muscular
    | WideHips
    | ThickThighs
    | OppaiLoli
    | Loli

let build: Vocabulary<Build> =
    ofUnion (fun build ->
        match build with
        | Petite -> names "petite" []
        | Tall -> names "tall" [ "tall_female" ]
        | MatureFemale -> names "mature_female" []
        | Curvy -> names "curvy" []
        | Plump -> names "plump" []
        | Muscular -> names "muscular_female" [ "muscular" ]
        | WideHips -> names "wide_hips" []
        | ThickThighs -> names "thick_thighs" []
        | OppaiLoli -> names "oppai_loli" []
        | Loli -> names "loli" [])

/// 肌の色。普通の肌色なら書かない。
[<Struct>]
type Skin =
    | DarkSkin
    | PaleSkin
    | Tan

let skin: Vocabulary<Skin> =
    ofUnion (fun skin ->
        match skin with
        | DarkSkin -> names "dark_skin" [ "dark-skinned_female" ]
        | PaleSkin -> names "pale_skin" []
        | Tan -> names "tan" [ "tanned" ])

/// 衣装の系統。衣装全体の種類で、個々の衣服は部位の枠に書く。
///
/// 水着とセーラー服とパジャマは、衣服の種類ではなく系統として持つ。
/// `black_swimsuit`のように色や細部が付いていても、言っているのは衣装全体のことなので、
/// 系統が色と細部を持てるようにして、ここで受ける。
/// ビキニやワンピース水着のような具体的な形は、上衣の種類が持つ。
///
/// ハイレグは衣服に付く細部でもあるが、単独で言う時は衣装全体の切れ込みの深さを表すので、
/// 系統の1つとしても持つ。
[<Struct>]
type OutfitStyle =
    | SchoolUniform
    | SailorUniform
    | GymUniform
    | MaidOutfit
    | NunOutfit
    | MikoOutfit
    | BunnyOutfit
    | ChineseClothes
    | JapaneseClothes
    | SwimsuitOutfit
    | PajamasOutfit
    | TourGuide
    | CyclingUniform
    | MilitaryUniform
    | PoliceUniform
    | NinjaOutfit
    | Cheerleader
    | IdolOutfit
    | RevealingClothes
    | HighlegOutfit
    | MagicalGirl
    | RaceQueen
    | WaMaid
    | SantaCostume
    | Nurse
    | MechaMusume
    | Gyaru
    | SummerUniform
    | TacticalSchoolUniform
    | TokiwadaiSchoolUniform
    | SakugawaSchoolUniform
    | MillenniumCheerleaderOutfit

let outfitStyle: Vocabulary<Garment<OutfitStyle>> =
    garment
    <| ofUnion (fun style ->
        match style with
        | SchoolUniform -> names "school_uniform" []
        | SailorUniform -> names "serafuku" [ "sailor_uniform" ]
        | GymUniform -> names "gym_uniform" []
        | MaidOutfit -> names "maid" []
        | NunOutfit -> names "nun" []
        | MikoOutfit -> names "miko" []
        | BunnyOutfit -> names "playboy_bunny" [ "bunnysuit"; "bunny_suit" ]
        | ChineseClothes -> names "chinese_clothes" []
        | JapaneseClothes -> names "japanese_clothes" []
        | SwimsuitOutfit -> names "swimsuit" []
        | PajamasOutfit -> names "pajamas" []
        | TourGuide -> names "tour_guide" []
        | CyclingUniform -> names "cycling_uniform" []
        | MilitaryUniform -> names "military_uniform" []
        | PoliceUniform -> names "police_uniform" [ "policewoman"; "police" ]
        | NinjaOutfit -> names "ninja" []
        | Cheerleader -> names "cheerleader" []
        | IdolOutfit -> names "idol" [ "idol_clothes" ]
        | RevealingClothes -> names "revealing_clothes" []
        | HighlegOutfit -> names "highleg" []
        | MagicalGirl -> names "magical_girl" []
        | RaceQueen -> names "race_queen" []
        | WaMaid -> names "wa_maid" []
        | SantaCostume -> names "santa_costume" []
        | Nurse -> names "nurse" []
        | MechaMusume -> names "mecha_musume" []
        | Gyaru -> names "gyaru" []
        | SummerUniform -> names "summer_uniform" []
        | TacticalSchoolUniform -> names "tactical_school_uniform" []
        | TokiwadaiSchoolUniform -> names "tokiwadai_school_uniform" []
        | SakugawaSchoolUniform -> names "sakugawa_school_uniform" []
        | MillenniumCheerleaderOutfit -> names "millennium_cheerleader_outfit_(blue_archive)" [])

/// 衣装の系統の上位グラフ。
/// 学校ごとの制服と夏服は、danbooruでは`school_uniform`を含意しない。
let outfitStyleHypernymy: Hypernymy<OutfitStyle> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ SchoolUniform, [ SailorUniform ]
                  JapaneseClothes, [ MikoOutfit; WaMaid ]
                  MaidOutfit, [ WaMaid ] ]
          General =
            hypernymGraph
                [ SchoolUniform,
                  [ SummerUniform
                    TacticalSchoolUniform
                    TokiwadaiSchoolUniform
                    SakugawaSchoolUniform ]
                  Cheerleader, [ MillenniumCheerleaderOutfit ] ]
          Ambiguous = unrelated }

/// 重ね着。何の下に何を着ているかという、衣装全体の重なり方。
[<Struct>]
type Layering =
    | BikiniUnderClothes
    | SwimsuitUnderClothes

let layering: Vocabulary<Layering> =
    ofUnion (fun layering ->
        match layering with
        | BikiniUnderClothes -> names "bikini_under_clothes" []
        | SwimsuitUnderClothes -> names "swimsuit_under_clothes" [])

/// 重ね着の上位グラフ。
/// danbooruは`bikini_under_clothes`から`bikini`を含意させるだけで、
/// `swimsuit_under_clothes`へは繋げていない。
let layeringHypernymy: Hypernymy<Layering> =
    hypernymy
        { Danbooru = unrelated
          General = hypernymGraph [ SwimsuitUnderClothes, [ BikiniUnderClothes ] ]
          Ambiguous = unrelated }

/// 全体。体のどこか1箇所に結び付かないもの。
/// 位置に依らないものを先に読ませるために、部位より前に置く。
type Whole =
    {
        /// 種族。固有。
        Species: Species list
        /// 体格。固有。
        Build: Build list
        /// 肌の色。固有。
        Skin: Skin option
        /// 衣装の系統。衣装。
        OutfitStyle: Garment<OutfitStyle> list
        /// 重ね着。衣装。
        Layering: Layering list
    }
