/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shiroko_(cycling)_(blue_archive) -shiroko_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.ShirokoRiding

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear CyclingUniform ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some MediumHair
                Ears = [ AnimalEars; WolfEars ]
                EarTraits = [ AnimalEarFluff; ExtraEars ]
                HairOrnaments = [ wear HairOrnament; wear CrossHairOrnament ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear BikeJersey ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ]
                Gloves = [ wear Gloves |> withColor Green ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear BikeShorts ] }
        Special =
            { empty.Special with
                Pupils = [ untinted MismatchedPupils ] } }
