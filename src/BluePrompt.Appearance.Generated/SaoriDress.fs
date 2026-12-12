/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     saori_(dress)_(blue_archive) -saori_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.SaoriDress

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Black; Blue ]
                HairColoring = [ MulticoloredHair; ColoredInnerHair ]
                HairLength = Some LongHair }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor White ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor White |> withDetails [ Strapless ] ]
                ChestExposure = [ Cleavage ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White; wear ElbowGloves ] }
        Pending =
            { empty.Pending with
                Details = [ Strapless ] } }
