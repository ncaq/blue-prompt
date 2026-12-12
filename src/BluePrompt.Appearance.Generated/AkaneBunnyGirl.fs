/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     akane_(bunny)_(blue_archive) -akane_(school_uniform)_(blue_archive)
module BluePrompt.Appearance.Generated.AkaneBunnyGirl

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear BunnyOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Brown ]
                HairLength = Some LongHair
                Bangs = [ HairBetweenEyes ]
                HeadGear = [ wear FakeAnimalEars ]
                FakeEars = [ AnimalEars; RabbitEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Brown ]
                FaceWear = [ wear Glasses ] }
        Neck =
            { Collar = [ wear DetachedCollar ]
              Neckwear = [ wear Bowtie ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Leotard |> withColor White |> withDetails [ Strapless ] ]
                ChestExposure = [ Cleavage; LowNeckline; FullCleavage ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withColor White ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Blue ]
                Details = [ Strapless ] } }
