/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     rumi_(blue_archive)
module BluePrompt.Appearance.Generated.Rumi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes; CrossedBangs ]
                Ears = [ AnimalEars; FoxEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] } }
