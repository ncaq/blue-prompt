/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     iroha_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.IrohaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                HairTexture = [ FluffyHair ]
                Headwear = [ wear Hat; wear StrawHat; wear SunHat ]
                HatOrnaments = [ wear HatFlower ]
                HairOrnaments = [ wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Grey ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear OnePieceSwimsuit |> withColor Pink |> withDetails [ Frilled ] ] }
        Legs =
            { empty.Legs with
                LegAccessories = [ wear ThighStrap |> withDetails [ Frilled ] ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled; Cutout; SideCutout ] } }
