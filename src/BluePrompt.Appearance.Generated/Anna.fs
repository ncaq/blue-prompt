/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     anna_(blue_archive) -erina_(blue_archive)
module BluePrompt.Appearance.Generated.Anna

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Headwear = [ wear Hat ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Shirt |> withColor White; wear Jacket; wear Sweater |> withColor Red ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Shorts ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose ] } }
