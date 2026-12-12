/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kanna_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.KannaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DogGirl ]
                OutfitStyle = [ wear SwimsuitOutfit; wear HighlegOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Bangs = [ HairOverOneEye ]
                Ears = [ AnimalEars; DogEars ]
                EarTraits = [ AnimalEarFluff; ExtraEars ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear WhistleAroundNeck ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear OnePieceSwimsuit |> withColor White |> withDetails [ Highleg ]
                      wear CompetitionSwimsuit
                      wear Jacket ] }
        Belly = { BellyExposure = [ CoveredNavel ] }
        Special =
            { empty.Special with
                Fangs = [ SharpTeeth ] } }
