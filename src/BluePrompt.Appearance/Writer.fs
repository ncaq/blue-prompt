/// 見た目の型からMarkdownへの書き出し。
/// 部位を一段目、枠を二段目にした入れ子のリストにする。
///
///     - 頭
///       - ヘイロー: `blue_halo`
///       - 髪色: `black_hair`
///     - 胸
///       - 上衣: `white_collared_shirt, blue_track_jacket`
///
/// 値の正しさは型と語彙が書き出しの時点まで保証しているので、
/// 書き出した後の形は機械が読み直すためではなく、人とLLMが読みやすいことを優先する。
/// 値の無い枠は書かず、枠が全て空の部位は部位ごと書かない。
/// 書いていないことは「無い」か「普通」を表す。
///
/// 記事の木(Article)を経由せずに文字列を直接組み立てる。
/// 記事の木はインラインコードを持たず、文字として書くと表記の`_`がエスケープされるため。
/// 表記は語彙が定めた英数字と記号だけなので、エスケープは要らない。
module BluePrompt.Appearance.Writer

open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Vocabulary

/// 枠1つ。日本語の名前と、正規の表記にした値。
type private Slot = { Label: string; Tags: string list }

/// 値を並べて持つ枠。
let private slot (label: string) (vocabulary: Vocabulary<'T>) (values: 'T list) : Slot =
    { Label = label
      Tags = values |> List.map vocabulary.Render }

/// 値が1つに決まる枠。
let private single (label: string) (vocabulary: Vocabulary<'T>) (value: 'T option) : Slot =
    slot label vocabulary (Option.toList value)

let private whole (value: Whole) : Slot list =
    [ slot "種族" species value.Species
      slot "体格" build value.Build
      single "肌の色" skin value.Skin
      slot "衣装の系統" outfitStyle value.OutfitStyle
      slot "重ね着" layering value.Layering ]

let private head (value: Head) : Slot list =
    [ slot "ヘイロー" halo value.Halo
      slot "髪色" hairColor value.HairColor
      slot "髪の配色" hairColoring value.HairColoring
      single "髪の長さ" hairLength value.HairLength
      slot "髪質" hairTexture value.HairTexture
      slot "髪型" hairstyle value.Hairstyle
      single "アホ毛" ahoge value.Ahoge
      slot "前髪" bangs value.Bangs
      single "横髪" sidelocks value.Sidelocks
      slot "耳" ears value.Ears
      slot "耳の特徴" earTrait value.EarTraits
      slot "角" horns value.Horns
      slot "かぶり物" headwear value.Headwear
      slot "かぶり物の飾り" hatOrnament value.HatOrnaments
      slot "髪飾り" hairOrnament value.HairOrnaments
      slot "頭の装着物" headGear value.HeadGear
      slot "付け耳の種類" ears value.FakeEars
      slot "頭に上げた眼鏡" faceWear value.EyewearOnHead ]

let private face (value: Face) : Slot list =
    [ slot "目と眉の形" eyeShape value.EyeShape
      slot "瞳の色" eyeColor value.EyeColor
      slot "瞳の配色" eyeColoring value.EyeColoring
      slot "顔の装着物" faceWear value.FaceWear
      slot "耳飾り" earrings value.Earrings ]

let private neck (value: Neck) : Slot list =
    [ slot "襟" collar value.Collar; slot "首元" neckwear value.Neckwear ]

let private shoulders (value: Shoulders) : Slot list =
    [ slot "肩の小物" shoulderAccessory value.ShoulderAccessories
      slot "肩の露出" shoulderExposure value.ShoulderExposure ]

let private chest (value: Chest) : Slot list =
    [ single "胸の大きさ" breastSize value.BreastSize
      slot "胸の特徴" breastTrait value.BreastTraits
      slot "上衣" top value.Tops
      slot "胸の小物" chestAccessory value.ChestAccessories
      slot "胸の露出" chestExposure value.ChestExposure ]

let private back (value: Back) : Slot list =
    [ slot "翼" wings value.Wings
      slot "翼の特徴" wingTrait value.WingTraits
      slot "背中の小物" backAccessory value.BackAccessories
      slot "背中に下げたかぶり物" headwear value.HeadwearOnBack
      slot "背中の露出" backExposure value.BackExposure ]

let private arms (value: Arms) : Slot list =
    [ slot "袖" sleeves value.Sleeves
      slot "腕の装身具" armAccessory value.ArmAccessories
      slot "手袋" gloves value.Gloves
      slot "腕の露出" armExposure value.ArmExposure ]

let private belly (value: Belly) : Slot list =
    [ slot "腹の露出" bellyExposure value.BellyExposure ]

let private waist (value: Waist) : Slot list =
    [ slot "尾" tail value.Tail
      single "尾の本数" tailCount value.TailCount
      slot "下衣" bottom value.Bottoms
      slot "腰の小物" waistAccessory value.WaistAccessories
      slot "腰の露出" waistExposure value.WaistExposure ]

let private legs (value: Legs) : Slot list =
    [ slot "レッグウェア" legwear value.Legwear
      slot "脚の小物" legAccessory value.LegAccessories
      slot "脚の露出" legExposure value.LegExposure ]

let private feet (value: Feet) : Slot list = [ slot "靴" shoes value.Shoes ]

let private special (value: Special) : Slot list =
    [ slot "人外の肌" inhumanSkin value.InhumanSkin
      slot "特殊な瞳" pupils value.Pupils
      slot "牙" fang value.Fangs
      slot "ほくろ" mole value.Moles
      slot "模様" marking value.Markings
      slot "傷" injury value.Injuries
      slot "刺青" tattoo value.Tattoos
      slot "人外の部位" inhumanPart value.InhumanParts
      slot "機械の部位" mechanicalPart value.MechanicalParts
      slot "化粧" makeup value.Makeup
      slot "固有の小道具" signatureProp value.SignatureProps ]

/// 入れ子1段分の字下げ。
[<Literal>]
let private indent = "  "

/// 枠1つをリストの1項目にする。値の無い枠は書かない。
let private slotLine (prefix: string) (slot: Slot) : string option =
    match slot.Tags with
    | [] -> None
    | tags -> Some $"""%s{prefix}- %s{slot.Label}: `%s{String.concat ", " tags}`"""

/// 部位1つを、名前の項目と、その下へ入れ子にした枠の項目にする。
/// 枠が全て空の部位は部位ごと書かない。
let private partLines (label: string) (slots: Slot list) : string list =
    match slots |> List.choose (slotLine indent) with
    | [] -> []
    | lines -> $"- %s{label}" :: lines

/// 見た目をMarkdownの入れ子のリストとして書き出す。
/// 部位と枠の並びは型の定義の順で、頭から足へ読む順になる。
/// 持ち物は部位に属さないので、一段目の項目として部位の後に置く。
/// 置き場所の保留は、決めていないことが読み手に伝わるように、最後に分けて置く。
/// 全ての枠が空なら空文字を返す。
let render (appearance: Appearance) : string =
    [ partLines "全体" (whole appearance.Whole)
      partLines "頭" (head appearance.Head)
      partLines "顔" (face appearance.Face)
      partLines "首" (neck appearance.Neck)
      partLines "肩" (shoulders appearance.Shoulders)
      partLines "胸" (chest appearance.Chest)
      partLines "背中" (back appearance.Back)
      partLines "腕" (arms appearance.Arms)
      partLines "腹" (belly appearance.Belly)
      partLines "腰" (waist appearance.Waist)
      partLines "脚" (legs appearance.Legs)
      partLines "足" (feet appearance.Feet)
      partLines "特殊" (special appearance.Special)
      slotLine "" (slot "持ち物" belonging appearance.Belongings) |> Option.toList
      partLines
          "置き場所の保留"
          [ slot "小物" pendingItem appearance.Pending.Items
            slot "服の状態" pendingState appearance.Pending.States
            slot "細部" detail appearance.Pending.Details ] ]
    |> List.concat
    |> String.concat "\n"
