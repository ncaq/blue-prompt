/// 身に着けるものと、それに付く細部と着方。
/// 衣服の本体にも小物にも、部位を問わず同じ型を使う。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Garment

open BluePrompt.Appearance.Vocabulary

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
