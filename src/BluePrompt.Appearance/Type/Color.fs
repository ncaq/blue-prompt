/// 色と、色を持てるもの。
/// 髪色と瞳の色の語彙も、色の表記の後ろへ語を足して作るので、ここに置く。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Color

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
