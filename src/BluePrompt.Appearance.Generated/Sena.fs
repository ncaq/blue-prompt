/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     sena_(blue_archive) -sena_(casual)_(blue_archive)
module BluePrompt.Appearance.Generated.Sena

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some ShortHair
                Hairstyle = [ Braid ]
                Horns = [ untinted Horns; untinted DemonHorns ]
                Headwear = [ wear Hat; wear NurseCap ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] } }
