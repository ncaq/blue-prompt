/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ichika_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.IchikaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black; wear Jacket |> withColor Black ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings; untinted FeatheredWings ]
                WingTraits = [ LowWings ] }
        Belly = { BellyExposure = [ Navel; Midriff ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Shorts |> withColor Black ] }
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
