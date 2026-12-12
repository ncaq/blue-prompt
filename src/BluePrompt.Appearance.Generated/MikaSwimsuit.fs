/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mika_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.MikaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor White |> withDetails [ Frilled ] ]
                ChestExposure = [ Cleavage ] }
        Back =
            { empty.Back with
                Wings = [ tinted White Wings; untinted FeatheredWings ]
                WingTraits = [ LowWings ]
                BackAccessories = [ wear WingOrnament ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled ] } }
