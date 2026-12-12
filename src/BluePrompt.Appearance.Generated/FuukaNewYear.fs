/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     fuuka_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.FuukaNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ HairOnHorn; HairBun ]
                Horns = [ untinted Horns; untinted DemonHorns ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono |> withColor Pink ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves; wear WideSleeves ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Sash; wear Obi ] } }
