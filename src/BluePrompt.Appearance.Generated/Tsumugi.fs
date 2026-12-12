/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tsumugi_(blue_archive)
module BluePrompt.Appearance.Generated.Tsumugi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Green; Brown ]
                HairLength = Some LongHair
                HairOrnaments = [ wear Hairband ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Shirt; wear Cardigan ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ] } }
