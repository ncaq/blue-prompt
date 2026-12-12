/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hoshino_(armed)_(blue_archive) -hoshino_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.HoshinoBattle

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform; wear TacticalSchoolUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                Ahoge = Some PlainAhoge
                Bangs = [ HairBetweenEyes ] }
        Face =
            { empty.Face with
                EyeColor = [ Blue; Yellow ]
                EyeColoring = [ Heterochromia ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt |> withColor White; wear BulletproofVest ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Black ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Belongings = [ untinted Gun; untinted Handgun ] }
