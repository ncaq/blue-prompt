/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shunling_(swimsuit)_(blue_archive) -shun_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.ShunSmallSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ TigerGirl ]
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ears = [ TigerEars ]
                EarTraits = [ AnimalEarFluff ]
                HairOrnaments = [ wear HairBobbles ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                Tops = [ wear OnePieceSwimsuit |> withColor Green ] } }
