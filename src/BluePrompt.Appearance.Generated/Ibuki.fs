/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ibuki_(blue_archive) -ibuki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Ibuki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DemonGirl ]
                Build = [ Loli ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Ears = [ PointyEars ]
                Horns = [ tinted Black Horns; untinted DemonHorns ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings; untinted DemonWings ] }
        Waist =
            { empty.Waist with
                Tail = [ tinted Black Tail; untinted DemonTail ] }
        Pending =
            { empty.Pending with
                Items = [ wear Ribbon ] } }
