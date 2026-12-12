/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ui_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.UiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear Hairband ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necklace ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black ] }
        Belly = { BellyExposure = [ Navel ] }
        Special =
            { empty.Special with
                Markings = [ BagsUnderEyes ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ]
                States = [ OpenClothes ] } }
