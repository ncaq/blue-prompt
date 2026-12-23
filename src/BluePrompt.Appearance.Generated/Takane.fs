/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     takane_(blue_archive)
module BluePrompt.Appearance.Generated.Takane

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Red ]
                HairLength = Some VeryLongHair
                HairOrnaments = [ wear Hairband |> withColor Black ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket |> withColor White; wear Dress ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves |> withColor Black ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor White ] } }
