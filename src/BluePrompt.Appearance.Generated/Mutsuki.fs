/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mutsuki_(blue_archive) -mutsuki_(dress)_(blue_archive) -mutsuki_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.Mutsuki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White; Grey ]
                HairLength = Some LongHair
                Hairstyle = [ SidePonytail ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] } }
