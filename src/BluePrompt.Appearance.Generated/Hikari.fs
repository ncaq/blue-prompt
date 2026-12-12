/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hikari_(blue_archive)
module BluePrompt.Appearance.Generated.Hikari

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Green ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ears = [ PointyEars ]
                Headwear = [ wear Hat ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves |> withColor White ] }
        Waist =
            { empty.Waist with
                Tail = [ tinted Black Tail; untinted DemonTail ]
                Bottoms = [ wear Skirt ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor White ] } }
