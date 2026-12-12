/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     hibiki_(cheer_squad)_(blue_archive)
module BluePrompt.Appearance.Generated.HibikiCheerSquad

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Species = [ DogGirl ]
                OutfitStyle = [ wear Cheerleader; wear MillenniumCheerleaderOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Yellow Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Ears = [ AnimalEars; DogEars ]
                EyewearOnHead = [ wear Goggles |> withWearing [ OnHead ] ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastTraits = [ NotableBreasts ]
                ChestExposure = [ Cleavage ] }
        Belly = { BellyExposure = [ Navel ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted DogTail ]
                Bottoms = [ wear Skirt |> withColor White ] }
        Special =
            { empty.Special with
                Markings = [ StarStickerOnFace ] }
        Belongings = [ untinted PomPoms ] }
