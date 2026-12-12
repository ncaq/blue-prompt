/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ichika_(blue_archive) -ichika_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Ichika

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform; wear SailorUniform |> withColor Black ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                HairOrnaments = [ wear HairOrnament; wear Hairclip ] }
        Neck =
            { Collar = [ wear SailorCollar ]
              Neckwear = [ wear Choker |> withColor Black; wear Neckerchief |> withColor Red ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings; untinted FeatheredWings ]
                WingTraits = [ LowWings ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves |> withColor Black ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Black ] } }
