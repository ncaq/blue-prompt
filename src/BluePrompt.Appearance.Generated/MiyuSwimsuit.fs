/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     miyu_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.MiyuSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Braid; TwinBraids ]
                Ahoge = Some PlainAhoge
                Headwear = [ wear Hat; wear StrawHat ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Bikini |> withColor White |> withDetails [ Print ] ] }
        Belly = { BellyExposure = [ Navel ] }
        Special =
            { empty.Special with
                SignatureProps = [ LeafOnHead ] }
        Pending =
            { empty.Pending with
                Details = [ LeafPrint ] } }
