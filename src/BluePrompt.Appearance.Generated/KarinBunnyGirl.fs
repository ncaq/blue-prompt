/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     karin_(bunny)_(blue_archive) -karin_(school_uniform)_(blue_archive)
module BluePrompt.Appearance.Generated.KarinBunnyGirl

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                Skin = Some DarkSkin
                OutfitStyle = [ wear BunnyOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairColor = [ Black ]
                HairLength = Some LongHair
                Hairstyle = [ Ponytail ]
                HeadGear = [ wear FakeAnimalEars ]
                FakeEars = [ AnimalEars; RabbitEars ] }
        Face =
            { empty.Face with
                EyeColor = [ Yellow ] }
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
                Tops = [ wear Leotard |> withColor Black |> withDetails [ Strapless ] ]
                ChestExposure = [ Cleavage; LowNeckline ] }
        Arms =
            { empty.Arms with
                Gloves = [ wear Gloves |> withColor White ] }
        Waist =
            { empty.Waist with
                Tail = [ untinted Tail; untinted RabbitTail ] }
        Legs =
            { empty.Legs with
                Legwear = [ wear Pantyhose |> withDetails [ Fishnet ] ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow ]
                Details = [ Fishnet; Strapless ] } }
