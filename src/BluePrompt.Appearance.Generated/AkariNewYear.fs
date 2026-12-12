/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     akari_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.AkariNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Ahoge = Some PlainAhoge
                Horns = [ tinted Black Horns; untinted DemonHorns ]
                HairOrnaments = [ wear HairFlower; wear HairOrnament ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Kimono |> withColor Black ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Sash ] } }
