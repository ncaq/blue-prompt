/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     maki_(camp)_(blue_archive)
module BluePrompt.Appearance.Generated.MakiCamp

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ tinted Red Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Hairstyle = [ Braid; TwinBraids ]
                Bangs = [ HairBetweenEyes ]
                Headwear = [ wear Hat; wear Beanie ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket; wear Shirt ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor Black ] }
        Pending =
            { empty.Pending with
                States = [ OpenClothes ] } }
