/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yuuka_(blue_archive) -yuuka_(pajamas)_(blue_archive) -yuuka_(track)_(blue_archive)
module BluePrompt.Appearance.Generated.Yuuka

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo; untinted MechanicalHalo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Hairstyle = [ TwoSideUp ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt; wear Jacket ] } }
