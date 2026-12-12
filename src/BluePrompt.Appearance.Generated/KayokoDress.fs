/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kayoko_(dress)_(blue_archive) -kayoko_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.KayokoDress

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Grey Halo ]
                HairColor = [ Black; White ]
                HairColoring = [ MulticoloredHair; TwoToneHair ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                Horns = [ tinted Black Horns; untinted DemonHorns ] }
        Face =
            { empty.Face with
                EyeColor = [ Red ]
                Earrings = [ wear EarPiercing ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Black; wear Jacket ]
                ChestExposure = [ Collarbone ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings ] }
        Pending =
            { empty.Pending with
                Items = [ wear Piercing ] } }
