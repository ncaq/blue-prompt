/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     haruka_(blue_archive) -haruka_(dress)_(blue_archive) -haruka_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.Haruka

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                Headwear = [ wear Hat ]
                HairOrnaments = [ wear HairOrnament; wear Hairclip ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
