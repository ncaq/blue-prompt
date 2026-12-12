/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     izuna_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.IzunaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ]
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Brown ]
                HairLength = Some ShortHair
                Ears = [ AnimalEars; FoxEars ]
                EarTraits = [ AnimalEarFluff; ColoredInnerAnimalEars ]
                Headwear = [ wear VisorCap ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf ] }
        Chest =
            { empty.Chest with
                BreastSize = Some MediumBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withDetails [ Striped ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted FoxTail ]
                Bottoms = [ wear Shorts |> withDetails [ Denim ] ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang ] }
        Pending =
            { empty.Pending with
                Details = [ Striped; Denim ] } }
