/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kotama_(camp)_(blue_archive) -hare_(blue_archive) -maki_(blue_archive)
module BluePrompt.Appearance.Generated.KotamaCamp

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Ahoge = Some PlainAhoge
                HeadGear = [ wear Earmuffs ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ]
                FaceWear = [ wear SemiRimlessGlasses |> withColor Black ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf |> withColor White ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket |> withColor Yellow |> withDetails [ Open ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor Black ] }
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
