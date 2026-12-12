/// danbooruで一緒に付いていることの多いタグから生成した見た目。
/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。
/// タグを集めた検索クエリ:
///
///     neru_(bunny)_(blue_archive) -neru_(school_uniform)_(blue_archive)
module BluePrompt.Appearance.Generated.NeruBunnyGirl

open BluePrompt.Appearance.Type

let appearance: Appearance =
    { empty with
        Whole =
            { empty.Whole with
                OutfitStyle = [ wear BunnyOutfit ] }
        Head =
            { empty.Head with
                Halo = [ untinted Halo ]
                HairLength = Some ShortHair
                Hairstyle = [ Braid; SingleBraid ]
                Ahoge = Some PlainAhoge
                HeadGear = [ wear FakeAnimalEars ]
                FakeEars = [ AnimalEars; RabbitEars ] }
        Face = { empty.Face with EyeColor = [ Red ] }
        Neck =
            { Collar = [ wear DetachedCollar ]
              Neckwear = [ wear Bowtie |> withColor Red ] }
        Shoulders =
            { empty.Shoulders with
                ShoulderExposure = [ BareShoulders ] }
        Chest =
            { empty.Chest with
                BreastSize = Some SmallBreasts
                BreastTraits = [ NotableBreasts ]
                Tops = [ wear Leotard |> withColor Red |> withDetails [ Strapless ]; wear Jacket ] }
        Special =
            { empty.Special with
                Moles = [ PlainMole; MoleUnderEye ] }
        Pending =
            { empty.Pending with
                Items = [ wear Bow |> withColor Red ]
                Details = [ Strapless ] } }
