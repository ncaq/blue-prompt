/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tsubaki_(blue_archive) -tsubaki_(guide)_(blue_archive)
module BluePrompt.Appearance.Generated.Tsubaki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Black ]
                HairLength = Some ShortHair
                Bangs = [ HairBetweenEyes ]
                Ears = [ AnimalEars; RaccoonEars ] }
        Neck =
            { empty.Neck with
                Collar = [ wear SailorCollar ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor Red; wear ElbowGloves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
