/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     iori_(blue_archive) -iori_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Iori

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Skin = Some DarkSkin }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Bangs = [ HairOverOneEye ]
                Ears = [ PointyEars ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted DemonTail ]
                Bottoms = [ wear Skirt ] } }
