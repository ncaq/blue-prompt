/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     urara_(blue_archive)
module BluePrompt.Appearance.Generated.Urara

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Blue ]
                HairLength = Some LongHair
                Ahoge = Some PlainAhoge
                Headwear = [ wear Hat |> withColor Green; wear Beret ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Capelet |> withColor Green; wear Shirt ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Green ] } }
