/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     haruka_(new_year)_(blue_archive) -haruka_(dress)_(blue_archive) -kayoko_(blue_archive)
module BluePrompt.Appearance.Generated.HarukaNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear HairFlower; wear Hairband |> withColor Purple ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono |> withColor Purple |> withDetails [ Print ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear WideSleeves; wear LongSleeves ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Obi ] }
        Pending =
            { empty.Pending with
                Details = [ FloralPrint; Frilled ] } }
