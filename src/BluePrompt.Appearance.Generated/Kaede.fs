/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kaede_(blue_archive)
module BluePrompt.Appearance.Generated.Kaede

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Build = [ OppaiLoli ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                Hairstyle = [ HairBun ]
                Ahoge = Some PlainAhoge
                Ears = [ AnimalEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang ] } }
