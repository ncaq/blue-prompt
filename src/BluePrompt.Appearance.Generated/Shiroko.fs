/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shiroko_(blue_archive) -shiroko_(cycling)_(blue_archive) -shiroko_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Shiroko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; WolfEars ]
                EarTraits = [ AnimalEarFluff ]
                HairOrnaments = [ wear HairOrnament; wear CrossHairOrnament ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt; wear Jacket ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Special =
            { empty.Special with
                Pupils = [ untinted MismatchedPupils ] } }
