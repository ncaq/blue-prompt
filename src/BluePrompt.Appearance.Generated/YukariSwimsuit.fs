/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yukari_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.YukariSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang; SkinFang ] }
        Pending =
            { empty.Pending with
                Details = [ ORing ] } }
