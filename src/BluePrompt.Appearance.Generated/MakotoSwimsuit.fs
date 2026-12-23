/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     makoto_(swimsuit)_(blue_archive) -satsuki_(blue_archive)
module BluePrompt.Appearance.Generated.MakotoSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Grey ]
                HairLength = Some VeryLongHair
                Hairstyle = [ Ponytail ]
                Bangs = [ HairOverOneEye ]
                Ears = [ PointyEars ]
                Horns =
                    [ tinted Black DemonHorns
                      tinted Black MultipleHorns
                      tinted Black CurvedHorns ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Bikini |> withColor White |> withDetails [ ORing ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Details = [ ORing ] } }
