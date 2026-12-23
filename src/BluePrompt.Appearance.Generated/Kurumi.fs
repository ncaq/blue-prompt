/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kurumi_(blue_archive) -otogi_(blue_archive)
module BluePrompt.Appearance.Generated.Kurumi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ]
                OutfitStyle = [ wear SailorUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Yellow ]
                HairLength = Some VeryLongHair
                Hairstyle = [ TwoSideUp ]
                Bangs = [ HairBetweenEyes ]
                Ears = [ FoxEars ]
                EarTraits = [ AnimalEarFluff ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Neck =
            { Collar = [ wear SailorCollar ]
              Neckwear = [ wear Neckerchief |> withColor Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
