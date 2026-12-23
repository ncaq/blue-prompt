/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mashiro_(blue_archive) -mashiro_(swimsuit)_(blue_archive) -hasumi_(blue_archive)
module BluePrompt.Appearance.Generated.Mashiro

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SailorUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red WingedHalo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { Collar = [ wear SailorCollar ]
              Neckwear = [ wear Choker ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black FeatheredWings ]
                WingTraits = [ LowWings ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                ArmAccessories = [ wear Armband ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Black |> withDetails [ Pleated ] ] } }
