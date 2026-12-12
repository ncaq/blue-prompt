/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     misaka_mikoto blue_archive
module BluePrompt.Appearance.Generated.MisakaMikoto

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle =
                    [ wear SchoolUniform; wear TokiwadaiSchoolUniform; wear SummerUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Brown ]
                HairLength = Some MediumHair
                HairOrnaments = [ wear HairOrnament ] }
        Face = { empty.Face with EyeColor = [ Brown ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear SweaterVest |> withColor Brown
                      wear Shirt |> withColor White |> withDetails [ Collared ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withDetails [ Pleated ] ] }
        Pending =
            { empty.Pending with
                Items = [ wear SchoolEmblem; wear Emblem; wear LightningBoltSymbol ] } }
