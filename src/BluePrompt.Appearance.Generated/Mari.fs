/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mari_(blue_archive) -mari_(idol)_(blue_archive) -mari_(track)_(blue_archive)
module BluePrompt.Appearance.Generated.Mari

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Orange ]
                HairLength = Some LongHair
                Ears = [ AnimalEars ]
                EarTraits = [ AnimalEarFluff ]
                HairOrnaments = [ wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Blue ] } }
