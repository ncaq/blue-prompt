/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hiyori_(blue_archive) -hiyori_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Hiyori

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairLength = Some LongHair
                Hairstyle = [ SidePonytail ]
                Bangs = [ HairOverOneEye ]
                Headwear = [ wear Hat ]
                HairOrnaments = [ wear HairOrnament ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] } }
