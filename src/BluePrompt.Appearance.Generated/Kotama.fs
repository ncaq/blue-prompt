/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kotama_(blue_archive) -kotama_(camp)_(blue_archive) -hare_(blue_archive)
module BluePrompt.Appearance.Generated.Kotama

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Ahoge = Some PlainAhoge
                HairOrnaments = [ wear HairOrnament ]
                HeadGear = [ wear Headphones ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ]
                FaceWear = [ wear SemiRimlessGlasses |> withColor Black ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt; wear Jacket ] } }
