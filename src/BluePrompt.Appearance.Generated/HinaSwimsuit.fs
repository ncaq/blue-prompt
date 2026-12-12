/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hina_(swimsuit)_(blue_archive) -hina_(dress)_(blue_archive)
module BluePrompt.Appearance.Generated.HinaSwimsuit

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DemonGirl ]
                OutfitStyle = [ wear SwimsuitOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ White ]
                HairLength = Some LongHair
                Ahoge = Some PlainAhoge
                Bangs = [ PartedBangs ]
                Horns = [ untinted Horns; untinted DemonHorns ]
                HairOrnaments = [ wear HairOrnament; wear Hairclip ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear WhistleAroundNeck ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear SchoolSwimsuit; wear OnePieceSwimsuit ]
                ChestAccessories = [ wear NameTag ] }
        Back =
            { empty.Back with
                Wings = [ untinted Wings; untinted DemonWings ] } }
