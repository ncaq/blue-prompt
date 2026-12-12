/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     erina_(blue_archive)
module BluePrompt.Appearance.Generated.Erina

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey; Yellow ]
                HairLength = Some LongHair
                Headwear = [ wear Hat |> withDetails [ Fur ]; wear Papakha ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Black; wear Scarf |> withColor Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] } }
