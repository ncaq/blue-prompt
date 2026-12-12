/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hare_(blue_archive) -hare_(camp)_(blue_archive)
module BluePrompt.Appearance.Generated.Hare

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Headwear = [ wear Hood ]
                HairOrnaments = [ wear HairOrnament ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Hoodie ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
