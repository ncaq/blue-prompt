/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     nagisa_(blue_archive) -nagisa_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Nagisa

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress ] }
        Back =
            { empty.Back with
                Wings = [ tinted White Wings; untinted FeatheredWings ] } }
