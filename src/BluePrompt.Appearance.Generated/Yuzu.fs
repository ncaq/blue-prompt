/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yuzu_(blue_archive) -yuzu_(maid)_(blue_archive) -yuzu_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.Yuzu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Red ]
                HairLength = Some VeryLongHair
                Bangs = [ Forehead ]
                Ears = [ AnimalEars ]
                HairOrnaments = [ wear HairBow ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ] } }
