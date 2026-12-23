/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     tsumugi_(blue_archive) -eri_(blue_archive) -rena_(blue_archive)
module BluePrompt.Appearance.Generated.Tsumugi

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Brown Halo ]
                HairColor = [ Green ]
                HairLength = Some LongHair
                HairOrnaments = [ wear Hairband ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Bowtie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Cardigan; wear Shirt ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withDetails [ Striped ] ] } }
