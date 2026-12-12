/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     koharu_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.KoharuSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails; LowTwintails ]
                HairOrnaments = [ wear HairBow ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black |> withDetails [ Print ] ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings; untinted FeatheredWings ]
                WingTraits = [ LowWings ] }
        Belly = { BellyExposure = [ Navel ] }
        Special =
            { empty.Special with
                InhumanParts = [ HeadWings ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Black ]
                Details = [ FloralPrint ] } }
