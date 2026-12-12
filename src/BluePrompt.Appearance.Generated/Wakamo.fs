/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     wakamo_(blue_archive) -wakamo_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Wakamo

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black; Red ]
                HairColoring = [ MulticoloredHair; ColoredInnerHair ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; FoxEars ]
                EarTraits = [ AnimalEarFluff ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted FoxTail ] } }
