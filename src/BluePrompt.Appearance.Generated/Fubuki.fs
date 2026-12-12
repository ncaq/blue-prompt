/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     fubuki_(blue_archive) -fubuki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Fubuki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Blue ]
                HairColoring = [ MulticoloredHair ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ahoge = Some AntennaHair
                Headwear = [ wear Hat ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket |> withColor White; wear Shirt ] }
        Belongings = [ untinted Food ] }
