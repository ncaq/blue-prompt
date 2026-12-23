/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mine_(idol)_(blue_archive) -sakurako_(blue_archive) -mari_(blue_archive)
module BluePrompt.Appearance.Generated.MineIdol

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Blue ]
                HairLength = Some VeryLongHair
                Ears = [ PointyEars ]
                Headwear = [ wear MiniTopHat |> withColor Black ]
                HatOrnaments = [ wear HatFlower ]
                HairOrnaments = [ wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Dress ] }
        Back =
            { empty.Back with
                Wings = [ tinted Blue FeatheredWings ] }
        Arms =
            { empty.Arms with
                Gloves =
                    [ wear ElbowGloves |> withColor Black
                      wear FingerlessGloves |> withColor Black ] } }
