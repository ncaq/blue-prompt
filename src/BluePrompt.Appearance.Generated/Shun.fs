/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shun_(blue_archive) -shunling_(blue_archive) -shun_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Shun

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear ChineseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; TigerEars ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Black; wear Qipao ]
                ChestExposure = [ Cleavage ] } }
