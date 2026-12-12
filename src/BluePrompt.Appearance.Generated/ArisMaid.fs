/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     aris_(maid)_(blue_archive) -aris_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.ArisMaid

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MaidOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo; untinted RectangularHalo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Bangs = [ PartedBangs ]
                Headwear = [ wear MaidHeaddress ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Apron |> withColor White |> withDetails [ Frilled ]
                      wear MaidApron
                      wear Dress |> withColor Black ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves; wear PuffySleeves; wear PuffyShortSleeves ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled ] } }
