/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     izumi_(blue_archive) -izumi_(new_year)_(blue_archive) -izumi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Izumi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ahoge = Some PlainAhoge
                Horns = [ untinted Horns; untinted DemonHorns ]
                HairOrnaments = [ wear HairOrnament ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ] }
        Belongings = [ untinted Food ] }
