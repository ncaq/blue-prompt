/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     serina_(christmas)_(blue_archive)
module BluePrompt.Appearance.Generated.SerinaChristmas

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SantaCostume ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Pink ]
                Hairstyle = [ HairBun; SingleSideBun ]
                Headwear = [ wear Hat |> withColor Red; wear Beret ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Capelet |> withColor Red ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves |> withColor Black ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor Black ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ]
                Details = [ FurTrimmed ] } }
