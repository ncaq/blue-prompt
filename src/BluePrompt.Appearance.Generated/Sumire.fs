/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     sumire_(blue_archive) -sumire_(part-time)_(blue_archive)
module BluePrompt.Appearance.Generated.Sumire

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear SportsBra |> withColor White ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Pants ] } }
