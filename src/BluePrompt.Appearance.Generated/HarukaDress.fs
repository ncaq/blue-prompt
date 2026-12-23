/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     haruka_(dress)_(blue_archive) -haruka_(new_year)_(blue_archive) -mutsuki_(blue_archive)
module BluePrompt.Appearance.Generated.HarukaDress

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear HairBow ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ]
                Earrings = [ wear PlainEarrings ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Dress |> withColor Purple ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow; wear Jewelry ] } }
