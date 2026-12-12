/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     minori_(blue_archive)
module BluePrompt.Appearance.Generated.Minori

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Headwear = [ wear Helmet |> withColor White; wear HardHat ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
