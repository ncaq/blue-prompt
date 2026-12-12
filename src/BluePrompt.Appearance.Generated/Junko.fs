/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     junko_(blue_archive) -junko_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.Junko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DemonGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings ] }
        Belongings = [ untinted Food ] }
