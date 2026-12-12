/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     miyako_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.MiyakoSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ OffShoulders ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear OnePieceSwimsuit
                      |> withColor Blue
                      |> withDetails [ Frilled; OffShoulder ]
                      wear CasualOnePieceSwimsuit ] }
        Belly = { BellyExposure = [ CoveredNavel ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled ] } }
