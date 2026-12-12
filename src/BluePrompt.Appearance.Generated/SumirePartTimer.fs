/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     sumire_(part-time)_(blue_archive)
module BluePrompt.Appearance.Generated.SumirePartTimer

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails; LowTwintails ]
                Headwear = [ wear Hat; wear BaseballCap ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Jersey; wear BaseballJersey ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Shorts ] } }
