/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kirino_(blue_archive) -kirino_(swimsuit)_(blue_archive) -fubuki_(blue_archive)
module BluePrompt.Appearance.Generated.Kirino

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Hairstyle = [ TwinBraids ]
                Ahoge = Some PlainAhoge
                Headwear = [ wear Hat ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] } }
