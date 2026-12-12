/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     akane_(school_uniform)_(blue_archive) -akane_(bunny)_(blue_archive)
module BluePrompt.Appearance.Generated.AkaneUniform

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Brown Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear HairScrunchie ] }
        Face =
            { empty.Face with
                EyeColor = [ Brown ]
                FaceWear = [ wear Glasses ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie |> withColor Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Cardigan |> withColor Brown ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withDetails [ Pleated ] ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Blue ] } }
