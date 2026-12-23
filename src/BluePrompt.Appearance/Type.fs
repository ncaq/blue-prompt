/// 見た目の型。
/// 1人のキャラクターの1つの姿を、頭から足へ読む順の枠として持つ。
/// 姿は立ち絵に限らず、外部コラボの衣装のように立ち絵を持たないものも同じ型で書ける。
///
/// 型そのものが記入のテンプレートで、
/// 部位のレコードの並びと、その中のフィールドの並びが、そのまま書く順になる。
///
/// 枠に入る値は全て属性ごとの型で、文字列のまま持つ枠は無い。
/// 型のすぐ後ろに同じ名前の語彙を置いて、値ごとの正規の表記を1つに定める。
/// 表記はdanbooruのタグを土台にするが、このリポジトリの中で閉じた語彙なので、
/// `white_collared_shirt`のように色と細部と種類を繋げた、danbooruには無い表記も正規の表記になる。
/// danbooruの`white_shirt, collared_shirt`のような書き方は、入力の別の表記として読める。
///
/// 値の間に上位と下位の関係がある語彙には、語彙の後ろに上位グラフの組を置く。
/// `double_bun`があれば`hair_bun`は言い直しでしかない、という関係を先に持っておいて、
/// 読み取りが一緒に観測された上位の値を下位の値へ寄せるのに使う。
/// 枠をまたぐ関係は持たない。
/// 上衣の`bikini`と衣装の系統の`swimsuit`のように、枠が違えば答えている問いも違うので、両方を残す。
/// danbooru由来のグラフと曖昧グラフの辺は、
/// 2026-12-24にdanbooruの一般タグの有効な含意を全て取って、過不足が無いことを確かめたもの。
/// 語彙へケースを足す時は、そのタグの含意をdanbooruのタグのwikiか、
/// `https://danbooru.donmai.us/tag_implications?search[antecedent_name]=<タグ>`で確かめて、
/// 当てはまるグラフへ辺を足す。
///
/// 部位の中は体を先に、身に着けるものを後に並べる。
/// 体の値は衣装を替えても変わらない「固有」で、身に着けるものは衣装ごとに変わる「衣装」になる。
/// 固有が部位ごとに前半へまとまるので、衣装違いでは各部位の後半だけが変わる。
/// ただし区分は既定の扱いで、髪型のように衣装で変わる固有もあるため、
/// 同じ値でも姿ごとに毎回書いて、1つの値だけで完結させる。
///
/// 値の無い枠は空のリストかNoneにする。
/// 書いていないことは「無い」か「普通」を表す。
/// 胸の大きさがNoneなら普通で、角が空なら角は無い。
/// 写っていない部位も空にする。
///
/// 表情、視線、姿勢、背景は画像ごとに変わるもので、見た目ではないので持たない。
module BluePrompt.Appearance.Type

open BluePrompt.Appearance.Vocabulary

/// 色。髪、瞳、ヘイロー、衣服のどれにも同じ色の型を使う。
[<Struct>]
type Color =
    | Black
    | White
    | Grey
    | Brown
    | LightBrown
    | Red
    | Orange
    | Yellow
    | Green
    | Aqua
    | Blue
    | LightBlue
    | Purple
    | Pink

let private colorNames (color: Color) : Names =
    match color with
    | Black -> names "black" []
    | White -> names "white" []
    | Grey -> names "grey" [ "gray"; "silver" ]
    | Brown -> names "brown" []
    | LightBrown -> names "light_brown" []
    | Red -> names "red" []
    | Orange -> names "orange" []
    | Yellow -> names "yellow" []
    | Green -> names "green" []
    | Aqua -> names "aqua" []
    | Blue -> names "blue" []
    | LightBlue -> names "light_blue" []
    | Purple -> names "purple" []
    | Pink -> names "pink" []

/// 色だけの語彙。他の語の前へ付ける時の表記になる。
let color: Vocabulary<Color> = ofUnion colorNames

/// 髪色の語彙。`black_hair`
/// 黄色の髪だけは`blonde_hair`が正規の表記になる。
let hairColor: Vocabulary<Color> =
    ofUnion (fun color ->
        match color with
        | Yellow -> names "blonde_hair" [ "yellow_hair" ]
        | other -> withSuffix "_hair" (colorNames other))

/// 瞳の色の語彙。`blue_eyes`
let eyeColor: Vocabulary<Color> = ofUnion (colorNames >> withSuffix "_eyes")

/// 色を持てるもの。ヘイローや首元の小物のように、種類と色の組で決まる値。
/// 正規の表記は色を前へ付けた`blue_necktie`の形になる。
type Colored<'T> = { Kind: 'T; Color: Color option }

/// 種類の語彙から、色を持てるものの語彙を作る。
/// 種類だけの表記と、色を前へ付けた表記の両方を読む。
let colored (kind: Vocabulary<'T>) : Vocabulary<Colored<'T>> =
    { Render =
        fun value ->
            match value.Color with
            | Some tint -> color.Render tint + separator + kind.Render value.Kind
            | None -> kind.Render value.Kind
      TryParse =
        fun text ->
            match kind.TryParse text with
            | Some parsed -> Some { Kind = parsed; Color = None }
            | None ->
                splitPrefix color text
                |> Option.bind (fun (tint, rest) ->
                    kind.TryParse rest
                    |> Option.map (fun parsed -> { Kind = parsed; Color = Some tint })) }

/// 同じ種類の値を1つに畳む。並びは最初に現れた順を保つ。
/// danbooruの`halo, blue_halo`のように、種類だけのタグと色を付けたタグを併記した入力を、
/// 色を持った1つの値にする。
/// 色が食い違う時は先に現れた色を残す。
let mergeColored (values: Colored<'T> list) : Colored<'T> list =
    values
    |> List.groupBy _.Kind
    |> List.map (fun (kind, group) ->
        { Kind = kind
          Color = group |> List.tryPick _.Color })

/// 衣服の細部。
/// 種類を問わず衣服に付けられるので、上衣にも下衣にも同じ型を使う。
/// 表記では色の後ろで種類の前へ付ける。
///
/// 宣言は形、縁取り、柄、素材と状態の順に分けて並べる。
/// 表記の並びは値が持つ順で決まり、宣言の順には依らないので、
/// ケースを足す時は末尾ではなく、当てはまる分類の中へ足す。
[<Struct>]
type Detail =
    // 形。前の開き方と留め方。
    | Open
    | Unbuttoned
    | DoubleBreasted
    | Zipper
    | OpenFly
    // 形。丈と襟とフード。
    | Cropped
    | Collared
    | Hooded
    // 形。肩と背中と脇の開き方。
    | Sleeveless
    | Strapless
    | Backless
    | OffShoulder
    | Sideless
    | Cutout
    | SideCutout
    | DiamondCutout
    // 形。腰と脚の切れ込みと、紐。
    | Highleg
    | HighWaist
    | SideTie
    | FrontTie
    | Strings
    | MultiStrapped
    // 形。布の重なりとひだ。
    | Layered
    | Pleated
    | SkinTight
    // 形。付いている耳。
    | AnimalEar
    | CatEar
    // 縁取り。
    | Frilled
    | FurTrimmed
    | LaceTrimmed
    | RibbonTrimmed
    | CenterFrills
    | ORing
    // 柄。模様。
    | Striped
    | VerticalStriped
    | DiagonalStriped
    | Pinstripe
    | Plaid
    | PolkaDot
    // 柄。絵柄。
    | Print
    | FloralPrint
    | AnimalPrint
    | StarPrint
    | LeafPrint
    | DragonPrint
    | SpiderWebPrint
    | Yagasuri
    // 柄。配色。
    | TwoTone
    | Multicolored
    | Mismatched
    // 素材と状態。
    | SeeThrough
    | Fishnet
    | Latex
    | Denim
    | Fur
    | Ribbed
    | Torn

let detail: Vocabulary<Detail> =
    ofUnion (fun detail ->
        match detail with
        | Open -> names "open" []
        | Unbuttoned -> names "unbuttoned" [ "partially_unbuttoned" ]
        | DoubleBreasted -> names "double-breasted" []
        | Zipper -> names "zipper" [ "zippered" ]
        | OpenFly -> names "open_fly" []
        | Cropped -> names "cropped" []
        | Collared -> names "collared" []
        | Hooded -> names "hooded" []
        | Sleeveless -> names "sleeveless" []
        | Strapless -> names "strapless" []
        | Backless -> names "backless" []
        | OffShoulder -> names "off-shoulder" []
        | Sideless -> names "sideless" []
        | Cutout -> names "cutout" [ "clothing_cutout" ]
        | SideCutout -> names "side_cutout" []
        | DiamondCutout -> names "diamond_cutout" []
        | Highleg -> names "highleg" []
        | HighWaist -> names "high-waist" []
        | SideTie -> names "side-tie" []
        | FrontTie -> names "front-tie" []
        | Strings -> names "string" []
        | MultiStrapped -> names "multi-strapped" []
        | Layered -> names "layered" []
        | Pleated -> names "pleated" []
        | SkinTight -> names "skin_tight" []
        | AnimalEar -> names "animal_ear" []
        | CatEar -> names "cat_ear" []
        | Frilled -> names "frilled" [ "frills"; "ruffle" ]
        | FurTrimmed -> names "fur-trimmed" [ "fur_trim" ]
        | LaceTrimmed -> names "lace-trimmed" [ "lace_trim" ]
        | RibbonTrimmed -> names "ribbon-trimmed" [ "ribbon_trim" ]
        | CenterFrills -> names "center_frills" []
        | ORing -> names "o-ring" []
        | Striped -> names "striped" [ "striped_clothes" ]
        | VerticalStriped -> names "vertical-striped" [ "vertical-striped_clothes" ]
        | DiagonalStriped -> names "diagonal-striped" [ "diagonal-striped_clothes" ]
        | Pinstripe -> names "pinstripe" [ "pinstripe_pattern" ]
        | Plaid -> names "plaid" [ "plaid_clothes" ]
        | PolkaDot -> names "polka_dot" []
        | Print -> names "print" []
        | FloralPrint -> names "floral_print" [ "floral" ]
        | AnimalPrint -> names "animal_print" []
        | StarPrint -> names "star_print" []
        | LeafPrint -> names "leaf_print" []
        | DragonPrint -> names "dragon_print" []
        | SpiderWebPrint -> names "spider_web_print" []
        | Yagasuri -> names "yagasuri" []
        | TwoTone -> names "two-tone" []
        | Multicolored -> names "multicolored" []
        | Mismatched -> names "mismatched" []
        | SeeThrough -> names "see-through" [ "see-through_clothes" ]
        | Fishnet -> names "fishnet" [ "fishnets" ]
        | Latex -> names "latex" []
        | Denim -> names "denim" []
        | Fur -> names "fur" []
        | Ribbed -> names "ribbed" []
        | Torn -> names "torn" [])

/// 細部の上位グラフ。
/// 細部の語は衣服のタグの一部として現れるので、danbooru由来の辺は、
/// `floral_print_dress`から`print_dress`、`cat_ear_headphones`から`animal_ear_headphones`のような、
/// 細部を付けた衣服のタグの間の含意を写している。
let detailHypernymy: Hypernymy<Detail> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Cutout, [ SideCutout; DiamondCutout ]
                  AnimalEar, [ CatEar ]
                  Frilled, [ CenterFrills ]
                  Striped, [ VerticalStriped; DiagonalStriped ]
                  Print, [ FloralPrint; StarPrint ]
                  Multicolored, [ TwoTone ] ]
          General =
            hypernymGraph
                [ Striped, [ Pinstripe ]
                  Print, [ AnimalPrint; LeafPrint; DragonPrint; SpiderWebPrint ] ]
          Ambiguous = unrelated }

/// 着方。身に着けるものを、普通とは違う位置や状態で着けていること。
/// 表記では種類の後ろへ付ける。
[<Struct>]
type Wearing =
    | OnShoulders
    | AroundWaist
    | TuckedIn
    | PulledDown
    | BetweenBreasts
    | Untied
    | OnHead
    | OnBack
    | PartiallyRemoved

let wearing: Vocabulary<Wearing> =
    ofUnion (fun wearing ->
        match wearing with
        | OnShoulders -> names "on_shoulders" []
        | AroundWaist -> names "around_waist" []
        | TuckedIn -> names "tucked_in" []
        | PulledDown -> names "pull" [ "pulled_down" ]
        | BetweenBreasts -> names "between_breasts" []
        | Untied -> names "untied" [ "undone" ]
        | OnHead -> names "on_head" [ "on_headwear" ]
        | OnBack -> names "on_back" []
        | PartiallyRemoved -> names "partially_removed" [])

/// 身に着けるもの1つ。種類と色と細部と着方の組で決まる。
/// 衣服の本体にも、帽子や手袋や小物にも同じ型を使う。
/// 正規の表記は`white_collared_shirt`や`black_coat_on_shoulders`のように、
/// 色、細部、種類、着方の順に繋げた形になる。
///
/// 細部と着方の並びは、書いた順がそのまま値になる。
/// 修飾の語は並びによって係り方が変わるので、並びを揃えて同じ値へ畳むことはしない。
/// `frilled_side-tie_bikini`と`side-tie_frilled_bikini`は別の値で、書き出しも別の表記になる。
type Garment<'T> =
    { Kind: 'T
      Color: Color option
      Details: Detail list
      Wearing: Wearing list }

/// 種類の語彙から、身に着けるものの語彙を作る。
/// 種類の前に付いた色と細部と、後ろに付いた着方を、付いているだけ読む。
/// 種類の表記そのものを先に試すので、`track_jacket`のように種類の名前が複数の語からなっていても、
/// 前の語を色や細部として剥がしてしまうことは無い。
/// 細部と着方は書かれた順のまま持ち、同じ語が重なっている時だけ後ろの方を落とす。
let garment (kind: Vocabulary<'T>) : Vocabulary<Garment<'T>> =
    let rec parse (text: string) : Garment<'T> option =
        match kind.TryParse text with
        | Some parsed ->
            Some
                { Kind = parsed
                  Color = None
                  Details = []
                  Wearing = [] }
        | None ->
            let withWearing () : Garment<'T> option =
                splitSuffix wearing text
                |> Option.bind (fun (rest, found) ->
                    parse rest
                    |> Option.map (fun parsed ->
                        { parsed with
                            Wearing = parsed.Wearing @ [ found ] }))

            let withColor () : Garment<'T> option =
                splitPrefix color text
                |> Option.bind (fun (tint, rest) ->
                    parse rest
                    |> Option.filter _.Color.IsNone
                    |> Option.map (fun parsed -> { parsed with Color = Some tint }))

            let withDetail () : Garment<'T> option =
                splitPrefix detail text
                |> Option.bind (fun (found, rest) ->
                    parse rest
                    |> Option.map (fun parsed ->
                        { parsed with
                            Details = found :: parsed.Details }))

            withWearing () |> Option.orElseWith withColor |> Option.orElseWith withDetail

    { Render =
        fun value ->
            (value.Color |> Option.map color.Render |> Option.toList)
            @ (value.Details |> List.distinct |> List.map detail.Render)
            @ [ kind.Render value.Kind ]
            @ (value.Wearing |> List.distinct |> List.map wearing.Render)
            |> String.concat separator
      TryParse =
        fun text ->
            parse text
            |> Option.map (fun parsed ->
                { parsed with
                    Details = List.distinct parsed.Details
                    Wearing = List.distinct parsed.Wearing }) }

/// 同じ種類の衣服を1つに畳む。並びは最初に現れた順を保つ。
/// danbooruの`white_shirt, collared_shirt`のように、1つの衣服を複数のタグで書いた入力を、
/// 色と細部を持った1つの値にする。
/// 細部と着方は現れた順に繋げて、重なったものだけを落とす。
/// 同じ種類の衣服を重ねて着ている姿には使えない。
let mergeGarments (garments: Garment<'T> list) : Garment<'T> list =
    garments
    |> List.groupBy _.Kind
    |> List.map (fun (kind, group) ->
        { Kind = kind
          Color = group |> List.tryPick _.Color
          Details = group |> List.collect _.Details |> List.distinct
          Wearing = group |> List.collect _.Wearing |> List.distinct })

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

/// 髪の配色。2色以上の髪の、色の入り方。
[<Struct>]
type HairColoring =
    | MulticoloredHair
    | ColoredInnerHair
    | TwoToneHair
    | StreakedHair
    | GradientHair

let hairColoring: Vocabulary<HairColoring> =
    ofUnion (fun coloring ->
        match coloring with
        | MulticoloredHair -> names "multicolored_hair" []
        | ColoredInnerHair -> names "colored_inner_hair" []
        | TwoToneHair -> names "two-tone_hair" []
        | StreakedHair -> names "streaked_hair" []
        | GradientHair -> names "gradient_hair" [])

/// 髪の配色の上位グラフ。
let hairColoringHypernymy: Hypernymy<HairColoring> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ MulticoloredHair, [ ColoredInnerHair; TwoToneHair; StreakedHair; GradientHair ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 髪の長さ。短い方から長い方への順。
/// 値は1つに決まるので、`long_hair, very_long_hair`のような併記はどちらか1つにする。
[<Struct>]
type HairLength =
    | ShortHair
    | MediumHair
    | LongHair
    | VeryLongHair
    | AbsurdlyLongHair

let hairLength: Vocabulary<HairLength> =
    ofUnion (fun length ->
        match length with
        | ShortHair -> names "short_hair" []
        | MediumHair -> names "medium_hair" [ "shoulder-length_hair" ]
        | LongHair -> names "long_hair" []
        | VeryLongHair -> names "very_long_hair" []
        | AbsurdlyLongHair -> names "absurdly_long_hair" [])

/// 髪の長さの上位グラフ。
/// danbooruは`long_hair`を腰までの髪、`very_long_hair`を腰より長く床までの髪、
/// `absurdly_long_hair`を床より長い髪と定めていて、定義の上では段どうしが両立しない。
/// 一方で長い方から短い方への含意があるので、長い方のタグが付いた投稿には短い方のタグも必ず付く。
/// どの段が正しいのかは観測された頻度で分けるので、どちらの辺も曖昧グラフへ置く。
/// `short_hair`と`medium_hair`は含意で繋がっていないので、辺を持たない。
let hairLengthHypernymy: Hypernymy<HairLength> =
    hypernymy
        { Danbooru = unrelated
          General = unrelated
          Ambiguous =
            hypernymGraph [ LongHair, [ VeryLongHair ]; VeryLongHair, [ AbsurdlyLongHair ] ] }

/// 髪質。
[<Struct>]
type HairTexture =
    | WavyHair
    | CurlyHair
    | MessyHair
    | StraightHair
    | FluffyHair

let hairTexture: Vocabulary<HairTexture> =
    ofUnion (fun texture ->
        match texture with
        | WavyHair -> names "wavy_hair" []
        | CurlyHair -> names "curly_hair" []
        | MessyHair -> names "messy_hair" []
        | StraightHair -> names "straight_hair" []
        | FluffyHair -> names "fluffy_hair" [])

/// 髪型。結い方と切り方。
[<Struct>]
type Hairstyle =
    | Twintails
    | LowTwintails
    | Ponytail
    | SidePonytail
    | OneSideUp
    | TwoSideUp
    | HairBun
    | DoubleBun
    | Braid
    | TwinBraids
    | BobCut
    | HimeCut
    | HairPulledBack
    | SingleSideBun
    | SingleBraid
    | SideBraid
    | BraidOverShoulder
    | LowPonytail
    | LowTwinBraids
    | ShortTwintails
    | DrillHair
    | TwinDrills
    | HalfUpdo
    | WolfCut
    | HairBehindEar
    | HairOnHorn
    | FeatherHair
    | FlowerShapedHair

let hairstyle: Vocabulary<Hairstyle> =
    ofUnion (fun style ->
        match style with
        | Twintails -> names "twintails" [ "twin_tails" ]
        | LowTwintails -> names "low_twintails" []
        | Ponytail -> names "ponytail" []
        | SidePonytail -> names "side_ponytail" []
        | OneSideUp -> names "one_side_up" []
        | TwoSideUp -> names "two_side_up" []
        | HairBun -> names "hair_bun" [ "single_hair_bun" ]
        | DoubleBun -> names "double_bun" []
        | Braid -> names "braid" []
        | TwinBraids -> names "twin_braids" []
        | BobCut -> names "bob_cut" []
        | HimeCut -> names "hime_cut" []
        | HairPulledBack -> names "hair_pulled_back" []
        | SingleSideBun -> names "single_side_bun" []
        | SingleBraid -> names "single_braid" []
        | SideBraid -> names "side_braid" []
        | BraidOverShoulder -> names "braid_over_shoulder" []
        | LowPonytail -> names "low_ponytail" []
        | LowTwinBraids -> names "low_twin_braids" []
        | ShortTwintails -> names "short_twintails" []
        | DrillHair -> names "drill_hair" []
        | TwinDrills -> names "twin_drills" []
        | HalfUpdo -> names "half_updo" []
        | WolfCut -> names "wolf_cut" []
        | HairBehindEar -> names "hair_behind_ear" []
        | HairOnHorn -> names "hair_on_horn" []
        | FeatherHair -> names "feather_hair" []
        | FlowerShapedHair -> names "flower-shaped_hair" [])

/// 髪型の上位グラフ。
/// `side_ponytail`と`braid_over_shoulder`は、danbooruでは`ponytail`と`braid`を含意しない。
let hairstyleHypernymy: Hypernymy<Hairstyle> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Twintails, [ LowTwintails; ShortTwintails ]
                  Ponytail, [ LowPonytail ]
                  HairBun, [ DoubleBun; SingleSideBun ]
                  Braid, [ TwinBraids; SingleBraid; SideBraid ]
                  TwinBraids, [ LowTwinBraids ]
                  DrillHair, [ TwinDrills ] ]
          General = hypernymGraph [ Ponytail, [ SidePonytail ]; Braid, [ BraidOverShoulder ] ]
          Ambiguous = unrelated }

/// アホ毛。
[<Struct>]
type Ahoge =
    | PlainAhoge
    | HugeAhoge
    | AntennaHair

let ahoge: Vocabulary<Ahoge> =
    ofUnion (fun ahoge ->
        match ahoge with
        | PlainAhoge -> names "ahoge" []
        | HugeAhoge -> names "huge_ahoge" []
        | AntennaHair -> names "antenna_hair" [])

/// アホ毛の上位グラフ。
/// `ahoge`は大きさを言わない語で、`huge_ahoge`と両立しない段を表してはいないので、曖昧グラフには置かない。
let ahogeHypernymy: Hypernymy<Ahoge> =
    hypernymy
        { Danbooru = hypernymGraph [ PlainAhoge, [ HugeAhoge ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 前髪。目にかかる髪も前髪の一部としてここに入れる。
[<Struct>]
type Bangs =
    | BluntBangs
    | PartedBangs
    | SweptBangs
    | AsymmetricalBangs
    | HairBetweenEyes
    | HairOverOneEye
    | HairOverEyes
    | HairIntakes
    | CrossedBangs
    | DoublePartedBangs
    | Forehead

let bangs: Vocabulary<Bangs> =
    ofUnion (fun bangs ->
        match bangs with
        | BluntBangs -> names "blunt_bangs" []
        | PartedBangs -> names "parted_bangs" []
        | SweptBangs -> names "swept_bangs" []
        | AsymmetricalBangs -> names "asymmetrical_bangs" []
        | HairBetweenEyes -> names "hair_between_eyes" [ "long_hair_between_eyes" ]
        | HairOverOneEye -> names "hair_over_one_eye" []
        | HairOverEyes -> names "hair_over_eyes" []
        | HairIntakes -> names "hair_intakes" []
        | CrossedBangs -> names "crossed_bangs" []
        | DoublePartedBangs -> names "double-parted_bangs" []
        | Forehead -> names "forehead" [])

/// 横髪。
[<Struct>]
type Sidelocks =
    | PlainSidelocks
    | AsymmetricalSidelocks

let sidelocks: Vocabulary<Sidelocks> =
    ofUnion (fun sidelocks ->
        match sidelocks with
        | PlainSidelocks -> names "sidelocks" []
        | AsymmetricalSidelocks -> names "asymmetrical_sidelocks" [])

/// 横髪の上位グラフ。
let sidelocksHypernymy: Hypernymy<Sidelocks> =
    hypernymy
        { Danbooru = hypernymGraph [ PlainSidelocks, [ AsymmetricalSidelocks ] ]
          General = unrelated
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

/// 目と眉の形。まつ毛の色もここに入れる。
[<Struct>]
type EyeShape =
    | Tsurime
    | Tareme
    | Jitome
    | ThickEyebrows
    | ShortEyebrows
    | ColoredEyelashes

let eyeShape: Vocabulary<EyeShape> =
    ofUnion (fun shape ->
        match shape with
        | Tsurime -> names "tsurime" []
        | Tareme -> names "tareme" []
        | Jitome -> names "jitome" []
        | ThickEyebrows -> names "thick_eyebrows" []
        | ShortEyebrows -> names "short_eyebrows" []
        | ColoredEyelashes -> names "colored_eyelashes" [ "white_eyelashes" ])

/// 瞳の配色。左右や上下で色が違う瞳の、色の入り方。
/// 左右で色が違うことはキャラクターを特定する強い特徴なので、
/// 瞳の色を2つ並べるだけで済ませずに、ここへ必ず書く。
[<Struct>]
type EyeColoring =
    | Heterochromia
    | MulticoloredEyes
    | GradientEyes

let eyeColoring: Vocabulary<EyeColoring> =
    ofUnion (fun coloring ->
        match coloring with
        | Heterochromia -> names "heterochromia" [ "odd_eyes" ]
        | MulticoloredEyes -> names "multicolored_eyes" []
        | GradientEyes -> names "gradient_eyes" [])

/// 瞳の配色の上位グラフ。
let eyeColoringHypernymy: Hypernymy<EyeColoring> =
    hypernymy
        { Danbooru = hypernymGraph [ MulticoloredEyes, [ GradientEyes ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 耳飾り。
[<Struct>]
type Earrings =
    | PlainEarrings
    | HoopEarrings
    | CrossEarrings
    | DangleEarrings
    | EarPiercing
    | Earclip

let earrings: Vocabulary<Garment<Earrings>> =
    garment
    <| ofUnion (fun earrings ->
        match earrings with
        | PlainEarrings -> names "earrings" []
        | HoopEarrings -> names "hoop_earrings" []
        | CrossEarrings -> names "cross_earrings" []
        | DangleEarrings -> names "dangle_earrings" []
        | EarPiercing -> names "ear_piercing" []
        | Earclip -> names "earclip" [])

/// 耳飾りの上位グラフ。
/// `dangle_earrings`は、danbooruでは`earrings`を含意しない。
let earringsHypernymy: Hypernymy<Earrings> =
    hypernymy
        { Danbooru = hypernymGraph [ PlainEarrings, [ HoopEarrings; CrossEarrings ] ]
          General = hypernymGraph [ PlainEarrings, [ DangleEarrings ] ]
          Ambiguous = unrelated }

/// 顔。
type Face =
    {
        /// 目と眉の形。固有。
        EyeShape: EyeShape list
        /// 瞳の色。固有。語彙はeyeColor。左右で色が違う時は2色を並べ、瞳の配色にも書く。
        EyeColor: Color list
        /// 瞳の配色。固有。
        EyeColoring: EyeColoring list
        /// 顔の装着物。衣装。
        FaceWear: Garment<FaceWearKind> list
        /// 耳飾り。衣装。耳たぶは顔の横にあるので顔に書く。
        Earrings: Garment<Earrings> list
    }

/// 襟の種類。
[<Struct>]
type CollarKind =
    | SailorCollar
    | DetachedCollar
    | FrilledCollar
    | HighCollar
    | Halterneck
    | CrissCrossHalter
    | FurCollar

let collar: Vocabulary<Garment<CollarKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | SailorCollar -> names "sailor_collar" []
            | DetachedCollar -> names "detached_collar" []
            | FrilledCollar -> names "frilled_collar" []
            | HighCollar -> names "high_collar" []
            | Halterneck -> names "halterneck" [ "halter_neck" ]
            | CrissCrossHalter -> names "criss-cross_halter" []
            | FurCollar -> names "fur_collar" [])
    )

/// 襟の種類の上位グラフ。
let collarHypernymy: Hypernymy<CollarKind> =
    hypernymy
        { Danbooru = hypernymGraph [ Halterneck, [ CrissCrossHalter ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 首元の小物の種類。
[<Struct>]
type NeckwearKind =
    | Choker
    | Necktie
    | Neckerchief
    | Bowtie
    | NeckRibbon
    | Scarf
    | Necklace
    | BeadNecklace
    | Pendant
    | NeckBell
    | HeadphonesAroundNeck
    | WhistleAroundNeck
    | Ascot
    | TraditionalBowtie

let neckwear: Vocabulary<Garment<NeckwearKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Choker -> names "choker" []
            | Necktie -> names "necktie" []
            | Neckerchief -> names "neckerchief" []
            | Bowtie -> names "bowtie" [ "bow_tie" ]
            | NeckRibbon -> names "neck_ribbon" []
            | Scarf -> names "scarf" []
            | Necklace -> names "necklace" []
            | BeadNecklace -> names "bead_necklace" []
            | Pendant -> names "pendant" []
            | NeckBell -> names "neck_bell" []
            | HeadphonesAroundNeck -> names "headphones_around_neck" []
            | WhistleAroundNeck -> names "whistle_around_neck" [ "whistle" ]
            | Ascot -> names "ascot" []
            | TraditionalBowtie -> names "traditional_bowtie" [])
    )

/// 首元の小物の種類の上位グラフ。
let neckwearHypernymy: Hypernymy<NeckwearKind> =
    hypernymy
        { Danbooru = hypernymGraph [ Bowtie, [ TraditionalBowtie ]; Necklace, [ BeadNecklace ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 首。
/// 衣服の部分は見る時に目が向く位置へ書くので、上衣の襟もここに来る。
type Neck =
    {
        /// 襟。衣装。
        Collar: Garment<CollarKind> list
        /// 首元。衣装。
        Neckwear: Garment<NeckwearKind> list
    }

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

/// 腹の露出。服の上からへそが分かる場合も含む。
[<Struct>]
type BellyExposure =
    | Navel
    | Midriff
    | CoveredNavel

let bellyExposure: Vocabulary<BellyExposure> =
    ofUnion (fun exposure ->
        match exposure with
        | Navel -> names "navel" []
        | Midriff -> names "midriff" [ "stomach" ]
        | CoveredNavel -> names "covered_navel" [])

/// 腹。
/// 腹を覆う衣服の本体は胸の上衣か腰の下衣に書くので、露出だけを持つ。
type Belly =
    {
        /// 腹の露出。衣装。
        BellyExposure: BellyExposure list
    }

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

/// 靴の種類。素足もここに入れる。
[<Struct>]
type ShoeKind =
    | Shoes
    | Loafers
    | MaryJanes
    | Sneakers
    | Uwabaki
    | Boots
    | KneeBoots
    | ThighBoots
    | HighHeels
    | Sandals
    | Slippers
    | Geta
    | Zouri
    | Barefoot

let shoes: Vocabulary<Garment<ShoeKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Shoes -> names "shoes" [ "footwear" ]
            | Loafers -> names "loafers" []
            | MaryJanes -> names "mary_janes" []
            | Sneakers -> names "sneakers" []
            | Uwabaki -> names "uwabaki" []
            | Boots -> names "boots" []
            | KneeBoots -> names "knee_boots" []
            | ThighBoots -> names "thigh_boots" []
            | HighHeels -> names "high_heels" []
            | Sandals -> names "sandals" []
            | Slippers -> names "slippers" []
            | Geta -> names "geta" []
            | Zouri -> names "zouri" [ "zori" ]
            | Barefoot -> names "barefoot" [])
    )

/// 靴の種類の上位グラフ。
/// ブーツとサンダルは、danbooruでは`shoes`を含意しない別の種類として扱われている。
let shoesHypernymy: Hypernymy<ShoeKind> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Shoes, [ Loafers; MaryJanes; Sneakers; Uwabaki ]
                  Boots, [ KneeBoots; ThighBoots ]
                  Sandals, [ Zouri ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 足。
type Feet =
    {
        /// 靴。衣装。
        Shoes: Garment<ShoeKind> list
    }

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

/// 持ち物。手に持つものと、背負うものと、提げるもの。
/// danbooruは手に持っていることを`holding_book`のように書くが、
/// 持ち方は姿勢の話なので、何を持っているかだけを値にする。
[<Struct>]
type Belonging =
    | Gun
    | Handgun
    | Rifle
    | AssaultRifle
    | SniperRifle
    | SubmachineGun
    | MachineGun
    | Shotgun
    | Sword
    | Shield
    | Bag
    | Backpack
    | Randoseru
    | ShoulderBag
    | Handbag
    | Book
    | Phone
    | Tablet
    | Stylus
    | Megaphone
    | PomPoms
    | Handcuffs
    | Hose
    | Umbrella
    | HandFan
    | Broom
    | Tray
    | Cup
    | Food
    | Doughnut
    | Popsicle
    | BagOfChips
    | WalkieTalkie
    | SwimRing
    | Camera
    | Guitar
    | Drumsticks
    | Staff
    | Chopsticks
    | Nozzle
    | Pendulum
    | Instrument

let belonging: Vocabulary<Colored<Belonging>> =
    colored
    <| ofUnion (fun belonging ->
        match belonging with
        | Gun -> names "gun" [ "holding_gun"; "weapon"; "holding_weapon" ]
        | Handgun -> names "handgun" [ "holding_handgun"; "pistol" ]
        | Rifle -> names "rifle" [ "holding_rifle" ]
        | AssaultRifle -> names "assault_rifle" [ "holding_assault_rifle" ]
        | SniperRifle -> names "sniper_rifle" [ "holding_sniper_rifle" ]
        | SubmachineGun -> names "submachine_gun" [ "holding_submachine_gun" ]
        | MachineGun -> names "machine_gun" [ "holding_machine_gun" ]
        | Shotgun -> names "shotgun" [ "holding_shotgun" ]
        | Sword -> names "sword" [ "holding_sword" ]
        | Shield -> names "shield" [ "holding_shield" ]
        | Bag -> names "bag" [ "holding_bag" ]
        | Backpack -> names "backpack" []
        | Randoseru -> names "randoseru" []
        | ShoulderBag -> names "shoulder_bag" []
        | Handbag -> names "handbag" []
        | Book -> names "book" [ "holding_book" ]
        | Phone -> names "phone" [ "holding_phone"; "cellphone"; "smartphone" ]
        | Tablet -> names "tablet_pc" [ "holding_tablet_pc"; "tablet" ]
        | Stylus -> names "stylus" [ "holding_stylus" ]
        | Megaphone -> names "megaphone" [ "holding_megaphone" ]
        | PomPoms -> names "pom_poms" [ "holding_pom_poms"; "pom_pom_(cheerleading)" ]
        | Handcuffs -> names "handcuffs" [ "holding_handcuffs" ]
        | Hose -> names "hose" [ "holding_hose" ]
        | Umbrella -> names "umbrella" [ "holding_umbrella" ]
        | HandFan -> names "hand_fan" [ "holding_fan"; "folding_fan" ]
        | Broom -> names "broom" [ "holding_broom" ]
        | Tray -> names "tray" [ "holding_tray" ]
        | Cup -> names "cup" [ "holding_cup" ]
        | Food -> names "food" [ "holding_food" ]
        | Doughnut -> names "doughnut" [ "donut" ]
        | Popsicle -> names "popsicle" [ "holding_popsicle" ]
        | BagOfChips -> names "bag_of_chips" [ "potato_chips"; "chips_(food)" ]
        | WalkieTalkie -> names "walkie-talkie" []
        | SwimRing -> names "swim_ring" [ "innertube" ]
        | Camera -> names "camera" [ "holding_camera" ]
        | Guitar -> names "guitar" []
        | Drumsticks -> names "drumsticks" []
        | Staff -> names "staff" [ "holding_staff" ]
        | Chopsticks -> names "chopsticks" [ "holding_chopsticks" ]
        | Nozzle -> names "nozzle" []
        | Pendulum -> names "pendulum" []
        | Instrument -> names "instrument" [])

/// 持ち物の上位グラフ。
/// Gunは`weapon`も読むが、それはこの作品の武器が銃だという読み替えなので、
/// danbooruの`sword`から`weapon`への含意は、剣から銃への辺にしない。
/// DoughnutとBagOfChipsは、別の表記の`donut`と`chips_(food)`が`food`を含意している。
let belongingHypernymy: Hypernymy<Belonging> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Gun, [ Handgun; Rifle; SubmachineGun; MachineGun; Shotgun ]
                  Rifle, [ AssaultRifle; SniperRifle ]
                  Bag, [ Backpack; ShoulderBag; Handbag ]
                  Backpack, [ Randoseru ]
                  Food, [ Doughnut; Popsicle; BagOfChips ]
                  Instrument, [ Guitar ] ]
          General = unrelated
          Ambiguous = unrelated }

/// 置き場所を決めていないものの種類。
/// どこに着けているのかや、何についての話なのかを、語そのものが言わないもの。
[<Struct>]
type PendingKind =
    | Bow
    | Ribbon
    | Jewelry
    | Piercing
    | Emblem
    | SchoolEmblem
    | Sticker
    | Beads
    | Heart
    | Crescent
    | LightningBoltSymbol

let pendingItem: Vocabulary<Garment<PendingKind>> =
    garment (
        ofUnion (fun kind ->
            match kind with
            | Bow -> names "bow" []
            | Ribbon -> names "ribbon" []
            | Jewelry -> names "jewelry" []
            | Piercing -> names "piercing" []
            | Emblem -> names "emblem" []
            | SchoolEmblem -> names "school_emblem" []
            | Sticker -> names "sticker" []
            | Beads -> names "beads" []
            | Heart -> names "heart" []
            | Crescent -> names "crescent" []
            | LightningBoltSymbol -> names "lightning_bolt_symbol" [])
    )

/// 置き場所を決めていないものの種類の上位グラフ。
/// `school_emblem`は、danbooruでは`emblem`を含意しない。
let pendingItemHypernymy: Hypernymy<PendingKind> =
    hypernymy
        { Danbooru = unrelated
          General = hypernymGraph [ Emblem, [ SchoolEmblem ] ]
          Ambiguous = unrelated }

/// どの衣服の話なのかを言わない、服の着方や重なり方。
/// 表記が`open_clothes`のように細部や着方の語を含むので、色や細部を付けられる小物とは分けて、
/// 語そのままの列挙にする。
/// 一緒にすると、`open_clothes_around_waist`が、
/// 前を開けた「腰に巻いた服」とも、腰に巻いた「前を開けた服」とも読めてしまう。
[<Struct>]
type PendingState =
    | OpenClothes
    | ClothesAroundWaist
    | ClothesBetweenBreasts

let pendingState: Vocabulary<PendingState> =
    ofUnion (fun state ->
        match state with
        | OpenClothes -> names "open_clothes" []
        | ClothesAroundWaist -> names "clothes_around_waist" []
        | ClothesBetweenBreasts -> names "clothes_between_breasts" [ "between_breasts" ])

/// 置き場所の保留。
/// 見た目の話であることは分かっているが、どの枠へ入れるのかをタグだけでは決められないもの。
/// リボンが髪なのか首なのか、フリルがどの服に付いているのかは、立ち絵を見ないと分からない。
///
/// 決められないものを黙って落とすと、その姿にリボンがあるという情報まで消える。
/// 無理にどれかの枠へ入れると、誤った位置が正しい値と見分けの付かない形で残る。
/// どちらも避けるために、決めていないことを型の上で分けて持つ。
/// 本来の枠は、立ち絵を画像として読む段階で決める。
/// タグから生成した見た目のソースを、手で書き換えて移すのではない。
type Pending =
    {
        /// 位置を言わない小物。
        Items: Garment<PendingKind> list
        /// どの衣服の話なのかを言わない、服の着方や重なり方。
        States: PendingState list
        /// どの衣服に付いているのかを言わない細部。`frills`、`striped_clothes`
        Details: Detail list
    }

/// 1人のキャラクターの1つの姿の見た目。
/// フィールドの順が読む順で、前を先に読むので胸の後に背中が、
/// 手足は付け根を読み終えた後に来るので背中の後に腕が、腰の後に脚が来る。
type Appearance =
    {
        Whole: Whole
        Head: Head
        Face: Face
        Neck: Neck
        Shoulders: Shoulders
        Chest: Chest
        Back: Back
        Arms: Arms
        Belly: Belly
        Waist: Waist
        Legs: Legs
        Feet: Feet
        /// 特殊な見た目。部位の枠から離して書く。
        Special: Special
        /// 持ち物。体の上下の位置に結び付かないので最後に置く。
        Belongings: Colored<Belonging> list
        /// 置き場所の保留。立ち絵を見て決めるまで、ここに置く。
        Pending: Pending
    }

/// 全ての枠が空の見た目。
/// 枠は50を超えるが、1つの姿が値を持つのはその一部なので、
/// 見た目を書く時はここから`{ empty with ... }`で値のある枠だけを埋める。
let empty: Appearance =
    { Whole =
        { Species = []
          Build = []
          Skin = None
          OutfitStyle = []
          Layering = [] }
      Head =
        { Halo = []
          HairColor = []
          HairColoring = []
          HairLength = None
          HairTexture = []
          Hairstyle = []
          Ahoge = None
          Bangs = []
          Sidelocks = None
          Ears = []
          EarTraits = []
          Horns = []
          Headwear = []
          HatOrnaments = []
          HairOrnaments = []
          HeadGear = []
          FakeEars = []
          EyewearOnHead = [] }
      Face =
        { EyeShape = []
          EyeColor = []
          EyeColoring = []
          FaceWear = []
          Earrings = [] }
      Neck = { Collar = []; Neckwear = [] }
      Shoulders =
        { ShoulderAccessories = []
          ShoulderExposure = [] }
      Chest =
        { BreastSize = None
          Tops = []
          ChestAccessories = []
          ChestExposure = [] }
      Back =
        { Wings = []
          WingTraits = []
          BackAccessories = []
          HeadwearOnBack = []
          BackExposure = [] }
      Arms =
        { Sleeves = []
          ArmAccessories = []
          Gloves = []
          ArmExposure = [] }
      Belly = { BellyExposure = [] }
      Waist =
        { Tail = []
          TailCount = None
          Bottoms = []
          WaistAccessories = []
          WaistExposure = [] }
      Legs =
        { Legwear = []
          LegAccessories = []
          LegExposure = [] }
      Feet = { Shoes = [] }
      Special =
        { InhumanSkin = []
          Pupils = []
          Fangs = []
          Moles = []
          Markings = []
          Injuries = []
          Tattoos = []
          InhumanParts = []
          MechanicalParts = []
          Makeup = []
          SignatureProps = [] }
      Belongings = []
      Pending =
        { Items = []
          States = []
          Details = [] } }

/// 色を持てるものを、色を付けて作る。
/// ColoredとGarmentはフィールドの名前が重なるので、レコード式のままでは型が決まらない。
/// 見た目を書く時はレコード式ではなく、ここからの関数で値を作る。
let tinted (color: Color) (kind: 'T) : Colored<'T> = { Kind = kind; Color = Some color }

/// 色を持てるものを、色を言わずに作る。
let untinted (kind: 'T) : Colored<'T> = { Kind = kind; Color = None }

/// 身に着けるものを、種類だけで作る。
/// 色と細部と着方は、後ろへwithColorなどをパイプで繋いで足す。
///
///     wear TrackJacket |> withColor Blue |> withDetails [ Open; OffShoulder ]
let wear (kind: 'T) : Garment<'T> =
    { Kind = kind
      Color = None
      Details = []
      Wearing = [] }

/// 身に着けるものへ色を付ける。
let withColor (color: Color) (garment: Garment<'T>) : Garment<'T> =
    { garment with Color = Some color }

/// 身に着けるものへ細部を付ける。並びは書いた順がそのまま値になる。
let withDetails (details: Detail list) (garment: Garment<'T>) : Garment<'T> =
    { garment with Details = details }

/// 身に着けるものへ着方を付ける。
let withWearing (wearing: Wearing list) (garment: Garment<'T>) : Garment<'T> =
    { garment with Wearing = wearing }
