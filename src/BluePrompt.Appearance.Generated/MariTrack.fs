/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     mari_(track)_(blue_archive) -mari_(idol)_(blue_archive)
module BluePrompt.Appearance.Generated.MariTrack

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear GymUniform ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Orange ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; CatEars ]
                EarTraits = [ AnimalEarFluff ]
                HairOrnaments =
                    [ wear HairFlower |> withColor White
                      wear HairOrnament
                      wear Hairband |> withColor White ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Chest =
            { empty.Chest with
                Tops = [ wear Jacket; wear TrackJacket; wear Shirt ] }
        Waist =
            { empty.Waist with
                Bottoms = [ wear Shorts ] } }
