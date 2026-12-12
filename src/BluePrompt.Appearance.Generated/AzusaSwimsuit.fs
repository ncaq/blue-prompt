/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     azusa_(swimsuit)_(blue_archive) -azusa_(racing)_(blue_archive)
module BluePrompt.Appearance.Generated.AzusaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower |> withColor Purple ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necklace; wear BeadNecklace ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withDetails [ Frilled ] ] }
        Back =
            { empty.Back with
                Wings = [ tinted White Wings; untinted FeatheredWings ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry; wear Bow; wear Beads ]
                Details = [ Frilled ] } }
