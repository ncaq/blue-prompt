/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     reisa_(blue_archive) -reisa_(magical)_(blue_archive) -kazusa_(blue_archive)
module BluePrompt.Appearance.Generated.Reisa

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SailorUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink StarHalo ]
                HairColor = [ Pink; Blue ]
                HairColoring = [ TwoToneHair ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ahoge = Some PlainAhoge
                HairOrnaments = [ wear StarHairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { Collar = [ wear SailorCollar |> withColor White ]
              Neckwear = [ wear Neckerchief |> withColor Black ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket; wear Shirt ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Grey |> withDetails [ Pleated ] ] }
        Special =
            { empty.Special with
                Markings = [ StarStickerOnFace ] } }
