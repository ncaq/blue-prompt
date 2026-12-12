/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     chise_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.ChiseSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ Oni ]
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Blue ]
                HairLength = Some LongHair
                Hairstyle = [ SidePonytail ]
                Horns = [ tinted Red Horns; untinted SkinCoveredHorns ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Collar = [ wear SailorCollar |> withColor White ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withDetails [ Striped ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear BikiniBottom |> withDetails [ SideTie ] ] }
        Pending =
            { empty.Pending with
                Details = [ Striped ] } }
