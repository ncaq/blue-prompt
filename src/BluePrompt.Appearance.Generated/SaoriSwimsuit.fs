/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     saori_(swimsuit)_(blue_archive) -saori_(dress)_(blue_archive)
module BluePrompt.Appearance.Generated.SaoriSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Blue; Black ]
                HairColoring = [ MulticoloredHair; ColoredInnerHair ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Headwear = [ wear Hat |> withColor White; wear BaseballCap ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Camisole |> withColor Black ]
                ChestExposure = [ Cleavage ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Shorts |> withDetails [ Denim ] ] }
        Pending =
            { empty.Pending with
                Details = [ Denim ] } }
