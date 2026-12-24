/// 1つの枠に入る値を、語彙の上位グラフで下位の値へ寄せて、同じ種類の値を1つに畳む。
/// 頻度は見ない。曖昧グラフで繋がった値のどの段を採るのかは、頻度を持つ枠の読み方の側で決める。
module BluePrompt.Appearance.Narrowing

open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Vocabulary

/// 値の形。値から種類を取り出す方法と、種類だけを付け替える方法と、同じ種類の値の畳み方。
/// 上位グラフは種類の間に張ってあるので、色や細部を持つ値でも、種類だけを見て寄せる。
type Shape<'V, 'K> =
    {
        /// 値の種類。
        KindOf: 'V -> 'K
        /// 値の種類を付け替える。色と細部と着方は保つ。
        WithKind: 'K -> 'V -> 'V
        /// 値の色。色を持たない形ならNone。
        TintOf: 'V -> Color option
        /// 同じ種類の値を1つに畳む。
        Merge: 'V list -> 'V list
    }

/// 種類そのものが値になる形。色も細部も持たない。
/// 別の表記が同じ値に読まれた時に値が重ならないように、畳む時に重なりを落とす。
let asKind<'K when 'K: equality> : Shape<'K, 'K> =
    { KindOf = id
      WithKind = fun kind _ -> kind
      TintOf = fun _ -> None
      Merge = List.distinct }

/// 一緒に観測された下位の値がある値を、下位の値として読み替える。
/// `hair_bun, double_bun`の`hair_bun`は`double_bun`を言い直しているだけなので、`double_bun`にする。
/// 読み替えた後に同じ種類の値を畳めば、
/// `black_horns, demon_horns`のように色が上位のタグにだけ付いていても、
/// 色は消えずに`black_demon_horns`になる。
///
/// 読み替える先は、一緒に観測された中で最も下位の値にする。
/// 下位の値が複数あれば、その全てへ読み替える。
/// 上位の値と下位の値の色が食い違う時は、別の物を指しているかもしれないので、読み替えずに残す。
///
/// graphは由来を問わずに辿るので、3つのグラフを合わせたものを渡す。
/// 並びは保ち、読み替えて重なった値は畳まずに返す。
let narrow (graph: HypernymGraph<'K>) (shape: Shape<'V, 'K>) (values: 'V list) : 'V list =
    let kinds = values |> List.map shape.KindOf |> List.distinct

    /// 種類の色。同じ種類の値を畳んだ時に残るのと同じ、最初に現れた色。
    let tint (kind: 'K) : Color option =
        values
        |> List.filter (fun value -> shape.KindOf value = kind)
        |> List.tryPick shape.TintOf

    /// 一緒に観測された、種類より下位の種類。現れた順。
    let lowers (kind: 'K) : 'K list =
        kinds |> List.filter (fun other -> (uppers graph other).Contains kind)

    /// 読み替える先の種類。
    let destinations (kind: 'K) : 'K list =
        lowers kind
        |> List.filter (fun lower ->
            List.isEmpty (lowers lower)
            && match tint kind, tint lower with
               | Some upperTint, Some lowerTint -> upperTint = lowerTint
               | Some _, None
               | None, Some _
               | None, None -> true)

    values
    |> List.collect (fun value ->
        match destinations (shape.KindOf value) with
        | [] -> [ value ]
        | found -> found |> List.map (fun lower -> shape.WithKind lower value))

/// 細部の、由来を問わない上位グラフ。
let private detailGraph: HypernymGraph<Detail> = combined detailHypernymy

/// 同じ種類の衣服を1つに畳んで、細部のうち、一緒に付いた下位の細部が言い直しているものを落とす。
/// `striped_shirt, vertical-striped_shirt`は`vertical-striped_shirt`になる。
let private mergeWorn (garments: Garment<'K> list) : Garment<'K> list =
    mergeGarments garments
    |> List.map (fun garment ->
        { garment with
            Details = narrow detailGraph asKind garment.Details |> List.distinct })

/// 色を持てるものの形。
let asColored<'K when 'K: equality> : Shape<Colored<'K>, 'K> =
    { KindOf = _.Kind
      WithKind = fun kind value -> { value with Kind = kind }
      TintOf = _.Color
      Merge = mergeColored }

/// 身に着けるものの形。
let asGarment<'K when 'K: equality> : Shape<Garment<'K>, 'K> =
    { KindOf = _.Kind
      WithKind = fun kind value -> { value with Kind = kind }
      TintOf = _.Color
      Merge = mergeWorn }

/// 1つの枠へ入る値を、上位の値を下位の値へ寄せてから、同じ種類の値を1つに畳む。
/// `halo`と`blue_halo`、`shirt`と`white_shirt`のように、
/// 種類だけのタグと色や細部を付けたタグが別々に観測されるため。
/// graphは由来を問わずに辿るので、3つのグラフを合わせたものを渡す。
let gather (shape: Shape<'V, 'K>) (graph: HypernymGraph<'K>) (values: 'V list) : 'V list =
    values |> narrow graph shape |> shape.Merge
