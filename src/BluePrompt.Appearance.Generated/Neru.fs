/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     neru_(blue_archive) -neru_(bunny)_(blue_archive) -neru_(school_uniform)_(blue_archive)
module BluePrompt.Appearance.Generated.Neru

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Orange ]
                HairLength = Some ShortHair
                Hairstyle = [ Braid; SingleBraid ]
                Ahoge = Some PlainAhoge }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Jacket ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye ] } }
