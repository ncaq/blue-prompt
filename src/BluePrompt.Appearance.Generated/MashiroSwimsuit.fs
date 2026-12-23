/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mashiro_(swimsuit)_(blue_archive) -tsurugi_(blue_archive)
module BluePrompt.Appearance.Generated.MashiroSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red WingedHalo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                HairOrnaments = [ wear Hairband |> withColor White ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                Tops =
                    [ wear Bikini |> withColor Black |> withDetails [ Frilled ]
                      wear Jacket |> withColor Pink ]
                ChestExposure = [ Collarbone ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings ] }
        Belly = { BellyExposure = [ Navel ] }
        Belongings = [ untinted Popsicle ]
        Pending =
            { empty.Pending with
                Details = [ Frilled ] } }
