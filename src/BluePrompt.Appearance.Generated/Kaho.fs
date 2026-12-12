/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kaho_(blue_archive)
module BluePrompt.Appearance.Generated.Kaho

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Bangs = [ HairOverOneEye ]
                Ears = [ AnimalEars; FoxEars ]
                EarTraits = [ ExtraEars ]
                HairOrnaments = [ wear Hairband ] }
        Face =
            { empty.Face with
                EyeShape = [ ThickEyebrows ]
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Kimono |> withDetails [ Sideless ] ]
                ChestExposure = [ Sideboob ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear DetachedSleeves ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderMouth ] } }
