/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     juri_(blue_archive) -juri_(part-time)_(blue_archive)
module BluePrompt.Appearance.Generated.Juri

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Pink; Black ]
                HairLength = Some LongHair
                Hairstyle = [ HairOnHorn ]
                Bangs = [ HairBetweenEyes ]
                Ears = [ PointyEars ]
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Apron ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
