/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yuzu_(maid)_(blue_archive) -yuzu_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.YuzuMaid

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MaidOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail; HairPulledBack ]
                Bangs = [ Forehead ]
                Headwear = [ wear MaidHeaddress ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Apron |> withColor White |> withDetails [ Frilled ]
                      wear Dress |> withColor Black
                      wear MaidApron ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves; wear PuffySleeves; wear PuffyShortSleeves ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ]
                Details = [ Frilled ] } }
