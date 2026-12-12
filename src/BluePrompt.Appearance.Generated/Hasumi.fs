/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hasumi_(blue_archive) -hasumi_(track)_(blue_archive) -hasumi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Hasumi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings; untinted FeatheredWings ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye ] } }
