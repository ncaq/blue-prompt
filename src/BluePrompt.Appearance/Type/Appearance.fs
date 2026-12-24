/// 見た目の型。
/// 1人のキャラクターの1つの姿を、頭から足へ読む順の枠として持つ。
/// 姿は立ち絵に限らず、外部コラボの衣装のように立ち絵を持たないものも同じ型で書ける。
/// 部位ごとの型と、その枠に入る値の型と語彙は、同じ名前空間の部位ごとのモジュールに置いている。
///
/// 型そのものが記入のテンプレートで、
/// 部位のレコードの並びと、その中のフィールドの並びが、そのまま書く順になる。
///
/// 枠に入る値は全て属性ごとの型で、文字列のまま持つ枠は無い。
/// 型のすぐ後ろに同じ名前の語彙を置いて、値ごとの正規の表記を1つに定める。
/// 表記はdanbooruのタグを土台にするが、このリポジトリの中で閉じた語彙なので、
/// `white_collared_shirt`のように色と細部と種類を繋げた、danbooruには無い表記も正規の表記になる。
/// danbooruの`white_shirt, collared_shirt`のような書き方は、入力の別の表記として読める。
///
/// 値の間に上位と下位の関係がある語彙には、語彙の後ろに上位グラフの組を置く。
/// `double_bun`があれば`hair_bun`は言い直しでしかない、という関係を先に持っておいて、
/// 読み取りが一緒に観測された上位の値を下位の値へ寄せるのに使う。
/// 枠をまたぐ関係は持たない。
/// 上衣の`bikini`と衣装の系統の`swimsuit`のように、枠が違えば答えている問いも違うので、両方を残す。
/// danbooru由来のグラフと曖昧グラフの辺は、
/// 2026-12-24にdanbooruの一般タグの有効な含意を全て取って、過不足が無いことを確かめたもの。
/// 語彙へケースを足す時は、そのタグの含意をdanbooruのタグのwikiか、
/// `https://danbooru.donmai.us/tag_implications?search[antecedent_name]=<タグ>`で確かめて、
/// 当てはまるグラフへ辺を足す。
///
/// 部位の中は体を先に、身に着けるものを後に並べる。
/// 体の値は衣装を替えても変わらない「固有」で、身に着けるものは衣装ごとに変わる「衣装」になる。
/// 固有が部位ごとに前半へまとまるので、衣装違いでは各部位の後半だけが変わる。
/// ただし区分は既定の扱いで、髪型のように衣装で変わる固有もあるため、
/// 同じ値でも姿ごとに毎回書いて、1つの値だけで完結させる。
///
/// 値の無い枠は空のリストかNoneにする。
/// 書いていないことは「無い」か「普通」を表す。
/// 胸の大きさがNoneなら普通で、角が空なら角は無い。
/// 写っていない部位も空にする。
///
/// 表情、視線、姿勢、背景は画像ごとに変わるもので、見た目ではないので持たない。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Appearance

/// 1人のキャラクターの1つの姿の見た目。
/// フィールドの順が読む順で、前を先に読むので胸の後に背中が、
/// 手足は付け根を読み終えた後に来るので背中の後に腕が、腰の後に脚が来る。
type Appearance =
    {
        Whole: Whole
        Head: Head
        Face: Face
        Neck: Neck
        Shoulders: Shoulders
        Chest: Chest
        Back: Back
        Arms: Arms
        Belly: Belly
        Waist: Waist
        Legs: Legs
        Feet: Feet
        /// 特殊な見た目。部位の枠から離して書く。
        Special: Special
        /// 持ち物。体の上下の位置に結び付かないので最後に置く。
        Belongings: Colored<Belonging> list
        /// 置き場所の保留。立ち絵を見て決めるまで、ここに置く。
        Pending: Pending
    }

/// 全ての枠が空の見た目。
/// 枠は50を超えるが、1つの姿が値を持つのはその一部なので、
/// 見た目を書く時はここから`{ empty with ... }`で値のある枠だけを埋める。
let empty: Appearance =
    { Whole =
        { Species = []
          Build = []
          Skin = None
          OutfitStyle = []
          Layering = [] }
      Head =
        { Halo = []
          HairColor = []
          HairColoring = []
          HairLength = None
          HairTexture = []
          Hairstyle = []
          Ahoge = None
          Bangs = []
          Sidelocks = None
          Ears = []
          EarTraits = []
          Horns = []
          Headwear = []
          HatOrnaments = []
          HairOrnaments = []
          HeadGear = []
          FakeEars = []
          EyewearOnHead = [] }
      Face =
        { EyeShape = []
          EyeColor = []
          EyeColoring = []
          FaceWear = []
          Earrings = [] }
      Neck = { Collar = []; Neckwear = [] }
      Shoulders =
        { ShoulderAccessories = []
          ShoulderExposure = [] }
      Chest =
        { BreastSize = None
          Tops = []
          ChestAccessories = []
          ChestExposure = [] }
      Back =
        { Wings = []
          WingTraits = []
          BackAccessories = []
          HeadwearOnBack = []
          BackExposure = [] }
      Arms =
        { Sleeves = []
          ArmAccessories = []
          Gloves = []
          ArmExposure = [] }
      Belly = { BellyExposure = [] }
      Waist =
        { Tail = []
          TailCount = None
          Bottoms = []
          WaistAccessories = []
          WaistExposure = [] }
      Legs =
        { Legwear = []
          LegAccessories = []
          LegExposure = [] }
      Feet = { Shoes = [] }
      Special =
        { InhumanSkin = []
          Pupils = []
          Fangs = []
          Moles = []
          Markings = []
          Injuries = []
          Tattoos = []
          InhumanParts = []
          MechanicalParts = []
          Makeup = []
          SignatureProps = [] }
      Belongings = []
      Pending =
        { Items = []
          States = []
          Details = [] } }

/// 色を持てるものを、色を付けて作る。
/// ColoredとGarmentはフィールドの名前が重なるので、レコード式のままでは型が決まらない。
/// 見た目を書く時はレコード式ではなく、ここからの関数で値を作る。
let tinted (color: Color) (kind: 'T) : Colored<'T> = { Kind = kind; Color = Some color }

/// 色を持てるものを、色を言わずに作る。
let untinted (kind: 'T) : Colored<'T> = { Kind = kind; Color = None }

/// 身に着けるものを、種類だけで作る。
/// 色と細部と着方は、後ろへwithColorなどをパイプで繋いで足す。
///
///     wear TrackJacket |> withColor Blue |> withDetails [ Open; OffShoulder ]
let wear (kind: 'T) : Garment<'T> =
    { Kind = kind
      Color = None
      Details = []
      Wearing = [] }

/// 身に着けるものへ色を付ける。
let withColor (color: Color) (garment: Garment<'T>) : Garment<'T> =
    { garment with Color = Some color }

/// 身に着けるものへ細部を付ける。並びは書いた順がそのまま値になる。
let withDetails (details: Detail list) (garment: Garment<'T>) : Garment<'T> =
    { garment with Details = details }

/// 身に着けるものへ着方を付ける。
let withWearing (wearing: Wearing list) (garment: Garment<'T>) : Garment<'T> =
    { garment with Wearing = wearing }
