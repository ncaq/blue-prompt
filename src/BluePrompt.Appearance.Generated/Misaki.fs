/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     misaki_(blue_archive) -misaki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Misaki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                Headwear = [ wear Hood ] }
        Face = { empty.Face with EyeColor = [ Red ] } }
