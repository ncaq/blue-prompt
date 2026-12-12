/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yakumo_(blue_archive)
module BluePrompt.Appearance.Generated.Yakumo

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Green ]
                Ears = [ AnimalEars ]
                Headwear = [ wear Hat |> withColor Brown; wear NewsboyCap ]
                HairOrnaments = [ wear HairOrnament; wear HairBobbles ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Coat ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
