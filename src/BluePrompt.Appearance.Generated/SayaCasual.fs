/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     saya_(casual)_(blue_archive)
module BluePrompt.Appearance.Generated.SayaCasual

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ MouseGirl ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Grey ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; MouseEars ]
                HeadGear = [ wear EarTag ] }
        Face =
            { empty.Face with
                EyeColor = [ Red ]
                FaceWear = [ wear Mask; wear MouthMask ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Jacket |> withColor Purple; wear CropTop ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted MouseTail ]
                Bottoms = [ wear Shorts ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs ] } }
