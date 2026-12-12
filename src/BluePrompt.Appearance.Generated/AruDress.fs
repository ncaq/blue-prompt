/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     aru_(dress)_(blue_archive) -aru_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.AruDress

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Face =
            { empty.Face with
                Earrings = [ wear PlainEarrings ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necklace ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Red ]
                ChestExposure = [ Cleavage ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ] } }
