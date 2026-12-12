/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kotone_(blue_archive)
module BluePrompt.Appearance.Generated.Kotone

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Grey ]
                HairLength = Some ShortHair
                HeadGear = [ wear Headphones ] }
        Face =
            { empty.Face with
                FaceWear = [ wear RoundGlasses; wear Glasses ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear OnePieceSwimsuit |> withColor White
                      wear Shrug |> withColor White |> withDetails [ Hooded ] ]
                ChestExposure = [ Cleavage ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted FishTail; untinted CetaceanTail ] }
        Special =
            { empty.Special with
                InhumanParts = [ Fins ] } }
