/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     akari_(blue_archive) -akari_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.Akari

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Ahoge = Some PlainAhoge
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] } }
