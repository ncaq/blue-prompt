/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     izumi_(swimsuit)_(blue_archive) -izumi_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.IzumiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Horns = [ untinted Horns ]
                Headwear = [ wear Hat; wear StrawHat ]
                HairOrnaments = [ wear HairOrnament; wear Hairclip; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Red ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear BikiniBottom |> withDetails [ SideTie ] ] }
        Belongings = [ untinted Food ] }
