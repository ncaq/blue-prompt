/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     natsu_(blue_archive) -natsu_(band)_(blue_archive)
module BluePrompt.Appearance.Generated.Natsu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ SidePonytail ]
                Ahoge = Some PlainAhoge }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { Collar = [ wear SailorCollar ]
              Neckwear = [ wear Neckerchief ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs ] } }
