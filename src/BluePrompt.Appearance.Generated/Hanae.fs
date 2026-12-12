/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hanae_(blue_archive) -hanae_(christmas)_(blue_archive)
module BluePrompt.Appearance.Generated.Hanae

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Headwear = [ wear Hat; wear NurseCap ]
                HairOrnaments =
                    [ wear HairOrnament; wear PillHairOrnament; wear BandaidHairOrnament ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang; SkinFang ]
                Injuries = [ Bandaid ] }
        Pending =
            { empty.Pending with
                Items = [ wear Heart ] } }
