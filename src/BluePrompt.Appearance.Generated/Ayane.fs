/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ayane_(blue_archive) -ayane_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Ayane

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                Ears = [ PointyEars; AnimalEars; CatEars ]
                EarTraits = [ AnimalEarFluff ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                FaceWear = [ wear Glasses |> withColor Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
