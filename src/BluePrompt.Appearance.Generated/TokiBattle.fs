/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     toki_(armed)_(blue_archive) -toki_(bunny)_(blue_archive)
module BluePrompt.Appearance.Generated.TokiBattle

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bodysuit; wear Jacket |> withColor White ] } }
