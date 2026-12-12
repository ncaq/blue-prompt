/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     izumi_(new_year)_(blue_archive) -izumi_(swimsuit)_(blue_archive)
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
                HairColor = [ Grey; Yellow; Red ]
                HairLength = Some LongHair
                Ahoge = Some PlainAhoge
                Horns = [ untinted Horns; untinted DemonHorns ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono |> withColor Red ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear WideSleeves ]
                Gloves = [ wear Gloves ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Sash; wear Obi ] }
        Belongings = [ untinted Food ] }
