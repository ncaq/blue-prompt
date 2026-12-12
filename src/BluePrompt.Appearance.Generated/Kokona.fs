/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kokona_(blue_archive)
module BluePrompt.Appearance.Generated.Kokona

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear ChineseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Grey; Black ]
                HairColoring = [ MulticoloredHair; StreakedHair ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; TigerEars ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress; wear Qipao ] } }
