/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     seia_(blue_archive) -seia_(swimsuit)_(blue_archive)
module BluePrompt.Appearances.Seia

open BluePrompt.Appearance

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Bangs = [ Forehead ]
                Ears = [ AnimalEars; FoxEars ]
                EarTraits = [ AnimalEarFluff; ExtraEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Dress |> withColor White ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear DetachedSleeves ] } }
