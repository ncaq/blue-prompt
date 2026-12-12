/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     chinatsu_(blue_archive) -chinatsu_(hot_spring)_(blue_archive)
module BluePrompt.Appearance.Generated.Chinatsu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ears = [ PointyEars ]
                Horns = [ untinted Horns ] }
        Face =
            { empty.Face with
                FaceWear = [ wear Glasses ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] } }
