/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     moe_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.MoeSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Headwear = [ wear Hood ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear Bikini |> withColor Black
                      wear Hoodie |> withColor Blue |> withDetails [ Cropped ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Belly = { BellyExposure = [ Navel; Midriff ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear BikiniBottom |> withDetails [ SideTie ] ] } }
