/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     chihiro_(blue_archive)
module BluePrompt.Appearance.Generated.Chihiro

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                FaceWear = [ wear Glasses; wear SemiRimlessGlasses ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Jacket ] } }
