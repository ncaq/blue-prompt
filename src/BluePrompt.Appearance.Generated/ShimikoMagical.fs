/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shimiko_(magical)_(blue_archive)
module BluePrompt.Appearance.Generated.ShimikoMagical

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Orange ]
                HairLength = Some LongHair
                Hairstyle = [ Braid; TwinBraids ]
                Ahoge = Some PlainAhoge }
        Face =
            { empty.Face with
                EyeColor = [ Blue ]
                FaceWear = [ wear Glasses ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Neckerchief ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Leotard |> withColor Black; wear Shrug |> withColor Blue ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black; wear HalfGloves ] } }
