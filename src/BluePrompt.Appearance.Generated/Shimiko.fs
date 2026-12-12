/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shimiko_(blue_archive)
module BluePrompt.Appearance.Generated.Shimiko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Orange ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Ahoge = Some PlainAhoge }
        Face =
            { empty.Face with
                EyeColor = [ Blue ]
                FaceWear = [ wear Glasses ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Leotard |> withColor Black; wear Shrug ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] } }
