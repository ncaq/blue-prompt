/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hanako_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.HanakoSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Ahoge = Some PlainAhoge
                HairOrnaments = [ wear HairBow ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt |> withColor White; wear Bikini ]
                ChestExposure = [ Cleavage; Collarbone ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Belongings = [ untinted Hose ]
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor White ] } }
