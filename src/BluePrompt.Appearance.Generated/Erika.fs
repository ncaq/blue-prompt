/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     erika_(blue_archive) -kirara_(blue_archive)
module BluePrompt.Appearance.Generated.Erika

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some ShortHair
                Horns = [ tinted Black DemonHorns ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor Black ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted DemonTail ]
                Bottoms = [ wear Skirt |> withColor Black ] }
        Pending =
            { empty.Pending with
                States = [ ClothesAroundWaist ] } }
