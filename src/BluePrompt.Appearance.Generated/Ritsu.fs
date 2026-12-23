/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ritsu_(blue_archive) -miyo_(blue_archive) -fuyu_(blue_archive)
module BluePrompt.Appearance.Generated.Ritsu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Green ]
                HairLength = Some ShortHair
                Ahoge = Some PlainAhoge }
        Face = { empty.Face with EyeColor = [ Green ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Black |> withDetails [ Striped ] ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White |> withDetails [ Collared ]; wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Pending =
            { empty.Pending with
                Details = [ Striped ] } }
