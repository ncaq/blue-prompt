/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yuzu_(armed)_(blue_archive) -yuzu_(maid)_(blue_archive)
module BluePrompt.Appearance.Generated.YuzuBattle

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Bangs = [ Forehead ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bodysuit |> withColor Red ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ] } }
