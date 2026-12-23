/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     airi_(blue_archive) -airi_(band)_(blue_archive) -kazusa_(blue_archive)
module BluePrompt.Appearance.Generated.Airi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] } }
