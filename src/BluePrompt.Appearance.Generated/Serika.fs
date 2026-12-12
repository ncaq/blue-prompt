/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     serika_(blue_archive) -serika_(new_year)_(blue_archive) -serika_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Serika

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ CatGirl ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ears = [ AnimalEars; CatEars ]
                EarTraits = [ AnimalEarFluff ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt; wear Jacket ] } }
