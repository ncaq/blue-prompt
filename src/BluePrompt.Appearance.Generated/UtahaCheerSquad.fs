/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     utaha_(cheer_squad)_(blue_archive) -hibiki_(blue_archive) -kotori_(blue_archive)
module BluePrompt.Appearance.Generated.UtahaCheerSquad

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairLength = Some VeryLongHair
                Hairstyle = [ Ponytail ]
                Sidelocks = Some PlainSidelocks
                HairOrnaments = [ wear Hairband |> withColor Blue ]
                HeadGear = [ wear FloatingHeadgear ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                ArmAccessories = [ wear Armband ]
                Gloves = [ wear Gloves |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Pants |> withColor White ] } }
