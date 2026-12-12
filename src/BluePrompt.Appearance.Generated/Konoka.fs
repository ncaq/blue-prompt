/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     konoka_(blue_archive)
module BluePrompt.Appearance.Generated.Konoka

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Grey Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair }
        Face =
            { empty.Face with
                EyeColor = [ Grey ]
                FaceWear =
                    [ wear Mask |> withColor White |> withWearing [ PulledDown ]; wear MouthMask ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor Blue; wear Jacket; wear HawaiianShirt ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
