/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kayoko_(new_year)_(blue_archive) -kayoko_(dress)_(blue_archive)
module BluePrompt.Appearance.Generated.KayokoNewYear

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black; White ]
                HairColoring = [ MulticoloredHair; TwoToneHair ]
                HairLength = Some LongHair
                Horns = [ untinted Horns; untinted DemonHorns ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower; wear Hairclip ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono |> withColor Black ] }
        Waist =
            { empty.Waist with
                WaistAccessories = [ wear Sash; wear Obi ] } }
