/// 首の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Neck

open BluePrompt.Appearance.Vocabulary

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
