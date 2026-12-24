/// 見た目の全ての枠の読み方。
/// 枠の並びと読んだ値を入れる先に加えて、着方や一緒に付いたタグで入れる枠を振り分ける規則を持つ。
module BluePrompt.Appearance.Slots

open BluePrompt.Appearance.Narrowing
open BluePrompt.Appearance.Slot
open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Vocabulary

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

let private pending (update: Pending -> Pending) (appearance: Appearance) : Appearance =
    { appearance with
        Pending = update appearance.Pending }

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

/// かぶり物の、由来を問わない上位グラフ。頭の枠と背中の枠へ分けた後で、それぞれの中で寄せるのに使う。
let private headwearGraph: HypernymGraph<HeadwearKind> = combined headwearHypernymy

/// 眼鏡と仮面の、由来を問わない上位グラフ。顔の枠と頭の枠へ分けた後で、それぞれの中で寄せるのに使う。
let private faceWearGraph: HypernymGraph<FaceWearKind> = combined faceWearHypernymy

/// 全ての枠の読み方。並びはAppearanceの枠の順。
///
/// 付け耳の種類の枠は、体の耳と同じ語彙なのでここには置かない。
/// 耳として読んだ後に、付け耳のタグが一緒にあるかどうかで振り分ける。
///
/// 頭に上げた眼鏡と背中に下げたかぶり物も、専用の読み方を置かない。
/// 顔の装着物とかぶり物として読んで、着方がOnHeadかOnBackなら、そちらの枠へ入れる。
/// 頭に上げた仮面のような眼鏡ではないものは、着方を付けたまま顔の装着物に残す。
let slots: Slot list =
    [ slot "種族" asKind species flat (fun found -> whole (fun part -> { part with Species = found }))
      slot "体格" asKind build flat (fun found -> whole (fun part -> { part with Build = found }))
      single "肌の色" skin flat (fun found -> whole (fun part -> { part with Skin = found }))
      slot "衣装の系統" asGarment outfitStyle outfitStyleHypernymy (fun found ->
          whole (fun part -> { part with OutfitStyle = found }))
      slot "重ね着" asKind layering layeringHypernymy (fun found ->
          whole (fun part -> { part with Layering = found }))
      slot "ヘイロー" asColored halo haloHypernymy (fun found ->
          head (fun part -> { part with Halo = found }))
      slot "髪色" asKind hairColor flat (fun found ->
          head (fun part -> { part with HairColor = found }))
      slot "髪の配色" asKind hairColoring hairColoringHypernymy (fun found ->
          head (fun part -> { part with HairColoring = found }))
      single "髪の長さ" hairLength hairLengthHypernymy (fun found ->
          head (fun part -> { part with HairLength = found }))
      slot "髪質" asKind hairTexture flat (fun found ->
          head (fun part -> { part with HairTexture = found }))
      slot "髪型" asKind hairstyle hairstyleHypernymy (fun found ->
          head (fun part -> { part with Hairstyle = found }))
      single "アホ毛" ahoge ahogeHypernymy (fun found ->
          head (fun part -> { part with Ahoge = found }))
      slot "前髪" asKind bangs flat (fun found -> head (fun part -> { part with Bangs = found }))
      single "横髪" sidelocks sidelocksHypernymy (fun found ->
          head (fun part -> { part with Sidelocks = found }))
      slot "耳" asKind ears earsHypernymy (fun found ->
          head (fun part -> { part with Ears = found }))
      slot "耳の特徴" asKind earTrait flat (fun found ->
          head (fun part -> { part with EarTraits = found }))
      slot "角" asColored horns hornsHypernymy (fun found ->
          head (fun part -> { part with Horns = found }))
      slotWith "かぶり物" asGarment headwear headwearHypernymy (fun found ->
          let onBack, onHead =
              found |> List.partition (fun item -> List.contains OnBack item.Wearing)

          back (fun part ->
              { part with
                  HeadwearOnBack = gather asGarment headwearGraph onBack })
          >> head (fun part ->
              { part with
                  Headwear = gather asGarment headwearGraph onHead }))
      slot "かぶり物の飾り" asGarment hatOrnament hatOrnamentHypernymy (fun found ->
          head (fun part -> { part with HatOrnaments = found }))
      slot "髪飾り" asGarment hairOrnament hairOrnamentHypernymy (fun found ->
          head (fun part -> { part with HairOrnaments = found }))
      slot "頭の装着物" asGarment headGear headGearHypernymy (fun found ->
          head (fun part -> { part with HeadGear = found }))
      slot "目と眉の形" asKind eyeShape flat (fun found ->
          face (fun part -> { part with EyeShape = found }))
      slot "瞳の色" asKind eyeColor flat (fun found ->
          face (fun part -> { part with EyeColor = found }))
      slot "瞳の配色" asKind eyeColoring eyeColoringHypernymy (fun found ->
          face (fun part -> { part with EyeColoring = found }))
      slotWith "顔の装着物" asGarment faceWear faceWearHypernymy (fun found ->
          let onHead, onFace =
              found
              |> List.partition (fun item ->
                  List.contains OnHead item.Wearing && List.contains item.Kind eyewearKinds)

          head (fun part ->
              { part with
                  EyewearOnHead = gather asGarment faceWearGraph onHead })
          >> face (fun part ->
              { part with
                  FaceWear = gather asGarment faceWearGraph onFace }))
      slot "耳飾り" asGarment earrings earringsHypernymy (fun found ->
          face (fun part -> { part with Earrings = found }))
      slot "襟" asGarment collar collarHypernymy (fun found ->
          neck (fun part -> { part with Collar = found }))
      slot "首元" asGarment neckwear neckwearHypernymy (fun found ->
          neck (fun part -> { part with Neckwear = found }))
      slot "肩の小物" asGarment shoulderAccessory flat (fun found ->
          shoulders (fun part ->
              { part with
                  ShoulderAccessories = found }))
      slot "肩の露出" asKind shoulderExposure flat (fun found ->
          shoulders (fun part -> { part with ShoulderExposure = found }))
      single "胸の大きさ" breastSize flat (fun found ->
          chest (fun part -> { part with BreastSize = found }))
      slot "上衣" asGarment top topHypernymy (fun found ->
          chest (fun part -> { part with Tops = found }))
      slot "胸の小物" asGarment chestAccessory flat (fun found ->
          chest (fun part -> { part with ChestAccessories = found }))
      slot "胸の露出" asKind chestExposure chestExposureHypernymy (fun found ->
          chest (fun part -> { part with ChestExposure = found }))
      slot "翼" asColored wings wingsHypernymy (fun found ->
          back (fun part -> { part with Wings = found }))
      slot "翼の特徴" asKind wingTrait flat (fun found ->
          back (fun part -> { part with WingTraits = found }))
      slot "背中の小物" asGarment backAccessory flat (fun found ->
          back (fun part -> { part with BackAccessories = found }))
      slot "背中の露出" asKind backExposure flat (fun found ->
          back (fun part -> { part with BackExposure = found }))
      slot "袖" asGarment sleeves sleevesHypernymy (fun found ->
          arms (fun part -> { part with Sleeves = found }))
      slot "腕の装身具" asGarment armAccessory flat (fun found ->
          arms (fun part -> { part with ArmAccessories = found }))
      slot "手袋" asGarment gloves glovesHypernymy (fun found ->
          arms (fun part -> { part with Gloves = found }))
      slot "腕の露出" asKind armExposure flat (fun found ->
          arms (fun part -> { part with ArmExposure = found }))
      slot "腹の露出" asKind bellyExposure flat (fun found ->
          belly (fun _ -> { BellyExposure = found }))
      slot "尾" asColored tail tailHypernymy (fun found ->
          waist (fun part -> { part with Tail = found }))
      single "尾の本数" tailCount tailCountHypernymy (fun found ->
          waist (fun part -> { part with TailCount = found }))
      slot "下衣" asGarment bottom bottomHypernymy (fun found ->
          waist (fun part -> { part with Bottoms = found }))
      slot "腰の小物" asGarment waistAccessory waistAccessoryHypernymy (fun found ->
          waist (fun part -> { part with WaistAccessories = found }))
      slot "腰の露出" asKind waistExposure flat (fun found ->
          waist (fun part -> { part with WaistExposure = found }))
      slot "レッグウェア" asGarment legwear legwearHypernymy (fun found ->
          legs (fun part -> { part with Legwear = found }))
      slot "脚の小物" asGarment legAccessory flat (fun found ->
          legs (fun part -> { part with LegAccessories = found }))
      slot "脚の露出" asKind legExposure flat (fun found ->
          legs (fun part -> { part with LegExposure = found }))
      slot "靴" asGarment shoes shoesHypernymy (fun found -> feet (fun _ -> { Shoes = found }))
      slot "人外の肌" asColored inhumanSkin flat (fun found ->
          special (fun part -> { part with InhumanSkin = found }))
      slot "特殊な瞳" asColored pupils pupilsHypernymy (fun found ->
          special (fun part -> { part with Pupils = found }))
      slot "牙" asKind fang fangHypernymy (fun found ->
          special (fun part -> { part with Fangs = found }))
      slot "ほくろ" asKind mole moleHypernymy (fun found ->
          special (fun part -> { part with Moles = found }))
      slot "模様" asKind marking markingHypernymy (fun found ->
          special (fun part -> { part with Markings = found }))
      slot "傷" asKind injury injuryHypernymy (fun found ->
          special (fun part -> { part with Injuries = found }))
      slot "刺青" asKind tattoo tattooHypernymy (fun found ->
          special (fun part -> { part with Tattoos = found }))
      slot "人外の部位" asKind inhumanPart inhumanPartHypernymy (fun found ->
          special (fun part -> { part with InhumanParts = found }))
      slot "機械の部位" asKind mechanicalPart flat (fun found ->
          special (fun part -> { part with MechanicalParts = found }))
      slot "化粧" asColored makeup makeupHypernymy (fun found ->
          special (fun part -> { part with Makeup = found }))
      slot "固有の小道具" asKind signatureProp signaturePropHypernymy (fun found ->
          special (fun part -> { part with SignatureProps = found }))
      slot "持ち物" asColored belonging belongingHypernymy (fun found appearance ->
          { appearance with Belongings = found }) ]

/// 置き場所の保留へ入れたタグの、結果での枠の名前。
[<Literal>]
let private pendingLabel = "置き場所の保留"

/// 置き場所の保留の読み方。どの枠の語彙でも読めなかったタグを、上から順に試す。
/// 位置を言わない小物か、どの衣服の話なのかを言わない服の状態と細部なら読める。
/// 枠の語彙を先に試すので、枠が決まるタグが保留へ入ることは無い。
///
/// 服の状態の語は細部や着方の語を含むので、小物として読む前に試す。
let pendingSlots: Slot list =
    [ slot pendingLabel asKind pendingState flat (fun found ->
          pending (fun part -> { part with States = found }))
      slot pendingLabel asGarment pendingItem pendingItemHypernymy (fun found ->
          pending (fun part -> { part with Items = found }))
      slot pendingLabel asKind detail detailHypernymy (fun found ->
          pending (fun part -> { part with Details = found })) ]

/// 付け耳のタグが一緒にあれば、耳として読んだ種類を付け耳の種類へ移す。
/// 兎耳や猫耳のタグは、体の耳にも付け耳にも同じ表記が使われるため。
let moveFakeEars (appearance: Appearance) : Appearance =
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
/// 移した後は同じ枠の値になるので、もう一度上位グラフで寄せる。
/// 種類を言わない眼鏡の値は、種類の分かる値が一緒にあればそちらへ寄るので、同じ物を二重に数えない。
///
/// 頭に上げた眼鏡の枠には眼鏡の種類の値しか入らないので、
/// 頭に上げた仮面のような眼鏡ではないものをきっかけに、顔の眼鏡が移ることは無い。
///
/// 顔に眼鏡を掛けた上で、別の眼鏡を頭に上げている姿は正しく読めない。
/// そういう姿は稀なので、頭に上げたものを顔に着けていると読む誤りを避ける方を採る。
let moveEyewearOnHead (appearance: Appearance) : Appearance =
    match appearance.Head.EyewearOnHead with
    | [] -> appearance
    | onHead ->
        let moving, staying =
            appearance.Face.FaceWear
            |> List.partition (fun item -> List.contains item.Kind eyewearKinds)

        { appearance with
            Head =
                { appearance.Head with
                    EyewearOnHead =
                        onHead
                        @ (moving
                           |> List.map (fun item ->
                               { item with
                                   Wearing = OnHead :: item.Wearing |> List.distinct }))
                        |> gather asGarment faceWearGraph }
            Face =
                { appearance.Face with
                    FaceWear = staying } }
