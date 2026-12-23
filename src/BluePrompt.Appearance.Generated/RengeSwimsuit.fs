/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     renge_(swimsuit)_(blue_archive) -kikyou_(blue_archive) -yukari_(blue_archive)
module BluePrompt.Appearance.Generated.RengeSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DragonGirl ]
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Horns = [ untinted SingleHorn; untinted DragonHorns ]
                HairOrnaments = [ wear Hairband ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                Tops = [ wear Bikini |> withColor Yellow ] }
        Belly = { BellyExposure = [ Navel; Midriff ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted DragonTail ]
                Bottoms = [ wear Shorts |> withDetails [ Denim ] ] }
        Pending =
            { empty.Pending with
                Details = [ Denim; ORing ] } }
