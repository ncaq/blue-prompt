/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     fuyu_(blue_archive)
module BluePrompt.Appearance.Generated.Fuyu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Green ]
                HairLength = Some ShortHair }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole ] }
        Pending =
            { empty.Pending with
                Details = [ Striped ] } }
