/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kazusa_(blue_archive) -kazusa_(band)_(blue_archive)
module BluePrompt.Appearance.Generated.Kazusa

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
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Jacket ] } }
