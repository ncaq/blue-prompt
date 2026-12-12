/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     cherino_(blue_archive) -cherino_(hot_spring)_(blue_archive)
module BluePrompt.Appearance.Generated.Cherino

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Headwear = [ wear Hat ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] }
        Special =
            { empty.Special with
                SignatureProps = [ FakeFacialHair; FakeMustache ] } }
