/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     seia_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.SeiaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ]
                OutfitStyle = [ wear SwimsuitOutfit; wear HighlegOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ SidePonytail ]
                Ears = [ AnimalEars; FoxEars ]
                EarTraits = [ AnimalEarFluff; ExtraEars ]
                Headwear = [ wear VisorCap |> withColor Yellow ] }
        Face =
            { empty.Face with
                FaceWear = [ wear Sunglasses; wear TintedEyewear ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear OnePieceSwimsuit |> withColor White |> withDetails [ Highleg ]
                      wear Jacket |> withColor Yellow ] }
        Belly = { BellyExposure = [ CoveredNavel ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted FoxTail ] }
        Pending =
            { empty.Pending with
                Details = [ Cutout ] } }
