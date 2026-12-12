/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mine_(blue_archive) -mine_(idol)_(blue_archive)
module BluePrompt.Appearance.Generated.Mine

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Blue ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Ears = [ PointyEars ]
                Headwear = [ wear Hat; wear NurseCap ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Back =
            { empty.Back with
                Wings = [ tinted Blue Wings; untinted FeatheredWings ] } }
