/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     umika_(blue_archive)
module BluePrompt.Appearances.Umika

open BluePrompt.Appearance

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes; wear MaidOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; DogEars ]
                Headwear = [ wear MaidHeaddress ] }
        Face = { empty.Face with EyeColor = [ Brown ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Kimono; wear Apron ] } }
