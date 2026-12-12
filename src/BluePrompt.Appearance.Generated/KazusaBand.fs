/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kazusa_(band)_(blue_archive)
module BluePrompt.Appearance.Generated.KazusaBand

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ CatGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Black; Pink ]
                HairColoring = [ MulticoloredHair; ColoredInnerHair; TwoToneHair ]
                HairLength = Some ShortHair
                Ears = [ AnimalEars; CatEars ]
                EarTraits = [ ExtraEars; ColoredInnerAnimalEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Red ]
                FaceWear = [ wear Mask; wear MouthMask ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor White ] }
        Pending =
            { empty.Pending with
                States = [ ClothesAroundWaist ] } }
