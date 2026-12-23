/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kikyou_(blue_archive) -kikyou_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Kikyou

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ CatGirl ]
                OutfitStyle = [ wear SailorUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                Ears = [ CatEars ] }
        Face = { empty.Face with EyeColor = [ Black ] }
        Neck =
            { Collar = [ wear SailorCollar ]
              Neckwear = [ wear Neckerchief ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted CatTail ]
                TailCount = Some TwoTails
                Bottoms = [ wear Skirt ] } }
