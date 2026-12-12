/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     ibuki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.IbukiSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DemonGirl ]
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Braid; TwinBraids; LowTwinBraids ]
                Ears = [ PointyEars ]
                Horns = [ untinted Horns; untinted DemonHorns ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
        Chest =
            { empty.Chest with
                Tops = [ wear OnePieceSwimsuit |> withColor Pink ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings; untinted DemonWings ]
                WingTraits = [ LowWings ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted DemonTail ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withDetails [ PolkaDot ] ]
                Details = [ PolkaDot ] } }
