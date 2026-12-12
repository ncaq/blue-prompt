/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tsubaki_(guide)_(blue_archive)
module BluePrompt.Appearance.Generated.TsubakiGuide

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear TourGuide ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                Ears = [ AnimalEars; RaccoonEars ]
                EarTraits = [ ExtraEars ]
                Headwear = [ wear Hat |> withColor Black ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie |> withColor Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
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
        Belongings = [ untinted WalkieTalkie ]
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Red ] } }
