/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     azusa_(racing)_(blue_archive) -azusa_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.AzusaRacing

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear RaceQueen ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Jacket |> withColor Red; wear Bandeau |> withColor Black ] }
        Back =
            { empty.Back with
                Wings = [ tinted White Wings; untinted FeatheredWings ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs; wear AsymmetricalLegwear; wear MismatchedLegwear ] } }
