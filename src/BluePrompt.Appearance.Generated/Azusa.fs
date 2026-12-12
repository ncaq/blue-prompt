/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     azusa_(blue_archive) -azusa_(racing)_(blue_archive) -azusa_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Azusa

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Back =
            { empty.Back with
                Wings = [ tinted White Wings; untinted FeatheredWings ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
