/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     reisa_(magical)_(blue_archive)
module BluePrompt.Appearance.Generated.ReisaMagical

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MagicalGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo; untinted StarHalo ]
                HairColor = [ Pink; Purple ]
                HairColoring = [ MulticoloredHair; TwoToneHair ]
                HairLength = Some LongHair
                Hairstyle = [ DrillHair; Twintails; TwinDrills ]
                Ahoge = Some PlainAhoge
                HairOrnaments = [ wear HairOrnament; wear StarHairOrnament; wear WingHairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves; wear PuffySleeves; wear PuffyShortSleeves ]
                Gloves = [ wear Gloves |> withColor White ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withDetails [ Striped ] ] }
        Special =
            { empty.Special with
                Markings = [ StarStickerOnFace ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Purple ]
                Details = [ Striped ] } }
