/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     momoi_(maid)_(blue_archive) -midori_(blue_archive)
module BluePrompt.Appearance.Generated.MomoiMaid

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MaidOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Yellow ]
                HairLength = Some ShortHair
                Hairstyle = [ Twintails ]
                Headwear = [ wear MaidHeaddress ]
                HeadGear = [ wear FakeAnimalEars; wear Headphones |> withDetails [ CatEar ] ]
                FakeEars = [ CatEars ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Dress |> withColor Black
                      wear MaidApron |> withColor White |> withDetails [ Frilled ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted CatTail ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ]
                Details = [ Frilled ] } }
