/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yuuka_(pajamas)_(blue_archive) -yuuka_(track)_(blue_archive)
module BluePrompt.Appearance.Generated.YuukaPajama

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear PajamasOutfit |> withColor Blue ] }
        Head =
            { empty.Head with
                Halo = [ tinted Black Halo; untinted MechanicalHalo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                HairOrnaments = [ wear Hairband |> withColor White ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ] } }
