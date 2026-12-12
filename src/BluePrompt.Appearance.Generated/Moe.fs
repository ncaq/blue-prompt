/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     moe_(blue_archive) -moe_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Moe

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails ]
                HeadGear = [ wear FakeAnimalEars ]
                FakeEars = [ AnimalEars; RabbitEars ] }
        Face =
            { empty.Face with
                FaceWear = [ wear Glasses; wear RoundGlasses ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Sweater ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Skirt ] } }
