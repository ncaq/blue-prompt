/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     satsuki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.SatsukiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Pink ]
                HairLength = Some LongHair
                Horns = [ tinted Red Horns ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face =
            { empty.Face with
                Earrings = [ wear PlainEarrings; wear HoopEarrings ] }
        Chest =
            { empty.Chest with
                BreastSize = Some HugeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Bikini |> withColor Red ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleOnBreast ] }
        Pending =
            { empty.Pending with
                Items = [ wear Jewelry ] } }
