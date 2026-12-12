/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     suzumi_(magical)_(blue_archive)
module BluePrompt.Appearance.Generated.SuzumiMagical

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear MagicalGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                HairOrnaments = [ wear HairOrnament; wear CrescentHairOrnament ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear DetachedSleeves ] }
        Special =
            { empty.Special with
                InhumanParts = [ HeadWings; SingleHeadWing ] }
        Pending =
            { empty.Pending with
                Items = [ wear Crescent ] } }
