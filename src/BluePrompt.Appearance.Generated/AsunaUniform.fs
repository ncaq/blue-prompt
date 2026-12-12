/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     asuna_(school_uniform)_(blue_archive) -asuna_(bunny)_(blue_archive)
module BluePrompt.Appearance.Generated.AsunaUniform

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Bangs = [ HairOverOneEye ]
                HairOrnaments = [ wear HairRibbon; wear HairScrunchie ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker; wear Bowtie ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White ] }
        Arms =
            { empty.Arms with
                ArmAccessories = [ wear WristScrunchie ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Black |> withDetails [ Pleated ] ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Blue; wear Ribbon ] } }
