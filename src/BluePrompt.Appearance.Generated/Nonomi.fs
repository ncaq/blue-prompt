/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     nonomi_(blue_archive) -nonomi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Nonomi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
