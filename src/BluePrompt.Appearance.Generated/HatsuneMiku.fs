/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hatsune_miku_(blue_archive)
module BluePrompt.Appearance.Generated.HatsuneMiku

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Aqua; Blue ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear HairOrnament ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Collar = [ wear SailorCollar |> withColor Blue ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor White |> withDetails [ Sleeveless ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear NoSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ]
                Details = [ Frilled; CenterFrills ] } }
