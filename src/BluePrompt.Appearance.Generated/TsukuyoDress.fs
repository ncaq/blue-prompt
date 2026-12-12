/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tsukuyo_(dress)_(blue_archive)
module BluePrompt.Appearance.Generated.TsukuyoDress

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ RabbitGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Purple Halo ]
                HairColor = [ Purple ]
                Hairstyle = [ FlowerShapedHair ]
                Bangs = [ HairOverOneEye ]
                Ears = [ AnimalEars; RabbitEars; LopRabbitEars ]
                EarTraits = [ FloppyEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Pending =
            { empty.Pending with
                Details = [ SeeThrough ] } }
