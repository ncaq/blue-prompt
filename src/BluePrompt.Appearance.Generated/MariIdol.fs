/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mari_(idol)_(blue_archive) -mari_(track)_(blue_archive)
module BluePrompt.Appearance.Generated.MariIdol

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ CatGirl ]
                OutfitStyle = [ wear IdolOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Orange ]
                HairLength = Some LongHair
                Hairstyle = [ Twintails; LowTwintails ]
                Ears = [ AnimalEars; CatEars ]
                EarTraits = [ AnimalEarFluff ]
                Headwear = [ wear Hat |> withColor Black; wear TopHat ]
                HatOrnaments = [ wear HatFlower ]
                HairOrnaments = [ wear Hairband |> withColor Black; wear HairFlower ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Dress |> withColor Black ] }
        Pending =
            { empty.Pending with
                Details = [ Frilled ] } }
