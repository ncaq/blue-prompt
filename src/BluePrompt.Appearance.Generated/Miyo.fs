/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     miyo_(blue_archive)
module BluePrompt.Appearance.Generated.Miyo

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                HairOrnaments = [ wear HairBow; wear HairRibbon ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor White |> withDetails [ Striped ]; wear Ribbon ]
                Details = [ Striped ] } }
