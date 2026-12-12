/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shigure_(hot_spring)_(blue_archive)
module BluePrompt.Appearance.Generated.ShigureHotSpring

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ WeaselGirl ]
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Green ]
                Ears = [ AnimalEars; WeaselEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Kimono; wear Yukata ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted WeaselTail ] }
        Pending =
            { empty.Pending with
                Details = [ Yagasuri ] } }
