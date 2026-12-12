/// 頻度の付いたタグの並びから、見た目の型への読み取り。
/// タグを枠ごとの語彙で読んで、読めた枠へ値を入れる。
///
/// タグがどこから来たのかは知らない。受け取るのはタグの表記と頻度の組だけで、
/// 人の判断を挟まずに、閾値と語彙だけで機械的に決める。
/// 読めなかったタグと、どの枠か決められなかったタグは、黙って落とさずに結果へ残す。
/// 語彙の漏れと、置き場所の規則の不足が、そこから分かる。
module BluePrompt.Appearance.Reader

open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Vocabulary

/// 観測したタグ1つ。
type Observation =
    {
        /// タグの表記。
        Tag: string
        /// 対象の投稿のうち、このタグが付いている割合。0から1。
        Frequency: float
    }

/// 読み取りの結果。
type Reading =
    {
        /// 読めたタグを入れた見た目。
        Appearance: Appearance
        /// 枠へ入れたタグと、入れた枠の名前。頻度の高い順。
        Placed: (Observation * string) list
        /// 複数の枠の語彙で読めて、どの枠か決められなかったタグと、読めた枠の名前。
        Ambiguous: (Observation * string list) list
        /// 見た目ではないので読まなかったタグと、その理由。
        Ignored: (Observation * string) list
        /// どの枠の語彙でも読めず、読まない語の一覧にも無かったタグ。
        Unread: Observation list
    }

/// 見た目ではないので読まないタグ。読まない理由ごとに分けて持つ。
/// 理由で分けておくと、後で表情だけを別の用途に使う、のような見直しがしやすい。
///
/// ここへ入れるのは、キャラクターの姿ではなく、絵ごとに変わる事柄を表すタグだけにする。
/// 見た目の話だが広すぎて枠へ入れられないタグや、扱いを決めていないタグは入れない。
/// 入れてしまうと読めなかったタグの集計から消えて、決めていないことが見えなくなる。
let private ignoredTags: (string * string list) list =
    [ "人数と関係",
      [ "1girl"
        "solo"
        "multiple_girls"
        "2girls"
        "3girls"
        "1boy"
        "twins"
        "sisters"
        "siblings" ]
      "表情",
      [ "blush"
        "open_mouth"
        "smile"
        "closed_mouth"
        "closed_eyes"
        "grin"
        "one_eye_closed"
        "teeth"
        "sweat"
        "sparkling_eyes"
        "unusually_open_eyes"
        "+_+" ]
      "視線と姿勢と仕草",
      [ "looking_at_viewer"
        "sitting"
        "standing"
        "v"
        // 何を持っているかを言わない語。持ち物そのものは別のタグが表す。
        "holding" ]
      "構図と背景",
      [ "simple_background"
        "white_background"
        "full_body"
        "cowboy_shot"
        "outdoors"
        "beach"
        "onsen" ]
      "絵の中の状態", [ "wet"; "wet_clothes"; "wet_shirt"; "blood"; "electricity" ]
      // 衣装違いのタグで引いた対象に付くのは当然で、姿については何も言っていない。
      "衣装違いや企画の印", [ "official_alternate_costume"; "alternate_costume"; "crossover"; "christmas" ]
      "所属",
      [ "rabbit_platoon_(blue_archive)"
        "problem_solver_68_(blue_archive)"
        "prefect_team_(blue_archive)"
        "gourmet_research_society_(blue_archive)"
        "after-school_sweets_club_(blue_archive)"
        "cleaning_&_clearing_(blue_archive)" ]
      "露出の過激な語", [ "nipples"; "ass"; "underwear" ]
      "銃の型番", [ "beretta_92"; "beretta_1301" ]
      "一緒に写るもの", [ "bird"; "mouse_(animal)"; "bicycle"; "skateboard" ]
      // 髪型が素の衣装と違うという印。見た目は姿ごとに独立して読むので、その姿の髪型のタグがあれば足りる。
      "素の衣装と違うという印", [ "official_alternate_hairstyle" ]
      "絵の雰囲気", [ "yume_kawaii" ]
      // 爪が描かれているというだけの語。長い爪は別のタグが表す。
      "体の部位が描かれているだけの語", [ "fingernails" ] ]

/// 読まないタグから、読まない理由への対応。
let private ignoredReasons: Map<string, string> =
    ignoredTags
    |> List.collect (fun (reason, tags) -> tags |> List.map (fun tag -> key tag, reason))
    |> Map.ofList

/// 枠1つの読み方。タグをその枠の語彙で読めたら、見た目へ値を足す関数を返す。
type private Slot =
    { Label: string
      Read: string -> (Appearance -> Appearance) option }

/// 語彙と、読めた値を見た目へ足す関数から、枠の読み方を作る。
let private slot
    (label: string)
    (vocabulary: Vocabulary<'T>)
    (add: 'T -> Appearance -> Appearance)
    : Slot =
    { Label = label
      Read = fun tag -> vocabulary.TryParse tag |> Option.map add }

/// 値を並びの末尾へ足す。同じ値が既にあれば足さない。
/// 別の表記が同じ値に読まれた時に、値が重ならないようにする。
let private append (value: 'T) (values: 'T list) : 'T list =
    if List.contains value values then
        values
    else
        values @ [ value ]

/// 値が1つに決まる枠へ値を入れる。既に値があれば入れない。
/// タグは頻度の高い順に読むので、最も頻度の高い値が残る。
let private first (value: 'T) (current: 'T option) : 'T option =
    current |> Option.orElse (Some value)

let private whole (update: Whole -> Whole) (appearance: Appearance) : Appearance =
    { appearance with
        Whole = update appearance.Whole }

let private head (update: Head -> Head) (appearance: Appearance) : Appearance =
    { appearance with
        Head = update appearance.Head }

let private face (update: Face -> Face) (appearance: Appearance) : Appearance =
    { appearance with
        Face = update appearance.Face }

let private neck (update: Neck -> Neck) (appearance: Appearance) : Appearance =
    { appearance with
        Neck = update appearance.Neck }

let private shoulders (update: Shoulders -> Shoulders) (appearance: Appearance) : Appearance =
    { appearance with
        Shoulders = update appearance.Shoulders }

let private chest (update: Chest -> Chest) (appearance: Appearance) : Appearance =
    { appearance with
        Chest = update appearance.Chest }

let private back (update: Back -> Back) (appearance: Appearance) : Appearance =
    { appearance with
        Back = update appearance.Back }

let private arms (update: Arms -> Arms) (appearance: Appearance) : Appearance =
    { appearance with
        Arms = update appearance.Arms }

let private belly (update: Belly -> Belly) (appearance: Appearance) : Appearance =
    { appearance with
        Belly = update appearance.Belly }

let private waist (update: Waist -> Waist) (appearance: Appearance) : Appearance =
    { appearance with
        Waist = update appearance.Waist }

let private legs (update: Legs -> Legs) (appearance: Appearance) : Appearance =
    { appearance with
        Legs = update appearance.Legs }

let private feet (update: Feet -> Feet) (appearance: Appearance) : Appearance =
    { appearance with
        Feet = update appearance.Feet }

let private special (update: Special -> Special) (appearance: Appearance) : Appearance =
    { appearance with
        Special = update appearance.Special }

/// 眼鏡の種類。仮面や眼帯のような、眼鏡ではない顔の装着物を含まない。
/// 頭に上げた眼鏡の枠へ入れるのは、この種類だけにする。
let private eyewearKinds: FaceWearKind list =
    [ Glasses
      SemiRimlessGlasses
      RoundGlasses
      Sunglasses
      Goggles
      SkiGoggles
      TintedEyewear
      UnderRimEyewear
      TeardropFramedGlasses ]

/// 全ての枠の読み方。並びはAppearanceの枠の順。
///
/// 付け耳の種類の枠は、体の耳と同じ語彙なのでここには置かない。
/// 耳として読んだ後に、付け耳のタグが一緒にあるかどうかで振り分ける。
///
/// 頭に上げた眼鏡と背中に下げたかぶり物も、専用の読み方を置かない。
/// 顔の装着物とかぶり物として読んで、着方がOnHeadかOnBackなら、そちらの枠へ入れる。
/// 頭に上げた仮面のような眼鏡ではないものは、着方を付けたまま顔の装着物に残す。
let private slots: Slot list =
    [ slot "種族" species (fun value ->
          whole (fun part ->
              { part with
                  Species = append value part.Species }))
      slot "体格" build (fun value ->
          whole (fun part ->
              { part with
                  Build = append value part.Build }))
      slot "肌の色" skin (fun value ->
          whole (fun part ->
              { part with
                  Skin = first value part.Skin }))
      slot "衣装の系統" outfitStyle (fun value ->
          whole (fun part ->
              { part with
                  OutfitStyle = append value part.OutfitStyle }))
      slot "重ね着" layering (fun value ->
          whole (fun part ->
              { part with
                  Layering = append value part.Layering }))
      slot "ヘイロー" halo (fun value ->
          head (fun part ->
              { part with
                  Halo = append value part.Halo }))
      slot "髪色" hairColor (fun value ->
          head (fun part ->
              { part with
                  HairColor = append value part.HairColor }))
      slot "髪の配色" hairColoring (fun value ->
          head (fun part ->
              { part with
                  HairColoring = append value part.HairColoring }))
      slot "髪の長さ" hairLength (fun value ->
          head (fun part ->
              { part with
                  HairLength = first value part.HairLength }))
      slot "髪質" hairTexture (fun value ->
          head (fun part ->
              { part with
                  HairTexture = append value part.HairTexture }))
      slot "髪型" hairstyle (fun value ->
          head (fun part ->
              { part with
                  Hairstyle = append value part.Hairstyle }))
      slot "アホ毛" ahoge (fun value ->
          head (fun part ->
              { part with
                  Ahoge = first value part.Ahoge }))
      slot "前髪" bangs (fun value ->
          head (fun part ->
              { part with
                  Bangs = append value part.Bangs }))
      slot "横髪" sidelocks (fun value ->
          head (fun part ->
              { part with
                  Sidelocks = first value part.Sidelocks }))
      slot "耳" ears (fun value ->
          head (fun part ->
              { part with
                  Ears = append value part.Ears }))
      slot "耳の特徴" earTrait (fun value ->
          head (fun part ->
              { part with
                  EarTraits = append value part.EarTraits }))
      slot "角" horns (fun value ->
          head (fun part ->
              { part with
                  Horns = append value part.Horns }))
      slot "かぶり物" headwear (fun value ->
          if List.contains OnBack value.Wearing then
              back (fun part ->
                  { part with
                      HeadwearOnBack = append value part.HeadwearOnBack })
          else
              head (fun part ->
                  { part with
                      Headwear = append value part.Headwear }))
      slot "かぶり物の飾り" hatOrnament (fun value ->
          head (fun part ->
              { part with
                  HatOrnaments = append value part.HatOrnaments }))
      slot "髪飾り" hairOrnament (fun value ->
          head (fun part ->
              { part with
                  HairOrnaments = append value part.HairOrnaments }))
      slot "頭の装着物" headGear (fun value ->
          head (fun part ->
              { part with
                  HeadGear = append value part.HeadGear }))
      slot "目と眉の形" eyeShape (fun value ->
          face (fun part ->
              { part with
                  EyeShape = append value part.EyeShape }))
      slot "瞳の色" eyeColor (fun value ->
          face (fun part ->
              { part with
                  EyeColor = append value part.EyeColor }))
      slot "瞳の配色" eyeColoring (fun value ->
          face (fun part ->
              { part with
                  EyeColoring = append value part.EyeColoring }))
      slot "顔の装着物" faceWear (fun value ->
          if List.contains OnHead value.Wearing && List.contains value.Kind eyewearKinds then
              head (fun part ->
                  { part with
                      EyewearOnHead = append value part.EyewearOnHead })
          else
              face (fun part ->
                  { part with
                      FaceWear = append value part.FaceWear }))
      slot "耳飾り" earrings (fun value ->
          face (fun part ->
              { part with
                  Earrings = append value part.Earrings }))
      slot "襟" collar (fun value ->
          neck (fun part ->
              { part with
                  Collar = append value part.Collar }))
      slot "首元" neckwear (fun value ->
          neck (fun part ->
              { part with
                  Neckwear = append value part.Neckwear }))
      slot "肩の小物" shoulderAccessory (fun value ->
          shoulders (fun part ->
              { part with
                  ShoulderAccessories = append value part.ShoulderAccessories }))
      slot "肩の露出" shoulderExposure (fun value ->
          shoulders (fun part ->
              { part with
                  ShoulderExposure = append value part.ShoulderExposure }))
      slot "胸の大きさ" breastSize (fun value ->
          chest (fun part ->
              { part with
                  BreastSize = first value part.BreastSize }))
      slot "胸の特徴" breastTrait (fun value ->
          chest (fun part ->
              { part with
                  BreastTraits = append value part.BreastTraits }))
      slot "上衣" top (fun value ->
          chest (fun part ->
              { part with
                  Tops = append value part.Tops }))
      slot "胸の小物" chestAccessory (fun value ->
          chest (fun part ->
              { part with
                  ChestAccessories = append value part.ChestAccessories }))
      slot "胸の露出" chestExposure (fun value ->
          chest (fun part ->
              { part with
                  ChestExposure = append value part.ChestExposure }))
      slot "翼" wings (fun value ->
          back (fun part ->
              { part with
                  Wings = append value part.Wings }))
      slot "翼の特徴" wingTrait (fun value ->
          back (fun part ->
              { part with
                  WingTraits = append value part.WingTraits }))
      slot "背中の小物" backAccessory (fun value ->
          back (fun part ->
              { part with
                  BackAccessories = append value part.BackAccessories }))
      slot "背中の露出" backExposure (fun value ->
          back (fun part ->
              { part with
                  BackExposure = append value part.BackExposure }))
      slot "袖" sleeves (fun value ->
          arms (fun part ->
              { part with
                  Sleeves = append value part.Sleeves }))
      slot "腕の装身具" armAccessory (fun value ->
          arms (fun part ->
              { part with
                  ArmAccessories = append value part.ArmAccessories }))
      slot "手袋" gloves (fun value ->
          arms (fun part ->
              { part with
                  Gloves = append value part.Gloves }))
      slot "腕の露出" armExposure (fun value ->
          arms (fun part ->
              { part with
                  ArmExposure = append value part.ArmExposure }))
      slot "腹の露出" bellyExposure (fun value ->
          belly (fun part -> { BellyExposure = append value part.BellyExposure }))
      slot "尾" tail (fun value ->
          waist (fun part ->
              { part with
                  Tail = append value part.Tail }))
      slot "尾の本数" tailCount (fun value ->
          waist (fun part ->
              { part with
                  TailCount = first value part.TailCount }))
      slot "下衣" bottom (fun value ->
          waist (fun part ->
              { part with
                  Bottoms = append value part.Bottoms }))
      slot "腰の小物" waistAccessory (fun value ->
          waist (fun part ->
              { part with
                  WaistAccessories = append value part.WaistAccessories }))
      slot "腰の露出" waistExposure (fun value ->
          waist (fun part ->
              { part with
                  WaistExposure = append value part.WaistExposure }))
      slot "レッグウェア" legwear (fun value ->
          legs (fun part ->
              { part with
                  Legwear = append value part.Legwear }))
      slot "脚の小物" legAccessory (fun value ->
          legs (fun part ->
              { part with
                  LegAccessories = append value part.LegAccessories }))
      slot "脚の露出" legExposure (fun value ->
          legs (fun part ->
              { part with
                  LegExposure = append value part.LegExposure }))
      slot "靴" shoes (fun value -> feet (fun part -> { Shoes = append value part.Shoes }))
      slot "人外の肌" inhumanSkin (fun value ->
          special (fun part ->
              { part with
                  InhumanSkin = append value part.InhumanSkin }))
      slot "特殊な瞳" pupils (fun value ->
          special (fun part ->
              { part with
                  Pupils = append value part.Pupils }))
      slot "牙" fang (fun value ->
          special (fun part ->
              { part with
                  Fangs = append value part.Fangs }))
      slot "ほくろ" mole (fun value ->
          special (fun part ->
              { part with
                  Moles = append value part.Moles }))
      slot "模様" marking (fun value ->
          special (fun part ->
              { part with
                  Markings = append value part.Markings }))
      slot "傷" injury (fun value ->
          special (fun part ->
              { part with
                  Injuries = append value part.Injuries }))
      slot "刺青" tattoo (fun value ->
          special (fun part ->
              { part with
                  Tattoos = append value part.Tattoos }))
      slot "人外の部位" inhumanPart (fun value ->
          special (fun part ->
              { part with
                  InhumanParts = append value part.InhumanParts }))
      slot "機械の部位" mechanicalPart (fun value ->
          special (fun part ->
              { part with
                  MechanicalParts = append value part.MechanicalParts }))
      slot "化粧" makeup (fun value ->
          special (fun part ->
              { part with
                  Makeup = append value part.Makeup }))
      slot "固有の小道具" signatureProp (fun value ->
          special (fun part ->
              { part with
                  SignatureProps = append value part.SignatureProps }))
      slot "持ち物" belonging (fun value appearance ->
          { appearance with
              Belongings = append value appearance.Belongings }) ]

/// 付け耳のタグが一緒にあれば、耳として読んだ種類を付け耳の種類へ移す。
/// 兎耳や猫耳のタグは、体の耳にも付け耳にも同じ表記が使われるため。
let private moveFakeEars (appearance: Appearance) : Appearance =
    if appearance.Head.HeadGear |> List.exists (fun gear -> gear.Kind = FakeAnimalEars) then
        { appearance with
            Head =
                { appearance.Head with
                    Ears = []
                    FakeEars = appearance.Head.FakeEars @ appearance.Head.Ears } }
    else
        appearance

/// 頭に上げた眼鏡のタグが一緒にあれば、顔の装着物として読んだ眼鏡を頭の側へ移す。
/// danbooruは頭に上げていることを`eyewear_on_head`で、眼鏡の種類を`sunglasses`で、
/// 別々のタグとして書くので、種類のタグだけを読むと顔に着けていることになってしまう。
/// 移した後は、種類を言わない眼鏡の値を、種類の分かる値があれば消す。同じ物を二重に数えないため。
///
/// 頭に上げた眼鏡の枠には眼鏡の種類の値しか入らないので、
/// 頭に上げた仮面のような眼鏡ではないものをきっかけに、顔の眼鏡が移ることは無い。
///
/// 顔に眼鏡を掛けた上で、別の眼鏡を頭に上げている姿は正しく読めない。
/// そういう姿は稀なので、頭に上げたものを顔に着けていると読む誤りを避ける方を採る。
let private moveEyewearOnHead (appearance: Appearance) : Appearance =
    match appearance.Head.EyewearOnHead with
    | [] -> appearance
    | onHead ->
        let moving, staying =
            appearance.Face.FaceWear
            |> List.partition (fun item -> List.contains item.Kind eyewearKinds)

        let all =
            onHead
            @ (moving
               |> List.map (fun item ->
                   { item with
                       Wearing = OnHead :: item.Wearing |> List.distinct }))
            |> mergeGarments

        let specific = all |> List.filter (fun item -> item.Kind <> Glasses)

        { appearance with
            Head =
                { appearance.Head with
                    EyewearOnHead = if List.isEmpty specific then all else specific }
            Face =
                { appearance.Face with
                    FaceWear = staying } }

/// 同じ種類の値を1つに畳む。
/// `halo`と`blue_halo`、`shirt`と`white_shirt`のように、
/// 種類だけのタグと色や細部を付けたタグが別々に観測されるため。
let private merge (appearance: Appearance) : Appearance =
    { appearance with
        Whole =
            { appearance.Whole with
                OutfitStyle = mergeGarments appearance.Whole.OutfitStyle }
        Head =
            { appearance.Head with
                Halo = mergeColored appearance.Head.Halo
                Horns = mergeColored appearance.Head.Horns
                Headwear = mergeGarments appearance.Head.Headwear
                HatOrnaments = mergeGarments appearance.Head.HatOrnaments
                HairOrnaments = mergeGarments appearance.Head.HairOrnaments
                HeadGear = mergeGarments appearance.Head.HeadGear
                EyewearOnHead = mergeGarments appearance.Head.EyewearOnHead }
        Face =
            { appearance.Face with
                FaceWear = mergeGarments appearance.Face.FaceWear
                Earrings = mergeGarments appearance.Face.Earrings }
        Neck =
            { Collar = mergeGarments appearance.Neck.Collar
              Neckwear = mergeGarments appearance.Neck.Neckwear }
        Shoulders =
            { appearance.Shoulders with
                ShoulderAccessories = mergeGarments appearance.Shoulders.ShoulderAccessories }
        Chest =
            { appearance.Chest with
                Tops = mergeGarments appearance.Chest.Tops
                ChestAccessories = mergeGarments appearance.Chest.ChestAccessories }
        Back =
            { appearance.Back with
                Wings = mergeColored appearance.Back.Wings
                BackAccessories = mergeGarments appearance.Back.BackAccessories
                HeadwearOnBack = mergeGarments appearance.Back.HeadwearOnBack }
        Arms =
            { appearance.Arms with
                Sleeves = mergeGarments appearance.Arms.Sleeves
                ArmAccessories = mergeGarments appearance.Arms.ArmAccessories
                Gloves = mergeGarments appearance.Arms.Gloves }
        Waist =
            { appearance.Waist with
                Tail = mergeColored appearance.Waist.Tail
                Bottoms = mergeGarments appearance.Waist.Bottoms
                WaistAccessories = mergeGarments appearance.Waist.WaistAccessories }
        Legs =
            { appearance.Legs with
                Legwear = mergeGarments appearance.Legs.Legwear
                LegAccessories = mergeGarments appearance.Legs.LegAccessories }
        Feet = { Shoes = mergeGarments appearance.Feet.Shoes }
        Special =
            { appearance.Special with
                InhumanSkin = mergeColored appearance.Special.InhumanSkin
                Pupils = mergeColored appearance.Special.Pupils
                Makeup = mergeColored appearance.Special.Makeup }
        Belongings = mergeColored appearance.Belongings
        Pending =
            { appearance.Pending with
                Items = mergeGarments appearance.Pending.Items } }

/// 置き場所の保留へ入れたタグの、結果での枠の名前。
[<Literal>]
let private pendingLabel = "置き場所の保留"

/// どの枠の語彙でも読めなかったタグを、置き場所の保留として読む。
/// 位置を言わない小物か、どの衣服の話なのかを言わない服の状態と細部なら読める。
/// 枠の語彙を先に試すので、枠が決まるタグが保留へ入ることは無い。
let private readPending (tag: string) : (Appearance -> Appearance) option =
    let pending (update: Pending -> Pending) (appearance: Appearance) : Appearance =
        { appearance with
            Pending = update appearance.Pending }

    let item () : (Appearance -> Appearance) option =
        pendingItem.TryParse tag
        |> Option.map (fun found ->
            pending (fun part ->
                { part with
                    Items = append found part.Items }))

    let state () : (Appearance -> Appearance) option =
        pendingState.TryParse tag
        |> Option.map (fun found ->
            pending (fun part ->
                { part with
                    States = append found part.States }))

    let floating () : (Appearance -> Appearance) option =
        detail.TryParse tag
        |> Option.map (fun found ->
            pending (fun part ->
                { part with
                    Details = append found part.Details }))

    // 服の状態の語は細部や着方の語を含むので、小物として読む前に試す。
    state () |> Option.orElseWith item |> Option.orElseWith floating

/// 頻度が閾値以上のタグを、頻度の高い順に読んで見た目にする。
/// 1つの枠の語彙でだけ読めたタグを、その枠へ入れる。
/// 複数の枠の語彙で読めたタグは、どの枠か決められないので入れずに残す。
/// 語彙は1つのタグが1つの枠でだけ読めるように作っているので、ここへ来るのは語彙の作りの誤りになる。
/// どの枠でも読めないが見た目の話だと分かるタグは、置き場所の保留へ入れる。
let read (threshold: float) (observations: Observation list) : Reading =
    let initial =
        { Appearance = empty
          Placed = []
          Ambiguous = []
          Ignored = []
          Unread = [] }

    let reading =
        observations
        |> List.filter (fun observation -> observation.Frequency >= threshold)
        |> List.sortByDescending _.Frequency
        |> List.fold
            (fun reading observation ->
                let readers =
                    slots
                    |> List.choose (fun slot ->
                        slot.Read observation.Tag |> Option.map (fun add -> slot.Label, add))

                let place (label: string) (add: Appearance -> Appearance) : Reading =
                    { reading with
                        Appearance = add reading.Appearance
                        Placed = (observation, label) :: reading.Placed }

                match readers with
                | [] ->
                    match
                        readPending observation.Tag,
                        Map.tryFind (key observation.Tag) ignoredReasons
                    with
                    | Some add, _ -> place pendingLabel add
                    | None, Some reason ->
                        { reading with
                            Ignored = (observation, reason) :: reading.Ignored }
                    | None, None ->
                        { reading with
                            Unread = observation :: reading.Unread }
                | [ label, add ] -> place label add
                | several ->
                    { reading with
                        Ambiguous = (observation, List.map fst several) :: reading.Ambiguous })
            initial

    { Appearance = reading.Appearance |> moveFakeEars |> moveEyewearOnHead |> merge
      Placed = List.rev reading.Placed
      Ambiguous = List.rev reading.Ambiguous
      Ignored = List.rev reading.Ignored
      Unread = List.rev reading.Unread }
