/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     haruna_(new_year)_(blue_archive) -haruna_(track)_(blue_archive)
module BluePrompt.Appearance.Generated.HarunaNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Braid; HairBun ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings ]
                WingTraits = [ SingleWing ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear WideSleeves; wear LongSleeves ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Sash; wear Obi ] }
        Pending =
            { empty.Pending with
                Details = [ FurTrimmed; FloralPrint ] } }
