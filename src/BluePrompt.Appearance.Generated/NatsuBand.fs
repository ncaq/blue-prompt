/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     natsu_(band)_(blue_archive) -kazusa_(blue_archive) -yoshimi_(blue_archive)
module BluePrompt.Appearance.Generated.NatsuBand

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ HairBun ]
                Ahoge = Some PlainAhoge }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Shirt |> withColor White
                      wear Jacket |> withColor Yellow |> withDetails [ Open ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Black |> withDetails [ Pleated ] ] }
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
