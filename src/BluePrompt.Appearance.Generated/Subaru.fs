/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     subaru_(blue_archive)
module BluePrompt.Appearance.Generated.Subaru

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ] } }
