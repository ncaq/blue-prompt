/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tsurugi_(blue_archive) -tsurugi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Tsurugi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo; untinted MeltingHalo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Ahoge = Some AntennaHair }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings ] } }
