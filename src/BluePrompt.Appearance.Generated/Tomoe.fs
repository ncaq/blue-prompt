/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tomoe_(blue_archive) -tomoe_(qipao)_(blue_archive) -cherino_(blue_archive)
module BluePrompt.Appearance.Generated.Tomoe

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
