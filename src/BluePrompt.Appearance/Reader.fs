/// 頻度の付いたタグの並びから、見た目の型への読み取り。
/// タグを枠ごとの語彙で読んで、読めた枠へ値を入れる。
///
/// タグがどこから来たのかは知らない。受け取るのはタグの表記と頻度の組だけで、
/// 人の判断を挟まずに、閾値と語彙だけで機械的に決める。
/// 読めなかったタグと、どの枠か決められなかったタグは、黙って落とさずに結果へ残す。
/// 語彙の漏れと、置き場所の規則の不足が、そこから分かる。
///
/// 1つの枠に上位の値と下位の値が一緒に観測された時は、語彙の上位グラフで下位の値へ寄せる。
/// `hair_bun, double_bun`は`double_bun`だけで足りる。
/// 寄せるかどうかに頻度が要る辺があるので、枠ごとに値と頻度を集めてから、まとめて決める。
///
/// 読むのは頻度が閾値以上のタグだが、曖昧グラフの下位の値だけは、上位の値に対する頻度の割合で決める。
/// `long_hair`が読めている対象の`very_long_hair`は、閾値に届かなくても、割合が足りれば採る。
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
        /// 閾値以上で枠の語彙で読めたタグは、上位グラフで下位の値へ寄せたものも、
        /// 上位の値に対する割合が足りずに採らなかったものも含む。
        /// 閾値に届かなかったタグは、曖昧グラフの下位の値として採ったものだけを含む。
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
      // 爪や胸が描かれているというだけの語。長い爪や胸の大きさは別のタグが表す。
      "体の部位が描かれているだけの語", [ "fingernails"; "breasts" ] ]

/// 読まないタグから、読まない理由への対応。
let private ignoredReasons: Map<string, string> =
    ignoredTags
    |> List.collect (fun (reason, tags) -> tags |> List.map (fun tag -> key tag, reason))
    |> Map.ofList

/// 値の形。値から種類を取り出す方法と、種類だけを付け替える方法と、同じ種類の値の畳み方。
/// 上位グラフは種類の間に張ってあるので、色や細部を持つ値でも、種類だけを見て寄せる。
type private Shape<'V, 'K> =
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
let private asKind<'K when 'K: equality> : Shape<'K, 'K> =
    { KindOf = id
      WithKind = fun kind _ -> kind
      TintOf = fun _ -> None
      Merge = List.distinct }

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
let private narrow (graph: HypernymGraph<'K>) (shape: Shape<'V, 'K>) (values: 'V list) : 'V list =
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
let private asColored<'K when 'K: equality> : Shape<Colored<'K>, 'K> =
    { KindOf = _.Kind
      WithKind = fun kind value -> { value with Kind = kind }
      TintOf = _.Color
      Merge = mergeColored }

/// 身に着けるものの形。
let private asGarment<'K when 'K: equality> : Shape<Garment<'K>, 'K> =
    { KindOf = _.Kind
      WithKind = fun kind value -> { value with Kind = kind }
      TintOf = _.Color
      Merge = mergeWorn }

/// 枠が観測を読んだ結果。
type private Placement =
    {
        /// 読んだ値を見た目へ入れる。
        Fill: Appearance -> Appearance
        /// 閾値に届かなかった観測のうち、曖昧グラフの下位の値として採ったもの。
        Adopted: Observation list
    }

/// 枠1つの読み方。
type private Slot =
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

/// 1つの枠へ入る値を、上位の値を下位の値へ寄せてから、同じ種類の値を1つに畳む。
/// `halo`と`blue_halo`、`shirt`と`white_shirt`のように、
/// 種類だけのタグと色や細部を付けたタグが別々に観測されるため。
/// graphは由来を問わずに辿るので、3つのグラフを合わせたものを渡す。
let private gather (shape: Shape<'V, 'K>) (graph: HypernymGraph<'K>) (values: 'V list) : 'V list =
    values |> narrow graph shape |> shape.Merge

/// 枠の読み方を作る。
/// 観測を語彙で読んで、曖昧グラフで繋がった値のどの段を採るのかを頻度で決める。
/// setは段を決めた後の値を、頻度の高い順のまま、上位の値を下位の値へ寄せる前の形で受け取る。
/// 寄せるのは値を入れる枠の中だけなので、着方で入れる枠を分ける枠は、分けてから寄せる。
/// 分ける前に寄せると、背中に下げた帽子の種類を、頭にかぶった帽子から作り出してしまう。
let private slotWith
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
let private slot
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
let private single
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
let private slots: Slot list =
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
let private pendingSlots: Slot list =
    [ slot pendingLabel asKind pendingState flat (fun found ->
          pending (fun part -> { part with States = found }))
      slot pendingLabel asGarment pendingItem pendingItemHypernymy (fun found ->
          pending (fun part -> { part with Items = found }))
      slot pendingLabel asKind detail detailHypernymy (fun found ->
          pending (fun part -> { part with Details = found })) ]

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
/// 移した後は同じ枠の値になるので、もう一度上位グラフで寄せる。
/// 種類を言わない眼鏡の値は、種類の分かる値が一緒にあればそちらへ寄るので、同じ物を二重に数えない。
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

/// 観測したタグ1つの行き先。
type private Route =
    /// 枠へ入れる。indexは枠の並びの中の位置で、labelは結果へ残す枠の名前。
    | Slotted of index: int * label: string
    /// 複数の枠の語彙で読めて、どの枠か決められない。
    | Undecided of labels: string list
    /// 見た目ではないので読まない。
    | Excluded of reason: string
    /// どの枠の語彙でも読めない。
    | Unknown

/// 枠の読み方に、並びの中の位置を振ったもの。
let private indexedSlots: (int * Slot) list = List.indexed slots

/// 置き場所の保留の読み方に、枠の後ろへ続く位置を振ったもの。
let private indexedPendingSlots: (int * Slot) list =
    pendingSlots |> List.mapi (fun index slot -> slots.Length + index, slot)

/// タグの行き先を決める。
/// 1つの枠の語彙でだけ読めたタグを、その枠へ入れる。
/// 複数の枠の語彙で読めたタグは、どの枠か決められないので入れずに残す。
/// 語彙は1つのタグが1つの枠でだけ読めるように作っているので、ここへ来るのは語彙の作りの誤りになる。
/// どの枠でも読めないが見た目の話だと分かるタグは、置き場所の保留へ入れる。
let private route (tag: string) : Route =
    match indexedSlots |> List.filter (fun (_, slot) -> slot.Reads tag) with
    | [ index, slot ] -> Slotted(index, slot.Label)
    | [] ->
        match
            indexedPendingSlots |> List.tryFind (fun (_, slot) -> slot.Reads tag),
            Map.tryFind (key tag) ignoredReasons
        with
        | Some(index, slot), _ -> Slotted(index, slot.Label)
        | None, Some reason -> Excluded reason
        | None, None -> Unknown
    | several -> Undecided(several |> List.map (fun (_, slot) -> slot.Label))

/// 頻度が閾値以上のタグを読んで見た目にする。
/// タグごとに行き先を決めてから、枠ごとに、その枠へ入るタグをまとめて読む。
/// 上位グラフで寄せるのに、同じ枠の他の値と頻度が要るため。
///
/// 閾値に届かなかったタグは、曖昧グラフの下位の値として読める枠にだけ渡す。
/// 採るかどうかは、その枠が上位の値との頻度の比で決める。
let read (threshold: float) (observations: Observation list) : Reading =
    let strong, faint =
        observations
        |> List.sortByDescending _.Frequency
        |> List.partition (fun observation -> observation.Frequency >= threshold)

    let routed =
        strong |> List.map (fun observation -> observation, route observation.Tag)

    /// 行き先が、その位置の枠かどうか。
    let goesTo (index: int) (destination: Route) : bool =
        match destination with
        | Slotted(index = target) -> target = index
        | Undecided _
        | Excluded _
        | Unknown -> false

    let placements =
        indexedSlots @ indexedPendingSlots
        |> List.map (fun (index, slot) ->
            let own =
                routed
                |> List.choose (fun (observation, destination) ->
                    if goesTo index destination then Some observation else None)

            // 行き先も確かめて、複数の枠の語彙で読めるタグを、閾値に届かない時だけ入れてしまわないようにする。
            let weighed =
                faint
                |> List.filter (fun observation ->
                    slot.Weighs observation.Tag && goesTo index (route observation.Tag))

            slot.Label, slot.Place own weighed)

    let appearance =
        placements
        |> List.fold (fun appearance (_, placement) -> placement.Fill appearance) empty

    let adopted =
        placements
        |> List.collect (fun (label, placement) ->
            placement.Adopted |> List.map (fun observation -> observation, label))
        |> List.sortByDescending (fun (observation, _) -> observation.Frequency)

    { Appearance = appearance |> moveFakeEars |> moveEyewearOnHead
      // 採った閾値未満の観測は、どれも閾値以上の観測より頻度が低いので、後ろへ繋げば頻度の高い順になる。
      Placed =
        (routed
         |> List.choose (fun (observation, destination) ->
             match destination with
             | Slotted(label = label) -> Some(observation, label)
             | Undecided _
             | Excluded _
             | Unknown -> None))
        @ adopted
      Ambiguous =
        routed
        |> List.choose (fun (observation, destination) ->
            match destination with
            | Undecided(labels = labels) -> Some(observation, labels)
            | Slotted _
            | Excluded _
            | Unknown -> None)
      Ignored =
        routed
        |> List.choose (fun (observation, destination) ->
            match destination with
            | Excluded(reason = reason) -> Some(observation, reason)
            | Slotted _
            | Undecided _
            | Unknown -> None)
      Unread =
        routed
        |> List.choose (fun (observation, destination) ->
            match destination with
            | Unknown -> Some observation
            | Slotted _
            | Undecided _
            | Excluded _ -> None) }
