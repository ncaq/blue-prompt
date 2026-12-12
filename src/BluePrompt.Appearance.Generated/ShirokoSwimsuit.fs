/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shiroko_(swimsuit)_(blue_archive) -shiroko_(cycling)_(blue_archive)
module BluePrompt.Appearance.Generated.ShirokoSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit |> withDetails [ Multicolored ] ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some MediumHair
                Hairstyle = [ Ponytail ]
                Ears = [ AnimalEars; WolfEars ]
                EarTraits = [ AnimalEarFluff; ExtraEars ]
                HairOrnaments = [ wear HairOrnament; wear CrossHairOrnament ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some MediumBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear OnePieceSwimsuit |> withColor Black; wear CompetitionSwimsuit ] }
        Belly = { BellyExposure = [ CoveredNavel ] }
        Special =
            { empty.Special with
                Pupils = [ untinted MismatchedPupils ] } }
