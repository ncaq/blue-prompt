/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ako_(dress)_(blue_archive)
module BluePrompt.Appearance.Generated.AkoDress

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Blue ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Blue |> withDetails [ Sleeveless; Backless ] ]
                ChestExposure = [ Sideboob ] }
        Back =
            { empty.Back with
                BackExposure = [ BacklessOutfit ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear NoSleeves ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ] } }
