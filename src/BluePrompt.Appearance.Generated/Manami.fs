/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     manami_(blue_archive)
module BluePrompt.Appearance.Generated.Manami

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ] }
        Face =
            { empty.Face with
                EyeColor = [ Red; Yellow ]
                EyeColoring = [ Heterochromia ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor Red ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves |> withColor Black ] }
        Special =
            { empty.Special with
                Pupils = [ untinted RingedEyes ] }
        Belongings = [ untinted HandFan ] }
