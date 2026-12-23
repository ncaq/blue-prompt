/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shokuhou_misaki blue_archive
module BluePrompt.Appearance.Generated.ShokuhouMisaki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear TokiwadaiSchoolUniform; wear SummerUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink StarHalo ]
                HairColor = [ Yellow ]
                HairLength = Some VeryLongHair }
        Face =
            { empty.Face with
                EyeColor = [ Yellow; Brown ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops =
                    [ wear SweaterVest |> withColor Brown
                      wear Shirt |> withColor White |> withDetails [ Collared ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ]
                Gloves = [ wear UnderElbowGloves |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Miniskirt |> withColor Grey |> withDetails [ Pleated ] ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs |> withColor White ] }
        Special =
            { empty.Special with
                Pupils = [ untinted StarShapedPupils ]
                Markings = [ StarStickerOnFace ] }
        Pending =
            { empty.Pending with
                Items = [ wear SchoolEmblem ] } }
