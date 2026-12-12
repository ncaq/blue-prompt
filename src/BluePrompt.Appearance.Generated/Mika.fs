/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mika_(blue_archive) -mika_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Mika

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ HairBun; SingleSideBun ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor White ] }
        Back =
            { empty.Back with
                Wings = [ tinted White Wings; untinted FeatheredWings; untinted AngelWings ]
                WingTraits = [ LowWings ]
                BackAccessories = [ wear WingOrnament ] } }
