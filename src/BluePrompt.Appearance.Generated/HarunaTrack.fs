/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     haruna_(track)_(blue_archive) -haruna_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.HarunaTrack

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear GymUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                EyewearOnHead = [ wear Glasses |> withWearing [ OnHead ] ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear GymShirt; wear Jacket ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings; untinted DemonWings ]
                WingTraits = [ SingleWing ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail ]
                Bottoms = [ wear Buruma |> withColor Red ] } }
