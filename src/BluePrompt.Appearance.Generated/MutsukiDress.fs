/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mutsuki_(dress)_(blue_archive) -mutsuki_(new_year)_(blue_archive)
module BluePrompt.Appearance.Generated.MutsukiDress

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Ears = [ PointyEars ]
                HairOrnaments = [ wear Hairband |> withColor Black ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ]
                Earrings = [ wear PlainEarrings ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Choker ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Red |> withDetails [ Sleeveless ] ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear NoSleeves ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withDetails [ Fishnet ] ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ]
                Details = [ Fishnet ] } }
