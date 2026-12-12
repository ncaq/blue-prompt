/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ayane_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.AyaneSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                Ears = [ PointyEars; AnimalEars ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ]
                FaceWear = [ wear Glasses |> withColor Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some MediumBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withDetails [ Striped ]; wear Jacket ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Shorts ] }
        Pending =
            { empty.Pending with
                Details = [ Striped ] } }
