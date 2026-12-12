/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     toki_(blue_archive) -toki_(bunny)_(blue_archive) -toki_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.Toki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Headwear = [ wear MaidHeaddress ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ] } }
