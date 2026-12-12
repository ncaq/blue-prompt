/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kotori_(blue_archive) -kotori_(cheer_squad)_(blue_archive)
module BluePrompt.Appearance.Generated.Kotori

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                HairLength = Some ShortHair
                Ahoge = Some PlainAhoge
                Ears = [ AnimalEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Red ]
                FaceWear =
                    [ wear Glasses |> withColor Black
                      wear TeardropFramedGlasses
                      wear SemiRimlessGlasses
                      wear UnderRimEyewear ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ] } }
