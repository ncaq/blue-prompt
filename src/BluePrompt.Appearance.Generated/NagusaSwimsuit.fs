/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     nagusa_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.NagusaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted White Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                HairOrnaments = [ wear HairOrnament; wear SnowflakeHairOrnament ] }
        Face =
            { empty.Face with
                EyeShape = [ ColoredEyelashes ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor White ] }
        Belly = { BellyExposure = [ Navel ] } }
