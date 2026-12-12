/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kei_(student)_(blue_archive)
module BluePrompt.Appearance.Generated.Kei

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo; untinted RectangularHalo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes; DoublePartedBangs ]
                HairOrnaments = [ wear Hairband |> withColor Black ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Blue ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket |> withColor White; wear Shirt |> withColor White ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs ] }
        Special =
            { empty.Special with
                Pupils = [ untinted RingedEyes ] } }
