/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     fuyu_(blue_archive) -miyo_(blue_archive)
module BluePrompt.Appearance.Generated.Fuyu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Green ]
                HairLength = Some ShortHair
                Hairstyle = [ WolfCut ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withDetails [ Striped ] ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
        Special =
            { empty.Special with
                Moles = [ MoleUnderEye ] }
        Pending =
            { empty.Pending with
                Details = [ Striped ] } }
