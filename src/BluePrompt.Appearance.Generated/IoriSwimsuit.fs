/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     iori_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.IoriSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Skin = Some DarkSkin
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Bangs = [ HairOverOneEye ]
                Ears = [ PointyEars ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Tail = [ tinted Black Tail; untinted DemonTail; untinted SharpTail ]
                Bottoms = [ wear BikiniBottom |> withDetails [ MultiStrapped ] ] }
        Legs =
            { empty.Legs with
                LegAccessories = [ wear ThighStrap ] } }
