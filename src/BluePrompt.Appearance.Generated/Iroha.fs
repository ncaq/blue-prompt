/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     iroha_(blue_archive) -iroha_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Iroha

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Red ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                Headwear = [ wear Hat; wear PeakedCap ] }
        Face = { empty.Face with EyeColor = [ Grey ] }
        Neck =
            { empty.Neck with
                Neckwear = [ wear Necktie ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] } }
