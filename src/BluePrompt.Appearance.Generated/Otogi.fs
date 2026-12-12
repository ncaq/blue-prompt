/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     otogi_(blue_archive)
module BluePrompt.Appearance.Generated.Otogi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ FoxGirl ]
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Ahoge = Some PlainAhoge
                Ears = [ AnimalEars; FoxEars ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Neckerchief ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
