/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     sena_(casual)_(blue_archive)
module BluePrompt.Appearance.Generated.SenaCasual

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DemonGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Grey Halo ]
                HairColor = [ White ]
                HairLength = Some ShortHair
                Horns = [ tinted Black Horns; untinted DemonHorns ]
                Headwear = [ wear Hat |> withColor White; wear SunHat ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor White; wear Sundress ] } }
