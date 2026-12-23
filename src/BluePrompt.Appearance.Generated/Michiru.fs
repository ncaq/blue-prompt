/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     michiru_(blue_archive) -michiru_(dress)_(blue_archive) -izuna_(blue_archive)
module BluePrompt.Appearance.Generated.Michiru

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ RaccoonGirl ]
                OutfitStyle = [ wear NinjaOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some VeryLongHair
                Hairstyle = [ Twintails ]
                Ears = [ RaccoonEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf |> withColor Black ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted RaccoonTail ]
                Bottoms = [ wear Skirt ] } }
