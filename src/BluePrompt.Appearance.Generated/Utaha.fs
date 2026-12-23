/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     utaha_(blue_archive) -utaha_(cheer_squad)_(blue_archive) -hibiki_(blue_archive)
module BluePrompt.Appearance.Generated.Utaha

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairLength = Some VeryLongHair
                HeadGear = [ wear FloatingHeadgear ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
