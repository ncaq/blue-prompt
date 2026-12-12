/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hifumi_(swimsuit)_(blue_archive) -hifumi_(racing)_(blue_archive)
module BluePrompt.Appearance.Generated.HifumiSwimsuit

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
                Hairstyle = [ Twintails; LowTwintails ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor White |> withDetails [ Frilled; RibbonTrimmed ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled; RibbonTrimmed ] } }
