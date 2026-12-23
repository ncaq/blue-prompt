/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yoshimi_(blue_archive) -yoshimi_(band)_(blue_archive) -natsu_(blue_archive)
module BluePrompt.Appearance.Generated.Yoshimi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ahoge = Some PlainAhoge }
        Face = { empty.Face with EyeColor = [ Brown ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket ] } }
