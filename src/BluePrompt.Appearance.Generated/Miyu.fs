/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     miyu_(blue_archive) -miyu_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Miyu

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear SchoolUniform; wear SailorUniform ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                HeadGear = [ wear FakeAnimalEars ]
                FakeEars = [ AnimalEars; RabbitEars ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Shirt ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear LongSleeves ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor White ] }
        Special =
            { empty.Special with
                SignatureProps = [ LeafOnHead ] } }
