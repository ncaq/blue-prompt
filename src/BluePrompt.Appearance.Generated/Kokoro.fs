/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kokoro_(blue_archive)
module BluePrompt.Appearance.Generated.Kokoro

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Pink ]
                HairLength = Some ShortHair
                Hairstyle = [ HairBun ]
                Ahoge = Some PlainAhoge
                Bangs = [ HairIntakes ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] } }
