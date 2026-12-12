/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     yuuka_(track)_(blue_archive) -yuuka_(pajamas)_(blue_archive)
module BluePrompt.Appearance.Generated.YuukaTrack

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear GymUniform ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo; untinted MechanicalHalo ]
                HairColor = [ Purple ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops =
                    [ wear Shirt |> withColor Black
                      wear Jacket |> withColor Blue |> withWearing [ PartiallyRemoved ]
                      wear TrackJacket ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Buruma |> withColor Blue ] }
        Special =
            { empty.Special with
                Markings = [ StarStickerOnFace ] }
        Pending =
            { empty.Pending with
                Items = [ wear Sticker ] } }
