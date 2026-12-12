/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     fuuka_(blue_archive) -fuuka_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.Fuuka

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ HairOnHorn; Twintails ]
                Horns = [ untinted Horns; untinted DemonHorns ]
                Headwear = [ wear HeadScarf ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Apron ] } }
