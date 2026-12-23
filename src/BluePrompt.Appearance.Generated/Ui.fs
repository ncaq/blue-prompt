/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ui_(blue_archive) -ui_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Ui

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some VeryLongHair
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear Hairband ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Cardigan ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Special =
            { empty.Special with
                Markings = [ BagsUnderEyes ] } }
