/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     koyuki_(blue_archive) -koyuki_(pajamas)_(blue_archive)
module BluePrompt.Appearances.Koyuki

open BluePrompt.Appearance

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Bangs = [ HairBetweenEyes ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket; wear Shirt ] } }
