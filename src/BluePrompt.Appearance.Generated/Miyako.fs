/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     miyako_(blue_archive) -miyako_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Miyako

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Hairstyle = [ OneSideUp ]
                HeadGear = [ wear FakeAnimalEars ]
                FakeEars = [ AnimalEars; RabbitEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] } }
