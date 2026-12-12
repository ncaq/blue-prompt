/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tsurugi_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.TsurugiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo; untinted MeltingHalo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Black ]
                ChestExposure = [ Cleavage ] }
        Back =
            { empty.Back with
                Wings = [ tinted Black Wings ] }
        Belly = { BellyExposure = [ Navel ] } }
