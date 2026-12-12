/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hare_(camp)_(blue_archive)
module BluePrompt.Appearance.Generated.HareCamp

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Headwear = [ wear Hat |> withColor White ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf |> withColor Black ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket |> withColor Green |> withDetails [ Open ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose ] }
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
