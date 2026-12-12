/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     niko_(blue_archive)
module BluePrompt.Appearance.Generated.Niko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ]
                OutfitStyle = [ wear SchoolUniform; wear SailorUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Pink ]
                HairLength = Some ShortHair
                Ears = [ AnimalEars; FoxEars ]
                EarTraits = [ AnimalEarFluff ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { Collar = [ wear SailorCollar ]
              Neckwear = [ wear Neckerchief |> withColor Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
