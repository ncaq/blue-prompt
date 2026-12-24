/// 置き場所の保留の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Pending

open BluePrompt.Appearance.Vocabulary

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
