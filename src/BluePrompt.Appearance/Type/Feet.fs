/// 足の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Feet

open BluePrompt.Appearance.Vocabulary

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
