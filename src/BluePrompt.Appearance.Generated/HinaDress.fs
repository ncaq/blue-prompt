/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hina_(dress)_(blue_archive) -hina_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.HinaDress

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
                Horns = [ tinted Black Horns; untinted DemonHorns; untinted MultipleHorns ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ]
                Earrings = [ wear PlainEarrings ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necklace ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Purple |> withDetails [ Strapless ] ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings; untinted DemonWings ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Purple; wear ElbowGloves ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ]
                Details = [ Strapless ] } }
