/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     makoto_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.MakotoSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Bangs = [ HairOverOneEye ]
                Ears = [ PointyEars ]
                Horns = [ tinted Black Horns; untinted DemonHorns ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor White ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ] } }
