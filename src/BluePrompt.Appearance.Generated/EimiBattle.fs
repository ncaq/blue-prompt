/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     eimi_(armed)_(blue_archive) -eimi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.EimiBattle

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair }
        Face =
            { empty.Face with
                EyeColor = [ Pink ]
                FaceWear = [ wear HeadMountedDisplay ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear SportsBra |> withColor Black ]
                ChestExposure = [ Cleavage ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] }
        Belly = { BellyExposure = [ Navel ] } }
