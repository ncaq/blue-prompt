/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     asuna_(bunny)_(blue_archive) -asuna_(school_uniform)_(blue_archive)
module BluePrompt.Appearance.Generated.AsunaBunnyGirl

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear BunnyOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Bangs = [ HairOverOneEye ]
                HeadGear = [ wear FakeAnimalEars ]
                FakeEars = [ AnimalEars; RabbitEars ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { Collar = [ wear DetachedCollar ]
              Neckwear = [ wear Bowtie |> withColor Blue ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastSize = Some LargeBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Leotard |> withColor Blue |> withDetails [ Strapless ] ]
                ChestExposure = [ Cleavage; FullCleavage; LowNeckline ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose; wear ThighbandPantyhose ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleOnBreast ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Blue ]
                Details = [ Strapless ] } }
