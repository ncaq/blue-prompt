/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hifumi_(blue_archive) -hifumi_(racing)_(blue_archive) -hifumi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Hifumi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails; LowTwintails ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
