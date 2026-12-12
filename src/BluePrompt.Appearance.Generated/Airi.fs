/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     airi_(blue_archive) -airi_(band)_(blue_archive)
module BluePrompt.Appearance.Generated.Airi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black; Brown; Pink ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; CatEars ]
                HairOrnaments = [ wear HairOrnament ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
