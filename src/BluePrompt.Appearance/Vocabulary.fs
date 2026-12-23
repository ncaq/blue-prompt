/// 型の値と文字列の表記の対応。
/// 値ごとに正規の表記を1つだけ定めて、出力は必ずその表記にする。
/// 入力は正規の表記に加えて別の表記も受け付けるので、
/// 書き手や出どころによる表記の揺れは、読んだ時点で1つの値へ畳まれる。
/// 知らない表記は読めずに落ちるので、語彙を増やす時は型へケースを足すことになる。
///
/// 値の間の上位と下位の関係も、語彙の一部としてここで持つ。
/// `double_bun`が言えるなら`hair_bun`は言い直しでしかない、という関係を上位グラフにする。
module BluePrompt.Appearance.Vocabulary

open Microsoft.FSharp.Reflection

/// 値1つの表記。
type Names =
    {
        /// 正規の表記。出力に使う。
        Canonical: string
        /// 入力でだけ受け付ける別の表記。
        Aliases: string list
    }

/// 正規の表記と別の表記からNamesを作る。
let names (canonical: string) (aliases: string list) : Names =
    { Canonical = canonical
      Aliases = aliases }

/// 全ての表記の後ろへ同じ語を足す。
/// 色の語彙から`black_hair`のような髪色の語彙を作る時に使う。
let withSuffix (suffix: string) (value: Names) : Names =
    { Canonical = value.Canonical + suffix
      Aliases = value.Aliases |> List.map (fun alias -> alias + suffix) }

/// 型の値と表記を相互に変換する語彙。
type Vocabulary<'T> =
    {
        /// 値を正規の表記にする。
        Render: 'T -> string
        /// 表記を値として読む。知らない表記ならNone。
        TryParse: string -> 'T option
    }

/// 語彙の定義が壊れていた時の理由。
exception VocabularyError of reason: string

/// 語の区切り。
[<Literal>]
let separator = "_"

/// 表記を引き当てる時の鍵。
/// 大文字と小文字、前後の空白、語の区切りの`-`と空白と`_`の違いを同じものとして扱う。
/// `fur-trimmed`と`fur_trimmed`のような揺れを、別の表記として1つ1つ挙げずに済ませる。
let key (text: string) : string =
    text.Trim().ToLowerInvariant().Replace('-', '_').Replace(' ', '_')

/// 値を持たないケースだけの判別共用体から語彙を作る。
/// ケースの一覧は型から取るので、表記を定める関数がmatchで全てのケースを尽くしていれば、
/// ケースを足した時に表記を書き忘れることがコンパイルで分かる。
/// 2つのケースが同じ表記を持っていたら、どちらとして読むのか決まらないので止める。
let ofUnion<'T when 'T: equality> (naming: 'T -> Names) : Vocabulary<'T> =
    let cases =
        FSharpType.GetUnionCases typeof<'T>
        |> List.ofArray
        |> List.map (fun case ->
            if case.GetFields().Length <> 0 then
                raise (VocabularyError $"%s{typeof<'T>.Name}の%s{case.Name}が値を持っているので語彙にできません")

            unbox<'T> (FSharpValue.MakeUnion(case, [||])))

    let entries =
        cases
        |> List.collect (fun case ->
            let value = naming case
            value.Canonical :: value.Aliases |> List.map (fun name -> key name, case))

    match
        entries
        |> List.countBy fst
        |> List.choose (fun (name, count) -> if count > 1 then Some name else None)
    with
    | [] -> ()
    | duplicated ->
        raise (
            VocabularyError $"""%s{typeof<'T>.Name}の表記が重なっています: %s{String.concat ", " duplicated}"""
        )

    let table = Map.ofList entries

    { Render = fun value -> (naming value).Canonical
      TryParse = fun text -> Map.tryFind (key text) table }

/// 上位グラフ。語彙の値から、その値より意味の広い値(上位の値)への辺の集まり。
/// `double_bun`から`hair_bun`のように、下位の値が言えるなら上位の値も言える組を辺にする。
///
/// 辺は推移する。
/// `absurdly_long_hair`から`very_long_hair`、`very_long_hair`から`long_hair`への辺があれば、
/// `absurdly_long_hair`の上位の値には`long_hair`も入る。
///
/// 辺を語彙の値の間に張るのは、表記の揺れや色と細部の付け外しが、読んだ時点で値へ畳まれているため。
/// タグの文字列の間に張ると、その畳み込みをグラフの側でもう一度持つことになる。
type HypernymGraph<'T when 'T: comparison> =
    private
        {
            /// 書いた通りの辺。下位の値と、そのすぐ上の値の組。
            Edge: Set<'T * 'T>
            /// 値から、辺を辿って届く全ての上位の値。上位の値を持たない値は載せない。
            Upper: Map<'T, Set<'T>>
        }

/// 辺から、値ごとの、辿って届く全ての上位の値を求める。
/// 自分自身へ戻ってくる値があれば、どちらが上位なのか決まらないので止める。
let private upperOf<'T when 'T: comparison> (edges: Set<'T * 'T>) : Map<'T, Set<'T>> =
    let direct =
        edges
        |> Set.toList
        |> List.groupBy fst
        |> List.map (fun (lower, group) -> lower, group |> List.map snd |> Set.ofList)
        |> Map.ofList

    /// すぐ上の値を辿って、届く値が増えなくなるまで広げる。
    /// 届いた値は増える一方なので、循環していても終わる。
    let rec reach (found: Set<'T>) (frontier: Set<'T>) : Set<'T> =
        let added =
            frontier
            |> Seq.collect (fun value -> Map.tryFind value direct |> Option.defaultValue Set.empty)
            |> Seq.filter (fun value -> not (found.Contains value))
            |> Set.ofSeq

        if added.IsEmpty then
            found
        else
            reach (Set.union found added) added

    let upper = direct |> Map.map (fun _ parents -> reach parents parents)

    match
        upper
        |> Map.toList
        |> List.choose (fun (lower, uppers) ->
            if uppers.Contains lower then Some $"%A{lower}" else None)
    with
    | [] -> upper
    | cyclic ->
        raise (
            VocabularyError $"""%s{typeof<'T>.Name}の上位グラフが循環しています: %s{String.concat ", " cyclic}"""
        )

/// 上位の値と、そのすぐ下の値の一覧の組から、上位グラフを作る。
/// `HairBun, [ DoubleBun; SingleSideBun ]`は、
/// `double_bun`と`single_side_bun`のすぐ上の値が`hair_bun`だと言う。
/// 辿って届く辺は書かなくてよい。循環していたら止める。
let hypernymGraph<'T when 'T: comparison> (families: ('T * 'T list) list) : HypernymGraph<'T> =
    let edges =
        families
        |> List.collect (fun (upper, lowers) -> lowers |> List.map (fun lower -> lower, upper))
        |> Set.ofList

    { Edge = edges; Upper = upperOf edges }

/// 辺を持たない上位グラフ。
let unrelated<'T when 'T: comparison> : HypernymGraph<'T> =
    { Edge = Set.empty; Upper = Map.empty }

/// 値の上位の値を全て返す。辺を辿って届く値を含み、値そのものは含まない。
let uppers (graph: HypernymGraph<'T>) (value: 'T) : Set<'T> =
    Map.tryFind value graph.Upper |> Option.defaultValue Set.empty

/// 上位の値を持つ値を全て返す。
let lowers (graph: HypernymGraph<'T>) : Set<'T> =
    graph.Upper |> Map.toSeq |> Seq.map fst |> Set.ofSeq

/// 語彙1つの上位グラフの組。
/// 辺の由来と、上位の値と下位の値が一緒に観測された時の決め方が違うので、
/// 1つに混ぜずに3つを別々に持つ。
/// 1つの辺は、どれか1つのグラフにだけ書く。
///
/// danbooru由来のグラフと一般グラフの辺では、下位の値が観測されていれば、上位の値は言い直しでしかない。
/// 曖昧グラフの辺では、下位の値が観測されていても、上位の値の方が正しいことがある。
type Hypernymy<'T when 'T: comparison> =
    {
        /// danbooru由来のグラフ。danbooruのタグの含意(tag implication)を写した辺。
        /// danbooruは下位のタグが付いた投稿へ上位のタグを自動で付けるので、
        /// 下位の値が観測されれば、上位の値もそれ以上の頻度で一緒に観測される。
        /// 上位の値の観測は下位の値を言い直しただけなので、下位の値へ寄せる。
        Danbooru: HypernymGraph<'T>
        /// 一般グラフ。danbooruには含意が無いが、意味の上では下位の値が上位の値の一種である辺。
        /// danbooru由来のグラフの足りない所を補う。
        /// danbooruが自動では付けないので、両方が観測されるとは限らない。
        /// 両方が観測された時は同じ物を2つのタグが言っているので、下位の値へ寄せる。
        General: HypernymGraph<'T>
        /// 曖昧グラフ。上位の値と下位の値が、同じ尺度の上の別々の段を表す辺。
        /// `long_hair`は腰までの髪、`very_long_hair`は腰より長い髪で、
        /// 定義の上では両立しないが、danbooruは`very_long_hair`から`long_hair`を含意させている。
        /// 上位のタグだけを付けた投稿は「下位の値ほどではない」と言っていることになるので、
        /// 下位の値が観測されても正しいとは限らず、どちらを採るのかを頻度で分ける。
        Ambiguous: HypernymGraph<'T>
    }

/// 3つのグラフの辺を全て合わせた上位グラフ。
/// 由来が違っても上位と下位の関係は繋がる。
/// `under-rim_eyewear`から`semi-rimless_eyewear`への辺がdanbooru由来で、
/// `semi-rimless_eyewear`から`glasses`への辺が一般グラフにあれば、`under-rim_eyewear`は`glasses`の一種になる。
/// ある値が別の値の一種かどうかを問う時は、合わせたグラフで辿る。
let combined<'T when 'T: comparison> (graphs: Hypernymy<'T>) : HypernymGraph<'T> =
    let edges =
        Set.unionMany [ graphs.Danbooru.Edge; graphs.General.Edge; graphs.Ambiguous.Edge ]

    { Edge = edges; Upper = upperOf edges }

/// 上位グラフの組を確かめて返す。
/// 同じ辺を2つのグラフへ書いていたら、その辺をどう扱うのか決まらないので止める。
/// 3つを合わせると循環する時も、どちらが上位なのか決まらないので止める。
let hypernymy<'T when 'T: comparison> (graphs: Hypernymy<'T>) : Hypernymy<'T> =
    match
        [ graphs.Danbooru; graphs.General; graphs.Ambiguous ]
        |> List.collect (fun graph -> Set.toList graph.Edge)
        |> List.countBy id
        |> List.choose (fun ((lower, upper), count) ->
            if count > 1 then Some $"%A{lower}から%A{upper}" else None)
    with
    | [] -> ()
    | duplicated ->
        raise (
            VocabularyError
                $"""%s{typeof<'T>.Name}の上位グラフの辺が重なっています: %s{String.concat ", " duplicated}"""
        )

    // 合わせたグラフを作れることだけを確かめる。循環していれば、作る所で止まる。
    combined graphs |> ignore
    graphs

/// 上位の値と下位の値の関係を持たない語彙の、上位グラフの組。
let flat<'T when 'T: comparison> : Hypernymy<'T> =
    { Danbooru = unrelated
      General = unrelated
      Ambiguous = unrelated }

/// 表記の先頭から、前置きの語彙で読める語を剥がす。
/// 剥がした値と残りの表記を返し、前置きとして読める語が無ければNone。
/// `light_brown`のように複数の語からなる前置きを取りこぼさないように、長い方から試す。
let splitPrefix (prefix: Vocabulary<'P>) (text: string) : ('P * string) option =
    let words = (key text).Split separator

    seq { words.Length - 1 .. -1 .. 1 }
    |> Seq.tryPick (fun length ->
        prefix.TryParse(String.concat separator (Array.take length words))
        |> Option.map (fun value -> value, String.concat separator (Array.skip length words)))

/// 表記の末尾から、後置きの語彙で読める語を剥がす。
/// 残りの表記と剥がした値を返し、後置きとして読める語が無ければNone。
/// `coat_on_shoulders`の`on_shoulders`のように、後ろへ付く語を読むのに使う。
let splitSuffix (suffix: Vocabulary<'S>) (text: string) : (string * 'S) option =
    let words = (key text).Split separator

    seq { words.Length - 1 .. -1 .. 1 }
    |> Seq.tryPick (fun length ->
        suffix.TryParse(String.concat separator (Array.skip (words.Length - length) words))
        |> Option.map (fun value ->
            String.concat separator (Array.take (words.Length - length) words), value))
