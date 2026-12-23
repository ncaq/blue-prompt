/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yuzu_(maid)_(blue_archive) -yuzu_(armed)_(blue_archive) -aris_(blue_archive)
module BluePrompt.Appearance.Generated.YuzuMaid

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MaidOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Red ]
                HairLength = Some VeryLongHair
                Hairstyle = [ HairPulledBack; Ponytail ]
                Bangs = [ Forehead ]
                Headwear = [ wear MaidHeaddress ]
                HairOrnaments = [ wear HairBow ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear MaidApron |> withColor White |> withDetails [ Frilled ]
                      wear Dress |> withColor Black ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear PuffyShortSleeves ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Blue; wear Ribbon ]
                Details = [ Frilled ] } }
