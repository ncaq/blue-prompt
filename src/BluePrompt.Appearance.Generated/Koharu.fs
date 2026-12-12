/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     koharu_(blue_archive) -koharu_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Koharu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Headwear = [ wear Hat |> withColor Black; wear Beret ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings; untinted FeatheredWings ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Special =
            { empty.Special with
                InhumanParts = [ HeadWings ] } }
