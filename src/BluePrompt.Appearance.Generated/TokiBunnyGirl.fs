/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     toki_(bunny)_(blue_archive) -toki_(armed)_(blue_archive)
module BluePrompt.Appearance.Generated.TokiBunnyGirl

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear BunnyOutfit; wear HighlegOutfit ] }
        Head =
            { empty.Head with
                Halo = [ tinted Blue Halo ]
                HairColor = [ Yellow ]
                HairLength = Some LongHair
                Hairstyle = [ Braid ]
                HairOrnaments = [ wear Hairband ]
                HeadGear = [ wear FakeAnimalEars ]
                FakeEars = [ AnimalEars; RabbitEars ] }
        Face = { empty.Face with EyeColor = [ Blue ] }
        Neck =
            { Collar = [ wear DetachedCollar ]
              Neckwear = [ wear Bowtie ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastSize = Some MediumBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Leotard |> withColor Blue |> withDetails [ Strapless; Highleg ] ] }
        Arms =
            { empty.Arms with
                ArmAccessories = [ wear WristCuffs ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted RabbitTail ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Thighhighs |> withColor White ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Blue ]
                Details = [ Strapless ] } }
