/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     wakamo_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.WakamoSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ]
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; FoxEars ]
                EarTraits = [ AnimalEarFluff ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor White ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted FoxTail ] } }
