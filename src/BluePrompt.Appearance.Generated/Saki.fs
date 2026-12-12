/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     saki_(blue_archive) -saki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Saki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairLength = Some ShortHair
                Ears = [ AnimalEars ]
                Headwear = [ wear Helmet ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] } }
