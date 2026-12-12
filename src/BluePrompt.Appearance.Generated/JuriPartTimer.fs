/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     juri_(part-time)_(blue_archive)
module BluePrompt.Appearance.Generated.JuriPartTimer

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MaidOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                Ears = [ PointyEars ]
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Black; wear Apron ]
                ChestExposure = [ Cleavage ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ]
                ArmAccessories = [ wear WristCuffs ] } }
