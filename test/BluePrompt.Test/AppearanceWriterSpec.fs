module BluePrompt.Test.AppearanceWriterSpec

open Xunit
open BluePrompt.Appearance.Type

/// 色を持てるものを作る。
let private tinted (kind: 'T) (color: Color option) : Colored<'T> = { Kind = kind; Color = color }

/// 身に着けるものを作る。
let private worn
    (kind: 'T)
    (color: Color option)
    (details: Detail list)
    (wearing: Wearing list)
    : Garment<'T> =
    { Kind = kind
      Color = color
      Details = details
      Wearing = wearing }

[<Fact>]
let ``全ての枠が空の見た目は何も書き出さない`` () =
    Assert.Equal("", BluePrompt.Appearance.Writer.render empty)

[<Fact>]
let ``値のある枠だけを部位ごとの入れ子のリストとして書き出す`` () =
    // ユウカ(体操服)の立ち絵を見て書いた値。
    let appearance =
        { empty with
            Head =
                { empty.Head with
                    Halo = [ tinted Halo (Some Black) ]
                    HairColor = [ Purple ]
                    HairLength = Some VeryLongHair
                    Hairstyle = [ Ponytail ] }
            Face = { empty.Face with EyeColor = [ Blue ] }
            Chest =
                { empty.Chest with
                    Tops =
                        [ worn TShirt (Some Black) [] []
                          worn TrackJacket (Some Blue) [ Open; OffShoulder ] [] ]
                    ChestAccessories = [ worn Lanyard None [] []; worn IdCard None [] [] ] }
            Arms =
                { empty.Arms with
                    Sleeves = [ worn ShortSleeves None [] [] ] }
            Waist =
                { empty.Waist with
                    Bottoms = [ worn Buruma (Some Blue) [] [] ] }
            Legs =
                { empty.Legs with
                    LegExposure = [ BareLegs ] }
            Feet = { Shoes = [ worn Sneakers (Some Black) [] [] ] }
            Special =
                { empty.Special with
                    Markings = [ StarStickerOnFace ] }
            Belongings = [ tinted Phone None ] }

    // 首と肩と背中と腹は枠が全て空なので、部位ごと書かれない。
    // 持ち物は部位に属さないので、一段目の項目になる。
    Assert.Equal(
        String.concat
            "\n"
            [ "- 頭"
              "  - ヘイロー: `black_halo`"
              "  - 髪色: `purple_hair`"
              "  - 髪の長さ: `very_long_hair`"
              "  - 髪型: `ponytail`"
              "- 顔"
              "  - 瞳の色: `blue_eyes`"
              "- 胸"
              "  - 上衣: `black_t-shirt, blue_open_off-shoulder_track_jacket`"
              "  - 胸の小物: `lanyard, id_card`"
              "- 腕"
              "  - 袖: `short_sleeves`"
              "- 腰"
              "  - 下衣: `blue_buruma`"
              "- 脚"
              "  - 脚の露出: `bare_legs`"
              "- 足"
              "  - 靴: `black_sneakers`"
              "- 特殊"
              "  - 模様: `star_sticker_on_face`"
              "- 持ち物: `phone`" ],
        BluePrompt.Appearance.Writer.render appearance
    )
