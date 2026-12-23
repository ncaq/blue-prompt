/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yukari_(swimsuit)_(blue_archive) -kikyou_(blue_archive)
module BluePrompt.Appearance.Generated.YukariSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Purple ]
                HairLength = Some VeryLongHair
                Hairstyle = [ Ponytail ]
                HairOrnaments = [ wear HairFlower ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Bikini |> withColor Black |> withDetails [ ORing ] ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] }
        Legs =
            { empty.Legs with
                LegAccessories = [ wear ThighStrap ] }
        Special =
            { empty.Special with
                Fangs = [ SkinFang ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ]
                Details = [ ORing ] } }
