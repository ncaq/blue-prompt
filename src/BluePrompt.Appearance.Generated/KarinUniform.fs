/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     karin_(school_uniform)_(blue_archive) -karin_(bunny)_(blue_archive) -asuna_(blue_archive)
module BluePrompt.Appearance.Generated.KarinUniform

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Skin = Some DarkSkin
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Black ]
                HairLength = Some VeryLongHair }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops =
                    [ wear Shirt |> withColor White |> withDetails [ Collared ]
                      wear Cardigan |> withColor Blue ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withDetails [ Pleated ] ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ] } }
