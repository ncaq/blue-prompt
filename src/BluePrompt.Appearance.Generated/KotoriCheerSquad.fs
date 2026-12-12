/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kotori_(cheer_squad)_(blue_archive)
module BluePrompt.Appearance.Generated.KotoriCheerSquad

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MillenniumCheerleaderOutfit; wear Cheerleader ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                Hairstyle = [ Twintails; Braid; ShortTwintails ]
                Ahoge = Some PlainAhoge }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                ChestExposure = [ Cleavage ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor White ] }
        Belongings = [ untinted PomPoms ] }
