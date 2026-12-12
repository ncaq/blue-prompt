/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     fubuki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.FubukiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Blue ]
                HairColoring = [ MulticoloredHair ]
                HairLength = Some ShortHair
                Hairstyle = [ HairBun; DoubleBun ]
                Ahoge = Some AntennaHair
                Headwear = [ wear VisorCap ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear WhistleAroundNeck ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear OnePieceSwimsuit |> withColor White
                      wear SchoolSwimsuit
                      wear Jacket |> withColor White |> withDetails [ Open ] ] }
        Belongings = [ untinted SwimRing ]
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
