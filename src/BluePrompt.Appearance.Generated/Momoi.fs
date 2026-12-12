/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     momoi_(blue_archive) -momoi_(maid)_(blue_archive)
module BluePrompt.Appearance.Generated.Momoi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Yellow ]
                HairLength = Some ShortHair
                HairOrnaments = [ wear HairBow ]
                HeadGear =
                    [ wear FakeAnimalEars; wear Headphones |> withDetails [ AnimalEar; CatEar ] ]
                FakeEars = [ AnimalEars; CatEars ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White; wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ] } }
