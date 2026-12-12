/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     pina_(guide)_(blue_archive)
module BluePrompt.Appearance.Generated.FinaGuide

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear TourGuide ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Headwear = [ wear Hat |> withColor Black ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie |> withColor Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White |> withDetails [ Collared ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Black ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor Black ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Red ] } }
