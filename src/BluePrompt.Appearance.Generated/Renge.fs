/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     renge_(blue_archive) -renge_(swimsuit)_(blue_archive) -kikyou_(blue_archive)
module BluePrompt.Appearance.Generated.Renge

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Horns = [ tinted Black SingleHorn ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Collar = [ wear SailorCollar |> withColor Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts }
        Waist =
            { empty.Waist with
                Tail = [ untinted DragonTail ]
                Bottoms = [ wear Skirt ] }
        Special =
            { empty.Special with
                Makeup = [ untinted Makeup ] } }
