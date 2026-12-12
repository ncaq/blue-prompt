/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     atsuko_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.AtsukoSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Headwear = [ wear Hat |> withColor White; wear SunHat ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor White |> withDetails [ Frilled ] ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled ] } }
