/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     akane_(blue_archive) -akane_(bunny)_(blue_archive) -akane_(school_uniform)_(blue_archive)
module BluePrompt.Appearance.Generated.Akane

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Brown; Yellow ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ] }
        Face =
            { empty.Face with
                FaceWear = [ wear Glasses ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] } }
