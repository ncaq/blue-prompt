/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     izumi_(new_year)_(blue_archive) -izumi_(swimsuit)_(blue_archive) -haruna_(blue_archive)
module BluePrompt.Appearance.Generated.IzumiNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Ahoge = Some PlainAhoge
                Horns = [ untinted Horns ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono |> withColor Red |> withDetails [ Print ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear WideSleeves ]
                Gloves = [ wear Gloves |> withColor Black ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Sash ] }
        Belongings = [ untinted Food ] }
