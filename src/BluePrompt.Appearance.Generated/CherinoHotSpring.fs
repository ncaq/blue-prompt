/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     cherino_(hot_spring)_(blue_archive)
module BluePrompt.Appearance.Generated.CherinoHotSpring

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit; wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                Tops = [ wear OnePieceSwimsuit |> withColor White; wear SchoolSwimsuit ]
                ChestAccessories = [ wear NameTag ] }
        Special =
            { empty.Special with
                SignatureProps = [ FakeFacialHair; FakeMustache ] } }
