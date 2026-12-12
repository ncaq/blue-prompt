/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kisaki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.KisakiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Grey Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Braid; SideBraid ]
                HairOrnaments = [ wear HairOrnament; wear ButterflyHairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Grey ]
                FaceWear = [ wear Sunglasses ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black ] }
        Belly = { BellyExposure = [ Navel; Midriff ] } }
