/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     michiru_(dress)_(blue_archive)
module BluePrompt.Appearance.Generated.MichiruDress

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ RaccoonGirl ] }
        Head =
            { empty.Head with
                Halo = [ tinted Pink Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; RaccoonEars ]
                Headwear = [ wear Hat ]
                HairOrnaments = [ wear HairBell ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear NeckBell; wear Choker ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Dress |> withColor White ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White; wear ElbowGloves ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted RaccoonTail ] } }
