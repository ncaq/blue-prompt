/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     reijo_(blue_archive)
module BluePrompt.Appearance.Generated.Reijo

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear ChineseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Hairstyle = [ HairBun; SingleSideBun ]
                Bangs = [ HairBetweenEyes ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Red; wear Qipao; wear Jacket ] }
        Legs =
            { empty.Legs with
                LegAccessories = [ wear ThighStrap ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye; MoleOnThigh ] } }
