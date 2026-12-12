/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ako_(blue_archive) -ako_(dress)_(blue_archive)
module BluePrompt.Appearance.Generated.Ako

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Blue ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                HairOrnaments = [ wear Hairband; wear HairBell ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] } }
