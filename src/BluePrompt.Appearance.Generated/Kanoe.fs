/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kanoe_(blue_archive)
module BluePrompt.Appearance.Generated.Kanoe

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ TwoSideUp ]
                Bangs = [ HairOverOneEye ] }
        Face = { empty.Face with EyeColor = [ Brown ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Shirt |> withColor White
                      wear Dress |> withDetails [ Sleeveless ]
                      wear PinaforeDress ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves; wear NoSleeves ] } }
