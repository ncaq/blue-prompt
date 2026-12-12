/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hiyori_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.HiyoriSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Aqua ]
                HairLength = Some LongHair
                Hairstyle = [ SidePonytail ]
                Bangs = [ HairOverOneEye ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Orange |> withDetails [ Print; FloralPrint ] ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Details = [ FloralPrint ] } }
