/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     pina_(blue_archive) -pina_(guide)_(blue_archive) -shizuko_(blue_archive)
module BluePrompt.Appearance.Generated.Fina

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Kimono ]
                ChestExposure = [ Cleavage ] } }
