/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     nagisa_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.NagisaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ] }
        Face =
            { empty.Face with
                FaceWear = [ wear Sunglasses ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear OnePieceSwimsuit |> withColor Black ] }
        Back =
            { empty.Back with
                Wings = [ tinted White Wings; untinted FeatheredWings ]
                WingTraits = [ LowWings ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ] } }
