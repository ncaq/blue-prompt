/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     saki_(blue_archive) -saki_(swimsuit)_(blue_archive) -miyako_(blue_archive)
module BluePrompt.Appearance.Generated.Saki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Purple ]
                HairLength = Some ShortHair
                Headwear = [ wear Helmet ] } }
