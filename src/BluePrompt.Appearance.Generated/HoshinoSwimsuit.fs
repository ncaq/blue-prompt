/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hoshino_(swimsuit)_(blue_archive) -hoshino_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.HoshinoSwimsuit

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
                Ahoge = Some PlainAhoge
                HairOrnaments = [ wear HairOrnament; wear HairBobbles ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Face =
            { empty.Face with
                EyeColor = [ Blue; Yellow ]
                EyeColoring = [ Heterochromia ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor White |> withDetails [ Frilled ]; wear Jacket ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled ] } }
