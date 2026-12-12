/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     asuna_(blue_archive) -asuna_(bunny)_(blue_archive) -asuna_(school_uniform)_(blue_archive)
module BluePrompt.Appearance.Generated.Asuna

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Bangs = [ HairOverOneEye ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                ChestExposure = [ Cleavage ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleOnBreast ] } }
