/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     airi_(band)_(blue_archive)
module BluePrompt.Appearance.Generated.AiriBand

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Black; Brown; Pink ]
                HairLength = Some LongHair
                Ears = [ AnimalEars ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Shirt |> withColor White
                      wear Jacket |> withColor Blue |> withDetails [ Open ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor White |> withDetails [ Pleated ] ] }
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
