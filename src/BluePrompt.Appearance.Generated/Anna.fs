/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     anna_(blue_archive)
module BluePrompt.Appearance.Generated.Anna

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Headwear = [ wear Hat |> withDetails [ Fur ]; wear Papakha ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose ] } }
