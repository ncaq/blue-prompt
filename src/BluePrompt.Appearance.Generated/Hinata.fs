/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hinata_(blue_archive) -hinata_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Hinata

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear NunOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Bangs = [ HairOverOneEye ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] } }
