/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     junko_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.JunkoNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DemonGirl ]
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ears = [ PointyEars ]
                Horns = [ tinted Black Horns; untinted DemonHorns ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono |> withColor Yellow ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear WideSleeves; wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Hakama; wear Skirt; wear HakamaSkirt ] }
        Belongings = [ untinted Food ] }
