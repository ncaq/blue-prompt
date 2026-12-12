/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     chise_(blue_archive) -chise_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Chise

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ Oni ]
                OutfitStyle = [ wear JapaneseClothes ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Blue ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                Horns = [ untinted Horns; untinted SkinCoveredHorns ]
                HairOrnaments = [ wear HairOrnament; wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Kimono ] }
        Arms =
            { empty.Arms with
                Sleeves = [ wear DetachedSleeves ] } }
