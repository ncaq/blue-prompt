/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hifumi_(racing)_(blue_archive) -hifumi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.HifumiRacing

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear RaceQueen ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                HairOrnaments = [ wear Hairband |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Black ] }
        Arms =
            { empty.Arms with
                Gloves =
                    [ wear Gloves |> withColor Black
                      wear ElbowGloves
                      wear AsymmetricalGloves
                      wear SingleElbowGlove ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs; wear AsymmetricalLegwear; wear MismatchedLegwear ] } }
