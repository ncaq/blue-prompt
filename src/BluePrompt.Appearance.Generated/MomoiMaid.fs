/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     momoi_(maid)_(blue_archive)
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
                Headwear = [ wear MaidHeaddress ]
                HeadGear =
                    [ wear FakeAnimalEars; wear Headphones |> withDetails [ AnimalEar; CatEar ] ]
                FakeEars = [ AnimalEars; CatEars ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Apron |> withColor White |> withDetails [ Frilled ]
                      wear Dress |> withColor Black
                      wear MaidApron ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted CatTail ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ]
                Details = [ Frilled ] } }
