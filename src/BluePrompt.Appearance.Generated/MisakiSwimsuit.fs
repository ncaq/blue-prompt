/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     misaki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.MisakiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker |> withColor Black ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black; wear Shirt |> withDetails [ Striped ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Pending =
            { empty.Pending with
                Details = [ Striped ] } }
