/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mine_(idol)_(blue_archive)
module BluePrompt.Appearance.Generated.MineIdol

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Blue ]
                HairLength = Some LongHair
                Ears = [ PointyEars ]
                Headwear =
                    [ wear Hat |> withColor Black; wear TopHat; wear MiniHat; wear MiniTopHat ]
                HairOrnaments = [ wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress ] }
        Back =
            { empty.Back with
                Wings = [ tinted Blue Wings ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] } }
