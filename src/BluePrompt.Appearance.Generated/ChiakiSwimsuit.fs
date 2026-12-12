/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     chiaki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.ChiakiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ HairBun ]
                Ears = [ PointyEars ]
                Horns = [ tinted Black Horns; untinted DemonHorns; untinted CurvedHorns ]
                HairOrnaments = [ wear HairScrunchie; wear HairOrnament ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some MediumBreasts
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear Bikini |> withColor White |> withDetails [ ORing ]
                      wear Shrug |> withDetails [ Fishnet ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Belongings = [ untinted Camera ]
        Pending =
            { empty.Pending with
                Details = [ ORing ] } }
