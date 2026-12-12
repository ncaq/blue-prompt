/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shigure_(blue_archive) -shigure_(hot_spring)_(blue_archive)
module BluePrompt.Appearance.Generated.Shigure

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ WeaselGirl ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairLength = Some ShortHair
                Bangs = [ HairBetweenEyes ]
                Ears = [ AnimalEars; WeaselEars ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted WeaselTail ] } }
