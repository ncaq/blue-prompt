/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     niya_(blue_archive)
module BluePrompt.Appearance.Generated.Niya

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                Horns = [ untinted Horns; untinted BrokenHorn ] }
        Face =
            { empty.Face with
                Earrings = [ wear PlainEarrings; wear HoopEarrings ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Kimono |> withColor White ]
                ChestExposure = [ Sideboob ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear DetachedSleeves ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ] } }
