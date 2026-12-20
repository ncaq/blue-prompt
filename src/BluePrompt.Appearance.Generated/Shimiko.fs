/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shimiko_(blue_archive) -shimiko_(magical)_(blue_archive)
module BluePrompt.Appearance.Generated.Shimiko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Orange ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                HairOrnaments = [ wear HairBow ] }
        Face =
            { empty.Face with
                EyeColor = [ Blue ]
                FaceWear = [ wear Glasses ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ] } }
