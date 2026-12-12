/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     aris_(blue_archive) -aris_(maid)_(blue_archive) -aris_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.Aris

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo; untinted RectangularHalo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ OneSideUp ]
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear Hairband ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt; wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
