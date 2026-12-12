/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     serina_(blue_archive) -serina_(christmas)_(blue_archive)
module BluePrompt.Appearance.Generated.Serina

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Pink ]
                Hairstyle = [ OneSideUp ]
                Headwear = [ wear Hat; wear NurseCap ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] } }
