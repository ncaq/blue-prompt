/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     erina_(blue_archive) -anna_(blue_archive) -rana_(blue_archive)
module BluePrompt.Appearance.Generated.Erina

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Headwear = [ wear Hat |> withDetails [ Fur ] ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Scarf |> withColor Red; wear Necktie ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                Tops = [ wear Shirt |> withColor White; wear SweaterVest ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Pants ] }
        Special =
            { empty.Special with
                Fangs = [ SingleFang ] } }
