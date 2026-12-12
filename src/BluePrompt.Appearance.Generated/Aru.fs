/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     aru_(blue_archive) -aru_(dress)_(blue_archive) -aru_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.Aru

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
