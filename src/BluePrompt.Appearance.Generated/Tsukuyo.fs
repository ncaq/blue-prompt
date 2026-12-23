/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tsukuyo_(blue_archive) -tsukuyo_(dress)_(blue_archive) -izuna_(blue_archive)
module BluePrompt.Appearance.Generated.Tsukuyo

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ RabbitGirl ]
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairColoring = [ MulticoloredHair ]
                HairLength = Some LongHair
                Bangs = [ HairOverOneEye ]
                Ears = [ LopRabbitEars ]
                EarTraits = [ FloppyEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf |> withColor Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts } }
