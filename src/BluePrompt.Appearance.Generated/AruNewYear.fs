/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     aru_(new_year)_(blue_archive) -aru_(dress)_(blue_archive)
module BluePrompt.Appearance.Generated.AruNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ HairBun ]
                Horns = [ untinted Horns; untinted DemonHorns ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono |> withColor Red |> withDetails [ FurTrimmed ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear WideSleeves; wear LongSleeves ]
                Gloves = [ wear Gloves ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Sash; wear Obi ] }
        Pending =
            { empty.Pending with
                Details = [ FloralPrint; FurTrimmed ] } }
