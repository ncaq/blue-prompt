/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     serika_(new_year)_(blue_archive) -serika_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.SerikaNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ CatGirl ]
                OutfitStyle = [ wear JapaneseClothes; wear MikoOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Ears = [ AnimalEars; CatEars ]
                EarTraits = [ AnimalEarFluff ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono |> withColor White ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear WideSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Hakama |> withColor Red; wear Skirt; wear HakamaSkirt ] } }
