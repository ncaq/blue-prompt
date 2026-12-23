/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yoshimi_(band)_(blue_archive) -kazusa_(blue_archive) -natsu_(blue_archive)
module BluePrompt.Appearance.Generated.YoshimiBand

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ LowTwintails ]
                Ahoge = Some PlainAhoge
                HairOrnaments = [ wear HairRibbon ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White; wear Jacket |> withColor Red ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Pink |> withDetails [ Pleated ] ] }
        Pending =
            { empty.Pending with
                Items = [ wear Ribbon |> withColor Red ]
                States = [ OpenClothes ] } }
