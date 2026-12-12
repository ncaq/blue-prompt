/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     rabu_(blue_archive)
module BluePrompt.Appearance.Generated.Love

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                Headwear = [ wear Helmet; wear CombatHelmet; wear AltynHelmet ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Jacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ]
                Gloves = [ wear Gloves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Special =
            { empty.Special with
                Fangs = [ SharpTeeth ] } }
