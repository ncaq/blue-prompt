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
                FaceWear = [ wear MouthMask |> withColor White |> withWearing [ PulledDown ] ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear HawaiianShirt |> withColor Blue; wear Jacket ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
