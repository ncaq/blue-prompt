/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hibiki_(blue_archive) -hibiki_(cheer_squad)_(blue_archive)
module BluePrompt.Appearance.Generated.Hibiki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DogGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; DogEars ]
                EyewearOnHead = [ wear Goggles |> withWearing [ OnHead ] ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted DogTail ] } }
