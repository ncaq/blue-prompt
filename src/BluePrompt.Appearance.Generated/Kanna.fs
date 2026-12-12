/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kanna_(blue_archive) -kanna_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Kanna

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DogGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Bangs = [ HairOverOneEye ]
                Ears = [ AnimalEars; DogEars ]
                EarTraits = [ AnimalEarFluff ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt ] }
        Special =
            { empty.Special with
                Fangs = [ SharpTeeth ] } }
