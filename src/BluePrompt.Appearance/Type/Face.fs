/// 顔の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Face

open BluePrompt.Appearance.Vocabulary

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
