/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     noa_(pajamas)_(blue_archive)
module BluePrompt.Appearance.Generated.NoaPajama

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear PajamasOutfit |> withColor White ] }
        Head =
            { empty.Head with
                Halo = [ tinted White Halo; untinted MechanicalHalo ]
                HairColor = [ White; Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
