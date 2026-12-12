/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     karin_(blue_archive) -karin_(bunny)_(blue_archive) -karin_(school_uniform)_(blue_archive)
module BluePrompt.Appearance.Generated.Karin

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Skin = Some DarkSkin }
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] } }
