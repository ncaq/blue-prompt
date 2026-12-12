/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     chinatsu_(hot_spring)_(blue_archive)
module BluePrompt.Appearance.Generated.ChinatsuHotSpring

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Ears = [ PointyEars ]
                HairOrnaments = [ wear Hairband ] }
        Face =
            { empty.Face with
                FaceWear = [ wear Glasses ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Kimono; wear Yukata ] } }
