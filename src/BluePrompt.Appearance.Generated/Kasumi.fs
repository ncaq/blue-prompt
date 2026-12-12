/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kasumi_(blue_archive) -kasumi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Kasumi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Ahoge = Some PlainAhoge
                Bangs = [ HairIntakes ]
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Shirt |> withColor Red |> withDetails [ Collared ]
                      wear LabCoat
                      wear Coat |> withColor White ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves; wear SleevesPastWrists; wear SleevesPastFingers ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail ]
                Bottoms = [ wear Shorts ] } }
