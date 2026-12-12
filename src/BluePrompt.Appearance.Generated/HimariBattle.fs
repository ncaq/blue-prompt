/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     himari_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.HimariBattle

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted White Halo; untinted MulticoloredHalo; untinted TwoToneHalo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Ears = [ PointyEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ]
                FaceWear = [ wear HeadMountedDisplay ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bodysuit |> withColor White; wear Jacket ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye ] } }
