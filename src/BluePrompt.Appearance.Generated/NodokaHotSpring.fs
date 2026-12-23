/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     nodoka_(hot_spring)_(blue_archive) -shigure_(blue_archive)
module BluePrompt.Appearance.Generated.NodokaHotSpring

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Yellow ]
                HairLength = Some ShortHair
                Hairstyle = [ HairBun; Braid ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                Tops = [ wear Kimono |> withColor Grey |> withDetails [ VerticalStriped ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves; wear WideSleeves ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Obi ] }
        Pending =
            { empty.Pending with
                Details = [ VerticalStriped ] } }
