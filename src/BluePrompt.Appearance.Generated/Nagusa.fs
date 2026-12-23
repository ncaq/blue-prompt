/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     nagusa_(blue_archive) -nagusa_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Nagusa

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some VeryLongHair
                HairOrnaments = [ wear HairOrnament ] }
        Face = { empty.Face with EyeColor = [ Grey ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Haori ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
