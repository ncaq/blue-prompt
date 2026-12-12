/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     izuna_(blue_archive) -izuna_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Izuna

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Brown ]
                HairLength = Some ShortHair
                Ears = [ AnimalEars; FoxEars ]
                EarTraits = [ AnimalEarFluff; ColoredInnerAnimalEars ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted FoxTail ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang ] } }
