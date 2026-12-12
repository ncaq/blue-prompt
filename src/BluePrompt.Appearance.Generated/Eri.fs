/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     eri_(blue_archive)
module BluePrompt.Appearance.Generated.Eri

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Bangs = [ HairBetweenEyes ]
                Headwear = [ wear Hat |> withColor Black; wear WitchHat ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Red ] } }
