/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     neru_(school_uniform)_(blue_archive) -neru_(bunny)_(blue_archive)
module BluePrompt.Appearance.Generated.NeruUniform

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Black Halo ]
                HairColor = [ Orange ]
                HairLength = Some LongHair
                Hairstyle = [ Braid; SingleBraid ]
                Ahoge = Some PlainAhoge }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye ] }
        Pending =
            { empty.Pending with
                States = [ ClothesAroundWaist ] } }
