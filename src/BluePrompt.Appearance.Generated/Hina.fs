/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hina_(blue_archive) -hina_(dress)_(blue_archive) -hina_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Hina

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DemonGirl ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Ahoge = Some PlainAhoge
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings ] } }
