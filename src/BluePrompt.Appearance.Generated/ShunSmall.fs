/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shunling_(blue_archive) -shun_(swimsuit)_(blue_archive) -shunling_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.ShunSmall

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Build = [ Loli ]
                OutfitStyle = [ wear ChineseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                Ears = [ TigerEars ]
                EarTraits = [ AnimalEarFluff ] }
        Face = { empty.Face with EyeColor = [ Green ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Qipao |> withColor Black ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear ShortSleeves ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs |> withColor White ] } }
