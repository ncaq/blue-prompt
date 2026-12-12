/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     saten_ruiko blue_archive
module BluePrompt.Appearance.Generated.SatenRuiko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle =
                    [ wear SchoolUniform
                      wear SummerUniform
                      wear SakugawaSchoolUniform
                      wear SailorUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                HairOrnaments = [ wear HairOrnament; wear HairFlower |> withColor White ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { Collar = [ wear SailorCollar |> withColor Blue ]
              Neckwear = [ wear Neckerchief |> withColor Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withDetails [ Pleated ] ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Socks ] }
        Feet = { Shoes = [ wear Shoes; wear Loafers ] } }
