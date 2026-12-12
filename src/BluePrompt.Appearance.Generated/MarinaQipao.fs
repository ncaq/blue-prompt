/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     marina_(qipao)_(blue_archive)
module BluePrompt.Appearance.Generated.MarinaQipao

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear ChineseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Yellow ]
                HairLength = Some ShortHair
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor White |> withDetails [ Sleeveless ]; wear Qipao ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear NoSleeves ]
                Gloves = [ wear Gloves |> withColor White ] } }
