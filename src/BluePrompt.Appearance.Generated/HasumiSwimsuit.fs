/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hasumi_(swimsuit)_(blue_archive) -hasumi_(track)_(blue_archive)
module BluePrompt.Appearance.Generated.HasumiSwimsuit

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
                Bangs = [ HairBetweenEyes ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastSize = Some HugeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black ]
                ChestExposure = [ Cleavage; FullCleavage ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings; untinted FeatheredWings ]
                WingTraits = [ LowWings ] }
        Belly = { BellyExposure = [ Navel ] } }
