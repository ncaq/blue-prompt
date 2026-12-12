/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     shizuko_(blue_archive) -shizuko_(swimsuit)_(blue_archive)
module BluePrompt.Appearance.Generated.Shizuko

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear JapaneseClothes; wear MaidOutfit; wear WaMaid ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Hairstyle = [ TwoSideUp ]
                Ears = [ AnimalEars ]
                Headwear = [ wear MaidHeaddress ]
                HairOrnaments = [ wear HairOrnament ] }
        Face =
            { empty.Face with
                EyeColor = [ Purple ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Kimono; wear Apron ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ]
                Details = [ Frilled ] } }
