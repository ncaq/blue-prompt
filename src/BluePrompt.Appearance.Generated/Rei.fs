/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     rei_(blue_archive)
module BluePrompt.Appearance.Generated.Rei

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Orange Halo ]
                HairColor = [ Orange ]
                HairLength = Some LongHair
                Headwear = [ wear Hat |> withColor Blue; wear BaseballCap; wear Hood ]
                EyewearOnHead = [ wear Sunglasses |> withWearing [ OnHead ] ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Jacket; wear Hoodie |> withColor White ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Special =
            { empty.Special with
                Injuries = [ Bandaid; BandaidOnFace; BandaidOnNose ] } }
