/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     juri_(blue_archive) -juri_(part-time)_(blue_archive) -fuuka_(blue_archive)
module BluePrompt.Appearance.Generated.Juri

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Pink ]
                HairLength = Some VeryLongHair
                Bangs = [ HairBetweenEyes ]
                Ears = [ PointyEars ]
                Horns = [ untinted DemonHorns ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Apron |> withColor White ] }
        Special =
            { empty.Special with
                Moles = [ MoleUnderEye ] } }
