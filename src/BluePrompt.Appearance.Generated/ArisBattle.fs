/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     aris_(armed)_(blue_archive) -aris_(maid)_(blue_archive) -kei_(blue_archive)
module BluePrompt.Appearance.Generated.ArisBattle

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MechaMusume ] }
        Head =
            { empty.Head with
                Halo = [ untinted RectangularHalo ]
                HairColor = [ Black ]
                HairLength = Some VeryLongHair
                Hairstyle = [ Twintails ]
                Bangs = [ HairBetweenEyes; DoublePartedBangs ]
                HeadGear = [ wear MechanicalHeadgear ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie |> withColor Blue ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Leotard ] }
        Back =
            { empty.Back with
                Wings = [ untinted MechanicalWings ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear ShowgirlSkirt ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs ] } }
