/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kirara_(blue_archive)
module BluePrompt.Appearance.Generated.Kirara

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear Gyaru ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ HairBun; DoubleBun ]
                Horns = [ untinted Horns ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black; wear Necklace ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White ]
                ChestExposure = [ Cleavage ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Black ] }
        Legs =
            { empty.Legs with
                LegAccessories = [ wear ThighStrap ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang ]
                Makeup = [ untinted LongFingernails ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ] } }
