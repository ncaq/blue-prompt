/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hanako_(blue_archive) -hanako_(swimsuit)_(blue_archive) -koharu_(blue_archive)
module BluePrompt.Appearance.Generated.Hanako

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some VeryLongHair
                Hairstyle = [ Braid ]
                Ahoge = Some PlainAhoge
                HairOrnaments = [ wear HairBow ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ] } }
