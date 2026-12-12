/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hasumi_(track)_(blue_archive) -hasumi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.HasumiTrack

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear GymUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Bangs = [ HairBetweenEyes ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastSize = Some HugeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Jacket; wear Shirt |> withColor White; wear TrackJacket ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings; untinted FeatheredWings ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Shorts ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye ] } }
