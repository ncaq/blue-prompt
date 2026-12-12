/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hanae_(christmas)_(blue_archive)
module BluePrompt.Appearance.Generated.HanaeChristmas

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Headwear = [ wear Hat ]
                HairOrnaments = [ wear HairOrnament; wear HeartHairOrnament; wear Hairclip ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Sweater |> withColor Red ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor White ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang ] }
        Pending =
            { empty.Pending with
                Items = [ wear Heart ] } }
