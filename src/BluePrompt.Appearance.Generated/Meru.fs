/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     meru_(blue_archive)
module BluePrompt.Appearance.Generated.Meru

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Green ]
                HairLength = Some LongHair
                HairOrnaments = [ wear HairOrnament; wear Hairclip ] }
        Face =
            { empty.Face with
                EyeColor = [ Blue ]
                FaceWear = [ wear Glasses ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] } }
