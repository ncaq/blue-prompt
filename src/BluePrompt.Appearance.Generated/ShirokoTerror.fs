/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shiroko_terror_(blue_archive)
module BluePrompt.Appearance.Generated.ShirokoTerror

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ WolfGirl ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Ahoge = Some PlainAhoge
                Bangs = [ HairBetweenEyes ]
                Ears = [ AnimalEars; WolfEars ]
                EarTraits = [ AnimalEarFluff; ExtraEars ]
                HairOrnaments = [ wear HairOrnament; wear CrossHairOrnament ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress ]
                ChestExposure = [ Cleavage ] }
        Special =
            { empty.Special with
                Pupils = [ untinted MismatchedPupils ] } }
