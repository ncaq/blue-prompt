/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kirino_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.KirinoSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Grey; White ]
                HairLength = Some LongHair
                Hairstyle = [ Braid; SingleBraid ]
                Ahoge = Some PlainAhoge
                EyewearOnHead = [ wear Goggles |> withWearing [ OnHead ] ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear WhistleAroundNeck ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear Bikini |> withColor Purple
                      wear Shirt |> withColor White |> withDetails [ SeeThrough ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Details = [ SeeThrough ] } }
