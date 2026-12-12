/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     utaha_(cheer_squad)_(blue_archive)
module BluePrompt.Appearance.Generated.UtahaCheerSquad

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DogGirl ]
                OutfitStyle = [ wear MillenniumCheerleaderOutfit; wear Cheerleader ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple; Black ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Ears = [ AnimalEars; DogEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves |> withColor White ] } }
