/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     himari_(blue_archive) -himari_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.Himari

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Ears = [ PointyEars ]
                HairOrnaments = [ wear Hairband; wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye ] } }
