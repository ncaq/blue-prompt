/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     kisaki_(blue_archive) -kisaki_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Kisaki

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear ChineseClothes ] }
        Head =
            { empty.Head with
                Halo = [ tinted Grey Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ HairBun; DoubleBun; Twintails ]
                HairOrnaments = [ wear HairOrnament; wear ButterflyHairOrnament ] }
        Face = { empty.Face with EyeColor = [ Grey ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Black; wear Qipao ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear NoSleeves ] }
        Pending =
            { empty.Pending with
                Details = [ DragonPrint ] } }
