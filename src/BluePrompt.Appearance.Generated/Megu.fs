/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     megu_(blue_archive)
module BluePrompt.Appearance.Generated.Megu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Ears = [ PointyEars ]
                Horns = [ tinted Red Horns; untinted DemonHorns ]
                HairOrnaments = [ wear HairOrnament ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ]
                ChestExposure = [ Cleavage ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted DemonTail ] } }
