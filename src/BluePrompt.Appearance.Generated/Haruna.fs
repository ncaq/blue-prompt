/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     haruna_(blue_archive) -haruna_(track)_(blue_archive) -haruna_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.Haruna

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Headwear = [ wear Hat ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings; untinted DemonWings ]
                WingTraits = [ SingleWing ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail ] } }
