/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mina_(blue_archive) -kisaki_(blue_archive)
module BluePrompt.Appearance.Generated.Mina

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Green ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Bangs = [ HairOverOneEye ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Black ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White; wear Coat ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Pants ] } }
