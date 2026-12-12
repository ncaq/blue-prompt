/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     noa_(blue_archive) -noa_(pajamas)_(blue_archive)
module BluePrompt.Appearance.Generated.Noa

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo; untinted MechanicalHalo ]
                HairColor = [ White ]
                HairLength = Some LongHair }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Jacket; wear Shirt ] } }
