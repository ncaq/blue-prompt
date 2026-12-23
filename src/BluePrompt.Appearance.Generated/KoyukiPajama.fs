/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     koyuki_(pajamas)_(blue_archive)
module BluePrompt.Appearance.Generated.KoyukiPajama

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear PajamasOutfit |> withColor Yellow ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some VeryLongHair
                Hairstyle = [ Twintails ]
                Bangs = [ HairBetweenEyes ]
                Headwear = [ wear Hood ] }
        Face = { empty.Face with EyeColor = [ Pink ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang ] } }
