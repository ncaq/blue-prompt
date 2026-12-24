/// 枠1つの読み方と、その作り方。
/// 観測を枠の語彙で読み、曖昧グラフで繋がった値のどの段を採るのかを頻度で決めて、見た目へ入れる。
module BluePrompt.Appearance.Slot

open BluePrompt.Appearance.Narrowing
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

/// 曖昧グラフで、下位の値を採るのに要る割合。
/// 下位の値の頻度が、すぐ上の段の値の頻度のこの割合以上なら、下位の値を採る。
///
/// 曖昧グラフの辺はdanbooruの含意でもあるので、上位のタグの頻度は下位のタグの投稿を含んでいる。
/// 頻度の比は、上位のタグが付いた投稿のうち、下位のタグも付いた投稿の割合になる。
/// 下位のタグは付け忘れられやすく、腰より長い髪でも`very_long_hair`まで付くのは投稿の一部なので、
/// 半分のような意味付けからではなく、実際の分布から線を決めている。
///
/// 2026-12-24時点のスナップショットを、手で書いた見た目の文章の髪の届く位置と突き合わせた。
/// `long_hair`が0.4以上で届く位置の分かる205件のうち、
/// `very_long_hair`の比が0.3以上の対象は111件で、107件は腰より下まで届く髪だった。
/// 残りは腰のあたりまでの髪が3件と、`medium_hair`の方が頻度の高い1件。
/// 腰より下まで届く髪の133件の8割を拾えて、0.3より下げると胸までの髪や腰までの髪が混ざり始める。
[<Literal>]
let private ambiguousShare = 0.3

/// 曖昧グラフで繋がった値の、どの段を採るのかを頻度で決める。
/// strongは閾値以上の観測、faintは閾値に届かなかった観測で、どちらも読んだ値を添える。
/// 採るstrongと、採るfaintを分けて返す。
///
/// 上位の段を持たない値は、他の値と同じく閾値で決まる。
/// 下位の値は閾値を見ずに、すぐ上の段の値が採られていて、頻度がその値の要る割合以上なら採る。
/// 閾値は一緒に描かれる他の生徒の特徴を拾わないための線で、
/// 上位の値が閾値を超えて読めているなら、それがどの段なのかは段どうしの比で決まるため。
/// `long_hair`が0.84で`very_long_hair`が0.28のマコトは、足元まで届く髪をしている。
///
/// 段を2つ跨ぐ時も、1段ずつ比べる。
/// `absurdly_long_hair`は`long_hair`ではなく`very_long_hair`と比べる。
/// 付け忘れは段ごとに起きるので、離れた段と比べると、付け忘れを重ねて数えることになる。
///
/// 残った下位の値は、他のグラフの下位の値と同じく、後で上位の値を寄せる先になる。
/// 頻度は種類ごとに見る。同じ種類を表すタグが複数あれば、最も高い頻度を採る。
let private settle
    (ambiguous: HypernymGraph<'K>)
    (kindOf: 'V -> 'K)
    (strong: (Observation * 'V) list)
    (faint: (Observation * 'V) list)
    : (Observation * 'V) list * (Observation * 'V) list =
    let frequencies =
        strong @ faint
        |> List.groupBy (fun (_, value) -> kindOf value)
        |> List.map (fun (kind, group) ->
            kind, group |> List.map (fun (observation, _) -> observation.Frequency) |> List.max)
        |> Map.ofList

    let overThreshold =
        strong |> List.map (fun (_, value) -> kindOf value) |> Set.ofList

    /// 観測された上位の値のうち、間に別の観測された値を挟まない、すぐ上の段の値。
    let nearest (kind: 'K) : Set<'K> =
        let observed = uppers ambiguous kind |> Set.filter frequencies.ContainsKey

        observed
        |> Set.filter (fun upper ->
            not (observed |> Set.exists (fun other -> (uppers ambiguous other).Contains upper)))

    /// 種類を採るかどうか。上位グラフは循環しないので、上の段へ辿れば必ず終わる。
    let rec holds (kind: 'K) : bool =
        let above = nearest kind

        if above.IsEmpty then
            overThreshold.Contains kind
        else
            above
            |> Set.forall (fun upper ->
                holds upper && frequencies[kind] >= frequencies[upper] * ambiguousShare)

    let held (entries: (Observation * 'V) list) : (Observation * 'V) list =
        entries |> List.filter (fun (_, value) -> holds (kindOf value))

    held strong, held faint

/// 枠が観測を読んだ結果。
type Placement =
    {
        /// 読んだ値を見た目へ入れる。
        Fill: Appearance -> Appearance
        /// 閾値に届かなかった観測のうち、曖昧グラフの下位の値として採ったもの。
        Adopted: Observation list
    }

/// 枠1つの読み方。
type Slot =
    {
        /// 結果へ残す、枠の名前。
        Label: string
        /// タグをこの枠の語彙で読めるかどうか。
        Reads: string -> bool
        /// タグがこの枠の曖昧グラフの下位の値かどうか。
        /// 閾値に届かなかった観測のうち、この枠へ渡すものを選ぶのに使う。
        Weighs: string -> bool
        /// この枠の語彙で読めた閾値以上の観測と、閾値に届かなかった曖昧グラフの下位の値の観測を、
        /// どちらも頻度の高い順に受け取って読む。
        Place: Observation list -> Observation list -> Placement
    }

/// 枠の読み方を作る。
/// 観測を語彙で読んで、曖昧グラフで繋がった値のどの段を採るのかを頻度で決める。
/// setは段を決めた後の値を、頻度の高い順のまま、上位の値を下位の値へ寄せる前の形で受け取る。
/// 寄せるのは値を入れる枠の中だけなので、着方で入れる枠を分ける枠は、分けてから寄せる。
/// 分ける前に寄せると、背中に下げた帽子の種類を、頭にかぶった帽子から作り出してしまう。
let slotWith
    (label: string)
    (shape: Shape<'V, 'K>)
    (vocabulary: Vocabulary<'V>)
    (hypernymy: Hypernymy<'K>)
    (set: 'V list -> Appearance -> Appearance)
    : Slot =
    let ambiguousLowers = lowers hypernymy.Ambiguous

    let parse (observations: Observation list) : (Observation * 'V) list =
        observations
        |> List.choose (fun observation ->
            vocabulary.TryParse observation.Tag
            |> Option.map (fun value -> observation, value))

    { Label = label
      Reads = fun tag -> (vocabulary.TryParse tag).IsSome
      // 曖昧グラフを持たない枠が大半なので、語彙で読む前に確かめる。
      // 閾値に届かなかった観測は多く、全ての枠の語彙で読むと時間がかかる。
      Weighs =
        fun tag ->
            not ambiguousLowers.IsEmpty
            && vocabulary.TryParse tag
               |> Option.exists (fun value -> ambiguousLowers.Contains(shape.KindOf value))
      Place =
        fun strong faint ->
            let held, adopted =
                settle hypernymy.Ambiguous shape.KindOf (parse strong) (parse faint)

            { Fill = held @ adopted |> List.map snd |> set
              Adopted = adopted |> List.map fst } }

/// 値を並べて持つ枠。上位の値を下位の値へ寄せて、同じ種類の値を畳んでから入れる。
let slot
    (label: string)
    (shape: Shape<'V, 'K>)
    (vocabulary: Vocabulary<'V>)
    (hypernymy: Hypernymy<'K>)
    (set: 'V list -> Appearance -> Appearance)
    : Slot =
    slotWith label shape vocabulary hypernymy (gather shape (combined hypernymy) >> set)

/// 値が1つに決まる枠。寄せた後の、最も頻度の高い値を入れる。
/// 寄せる前に最も頻度の高い値を選ぶと、danbooruの含意がある組では上位の値の頻度が必ず下位の値以上なので、
/// 下位の値が選ばれることが無くなる。
let single
    (label: string)
    (vocabulary: Vocabulary<'K>)
    (hypernymy: Hypernymy<'K>)
    (set: 'K option -> Appearance -> Appearance)
    : Slot =
    slotWith
        label
        asKind
        vocabulary
        hypernymy
        (narrow (combined hypernymy) asKind >> List.tryHead >> set)
