/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     momiji_(blue_archive)
module BluePrompt.Appearance.Generated.Momiji

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Green ]
                HairLength = Some LongHair
                Headwear = [ wear Hood; wear AnimalHood ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Coat ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ]
                Details = [ FurTrimmed ] } }
