/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     rena_(blue_archive)
module BluePrompt.Appearance.Generated.Rena

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Brown; Yellow ]
                HairColoring = [ MulticoloredHair; StreakedHair ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                HairOrnaments = [ wear HairOrnament; wear HairBow ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White; wear Cardigan ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt |> withColor Black ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow; wear Ribbon ] } }
