/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     rana_(blue_archive)
module BluePrompt.Appearance.Generated.Rana

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                HairLength = Some ShortHair
                Bangs = [ HairIntakes ]
                HeadGear = [ wear Earmuffs ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie |> withColor Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear LabCoat; wear Coat |> withColor White; wear Shirt ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear SleevesPastWrists; wear SleevesPastFingers ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor White ] }
        Belongings = [ untinted Bag; untinted Backpack; untinted Randoseru ]
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Red ] } }
