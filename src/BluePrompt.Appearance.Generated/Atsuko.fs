/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     atsuko_(blue_archive) -atsuko_(swimsuit)_(blue_archive) -saori_(blue_archive)
module BluePrompt.Appearance.Generated.Atsuko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Headwear = [ wear Hood ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket ] } }
