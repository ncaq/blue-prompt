/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     makoto_(blue_archive) -makoto_(swimsuit)_(blue_archive) -ibuki_(blue_archive)
module BluePrompt.Appearance.Generated.Makoto

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some VeryLongHair
                Bangs = [ HairOverOneEye ]
                Ears = [ PointyEars ]
                Horns = [ tinted Black DemonHorns; tinted Black MultipleHorns ]
                Headwear = [ wear Hat ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] } }
