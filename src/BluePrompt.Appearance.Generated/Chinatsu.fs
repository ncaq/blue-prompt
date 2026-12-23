/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     chinatsu_(blue_archive) -chinatsu_(hot_spring)_(blue_archive) -iori_(blue_archive)
module BluePrompt.Appearance.Generated.Chinatsu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Ears = [ PointyEars ]
                HairOrnaments = [ wear Hairband ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ]
                FaceWear = [ wear Glasses ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Shirt |> withColor White ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] } }
