/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     suzumi_(blue_archive) -suzumi_(magical)_(blue_archive)
module BluePrompt.Appearance.Generated.Suzumi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Special =
            { empty.Special with
                InhumanParts = [ HeadWings; SingleHeadWing ] } }
