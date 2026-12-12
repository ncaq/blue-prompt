/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     saki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.SakiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Green Halo ]
                HairLength = Some ShortHair
                Headwear = [ wear Hat; wear BucketHat ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Blue; wear RashGuard ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves; wear RaglanSleeves ] }
        Belly = { BellyExposure = [ Navel ] } }
