/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     satsuki_(blue_archive) -satsuki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Satsuki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Horns = [ tinted Red Horns; untinted DemonHorns ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                ChestExposure = [ Cleavage ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleOnBreast ] } }
