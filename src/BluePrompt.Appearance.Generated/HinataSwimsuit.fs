/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hinata_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.HinataSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Bangs = [ HairOverOneEye ]
                Headwear = [ wear Hat; wear SunHat ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear OnePieceSwimsuit |> withColor White; wear Bikini ]
                ChestExposure = [ Cleavage ] } }
