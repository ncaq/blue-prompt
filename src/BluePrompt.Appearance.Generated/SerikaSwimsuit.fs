/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     serika_(swimsuit)_(blue_archive) -serika_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.SerikaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ CatGirl ]
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ears = [ AnimalEars; CatEars ]
                EarTraits = [ AnimalEarFluff; ExtraEars ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders; OffShoulders ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black |> withDetails [ Frilled; OffShoulder ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled ] } }
