/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hiyori_(blue_archive) -hiyori_(swimsuit)_(blue_archive) -misaki_(blue_archive)
module BluePrompt.Appearance.Generated.Hiyori

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Aqua ]
                HairLength = Some LongHair
                Hairstyle = [ SidePonytail ]
                Bangs = [ HairOverOneEye ]
                Headwear = [ wear Hat ]
                HairOrnaments = [ wear Hairclip ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
