/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kayoko_(blue_archive) -kayoko_(dress)_(blue_archive) -kayoko_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.Kayoko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black; White ]
                HairColoring = [ MulticoloredHair; TwoToneHair ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Bangs = [ HairBetweenEyes ]
                Horns = [ tinted Black Horns; untinted DemonHorns ]
                Headwear = [ wear Hood ] }
        Face = { empty.Face with EyeColor = [ Red ] } }
