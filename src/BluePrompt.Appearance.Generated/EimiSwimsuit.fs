/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     eimi_(swimsuit)_(blue_archive) -eimi_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.EimiSwimsuit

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
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                EyewearOnHead =
                    [ wear Goggles |> withWearing [ OnHead ]
                      wear SkiGoggles |> withWearing [ OnHead ] ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf |> withColor White ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear Bikini |> withColor Black
                      wear Jacket |> withColor Pink |> withDetails [ Open ] ]
                ChestExposure = [ Cleavage ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
