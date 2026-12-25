/// 見た目のタグをdanbooruから引く対象の導出。
/// 生徒の一覧の姿から、danbooruのタグと検索クエリを決める。
///
/// danbooruはキャラクターを`yuuka_(blue_archive)`、
/// 衣装違いを`yuuka_(track)_(blue_archive)`のタグで表す。
/// 衣装違いのタグはキャラクターのタグを含意するので、通常衣装だけを表すタグは無い。
module BluePrompt.Appearance.Generator.Target

open BluePrompt

/// 作品を表す、タグの末尾の括弧。
[<Literal>]
let private series = "blue_archive"

/// 生徒の一覧のスラッグは語を`-`で繋ぎ、danbooruのタグは`_`で繋ぐ。
let private toTagWord (slug: string) : string = slug.Replace('-', '_')

/// 生徒のスラッグのうち、danbooruのタグでの名前が機械的に導けないもの。
/// キーが生徒の一覧のスラッグで、値がdanbooruの名前。
/// danbooruはローマ字の綴りを独自に決めている。
let private baseOverrides: Map<string, string> =
    Map [ "fina", "pina"; "love", "rabu" ]

/// 衣装のスラッグのうち、danbooruのタグでの名前が機械的に導けないもの。
/// キーが生徒の一覧のスラッグで、値がdanbooruの名前。
/// 生徒の一覧のスラッグはwikiruの衣装名を訳したもので、danbooruの命名とは別に決まっている。
let private costumeOverrides: Map<string, string> =
    Map
        [ "battle", "armed"
          "bunny-girl", "bunny"
          "pajama", "pajamas"
          "part-timer", "part-time"
          "riding", "cycling"
          "uniform", "school_uniform" ]

/// 上書きの表にあればその名前を、無ければスラッグから機械的に導いた名前を返す。
let private tagWord (overrides: Map<string, string>) (slug: string) : string =
    Map.tryFind slug overrides |> Option.defaultValue (toTagWord slug)

/// 生徒と衣装の組み合わせの形では表せない対象の、検索に使う語。キーは姿の名前(Roster.Figure.Name)。
///
/// シュン(幼女)は同じ人物だが、衣装違いではなく別の名前のキャラクターのタグとして登録されている。
/// シュン（水着）のスタイルのうち子供の姿のシュエリン（水着）も、その名前の衣装違いのタグで表す。
///
/// ケイは生徒として実装される前に、アリスの体の中の人格、
/// アリスが作ったオレンジ色のロボットの人形(メイドのアリスのモップに付いたキーホルダー)、
/// AMASのロボットの体、デカグラマトンの人型の素体と姿を変えていて、
/// danbooruはそれぞれを別のタグで表す。
/// キャラクターのタグにはその全ての姿が混ざるので、生徒として実装された姿のタグで引く。
///
/// 外部コラボのキャラクターは、ブルーアーカイブとしてのタグを持たない。
/// 元の作品のキャラクターのタグと、ブルーアーカイブの作品のタグの両方が付いた投稿に絞る。
/// 2つの語からなるので、他の対象から除外する語としては使えないが、衣装違いを持たないので困らない。
let private termOverrides: Map<string, string> =
    Map
        [ "shun-small", $"shunling_(%s{series})"
          "shun-small-swimsuit", $"shunling_(swimsuit)_(%s{series})"
          "kei", $"kei_(student)_(%s{series})"
          "misaka-mikoto", $"misaka_mikoto %s{series}"
          "saten-ruiko", $"saten_ruiko %s{series}"
          "shokuhou-misaki", $"shokuhou_misaki %s{series}" ]

/// 姿1つを表す、検索に使う語。
/// 衣装違いは衣装違いのタグで、素の衣装は全ての衣装の投稿に付くキャラクターのタグになる。
/// スタイルで姿の変わる衣装の先頭のスタイルは、ページ名と同じ姿なので、その衣装違いのタグになる。
/// 先頭ではないスタイルの姿は、衣装違いの名前から導けないので、決まった語の表に書く。
let term (figure: Roster.Figure) : string =
    match Map.tryFind figure.Name termOverrides with
    | Some term -> term
    | None ->
        let character = tagWord baseOverrides figure.Student.Base

        match figure.Student.Costume with
        | None -> $"%s{character}_(%s{series})"
        | Some costume -> $"%s{character}_(%s{tagWord costumeOverrides costume})_(%s{series})"

/// 検索に使う語のタグが、素の衣装のキャラクターのタグを直に含意しない姿と、直に含意されるタグの姿。
/// キーと値は姿の名前(Roster.Figure.Name)。
/// 表に無い姿は、素の衣装の姿なら上の姿を持たず、それ以外なら素の衣装の姿を上の姿に持つ。
///
/// danbooruの含意をそのまま写す。
/// `shunling_(swimsuit)_(blue_archive)`は`shunling_(blue_archive)`を含意し、
/// それが`shun_(blue_archive)`を含意する。
let private parentOverrides: Map<string, string> =
    Map [ "shun-small-swimsuit", "shun-small" ]

/// 姿のタグが直に含意するタグの姿の名前。素の衣装の姿ではNone。
let private parent (figure: Roster.Figure) : string option =
    match Map.tryFind figure.Name parentOverrides, figure.Student.Costume with
    | Some name, _ -> Some name
    | None, None -> None
    | None, Some _ -> Some figure.Student.Base

/// 一緒に描かれることが多すぎて、相手の特徴が自分の頻度へ混ざる対象と、その相手。
/// キーが混ざる側の姿の名前(Roster.Figure.Name)で、値が検索から除外する相手の生徒のスラッグ。
/// 一緒に描かれる相手も、検索に使えるタグの残りも衣装ごとに違うので、生徒ではなく対象ごとに決める。
///
/// 決まった相手と一緒に描かれてばかりいると、相手の見た目のタグが閾値を超える頻度で付いてしまう。
/// 頻度の閾値では落とせないので、相手が写っている投稿を検索から外す。
/// アイリの投稿の半分以上にはカズサが写っていて、カズサの猫耳と黒とピンクの髪がアイリの見た目へ混ざっていた。
/// トモエにはチェリノの付け髭が0.4ほど混ざっていた。
///
/// 相手は、danbooruの関連タグをキャラクターの種類で引いて、一緒に付く頻度が0.3以上の生徒から選んだ。
/// 0.3以上では、耳や髪の色や角のような相手の特徴がはっきり混ざっていた。
/// 0.25から0.3では、除外しても色や細部が揺れるだけで、投稿が減って本人の特徴を落とすこともあった。
/// 除外しても見た目が変わらなかった組は載せていない。
///
/// 検索に使えるタグの残りに収まる分だけ、頻度の高い相手から載せる。
/// 衣装違いを2つ持つ生徒の素の衣装には残りが無いので、アカネやユズのように混ざっていても除外できない。
let companionExclusions: Map<string, string list> =
    Map
        [ "airi", [ "kazusa" ]
          "airi-band", [ "kazusa"; "yoshimi" ]
          "akari", [ "haruna" ]
          "anna", [ "erina" ]
          "aris-battle", [ "kei" ]
          "aru-new-year", [ "mutsuki" ]
          "atsuko", [ "saori" ]
          "ayane", [ "serika" ]
          "ayane-swimsuit", [ "serika"; "shiroko" ]
          "chinatsu", [ "iori" ]
          "erika", [ "kirara" ]
          "erina", [ "anna"; "rana" ]
          "fina", [ "shizuko" ]
          "fuyu", [ "miyo" ]
          "hanako", [ "koharu" ]
          "haruka-dress", [ "mutsuki" ]
          "haruka-new-year", [ "kayoko" ]
          "hikari", [ "nozomi" ]
          "hiyori", [ "misaki" ]
          "izumi-new-year", [ "haruna" ]
          "juri", [ "fuuka" ]
          "karin-bunny-girl", [ "asuna" ]
          "karin-uniform", [ "asuna" ]
          "kirino", [ "fubuki" ]
          "kotama", [ "hare" ]
          "kotama-camp", [ "hare"; "maki" ]
          "kotori", [ "hibiki" ]
          "koyuki", [ "yuuka" ]
          "kurumi", [ "otogi" ]
          "makoto", [ "ibuki" ]
          "makoto-swimsuit", [ "satsuki" ]
          "mashiro", [ "hasumi" ]
          "mashiro-swimsuit", [ "tsurugi" ]
          "michiru", [ "izuna" ]
          "midori", [ "momoi" ]
          "mina", [ "kisaki" ]
          "mine-idol", [ "sakurako"; "mari" ]
          "moe", [ "saki" ]
          "momoi", [ "midori" ]
          "momoi-maid", [ "midori" ]
          "nagisa", [ "mika" ]
          "nagisa-swimsuit", [ "mika" ]
          "natsu-band", [ "kazusa"; "yoshimi" ]
          "noa", [ "yuuka" ]
          "nodoka", [ "shigure" ]
          "nodoka-hot-spring", [ "shigure" ]
          "nonomi", [ "hoshino" ]
          "nozomi", [ "hikari" ]
          "reisa", [ "kazusa" ]
          "renge", [ "kikyou" ]
          "renge-swimsuit", [ "kikyou"; "yukari" ]
          "ritsu", [ "miyo"; "fuyu" ]
          "saki", [ "miyako" ]
          "sakurako-idol", [ "mari" ]
          "suzumi-magical", [ "reisa" ]
          "toki-battle", [ "rio" ]
          "tomoe", [ "cherino" ]
          "tomoe-qipao", [ "cherino" ]
          "tsukuyo", [ "izuna" ]
          "tsumugi", [ "eri"; "rena" ]
          "utaha", [ "hibiki" ]
          "utaha-cheer-squad", [ "hibiki"; "kotori" ]
          "yoshimi", [ "natsu" ]
          "yoshimi-band", [ "kazusa"; "natsu" ]
          "yukari-swimsuit", [ "kikyou" ]
          "yuzu-maid", [ "aris" ] ]

/// 生徒のスラッグから、その生徒の全ての衣装の投稿に付くキャラクターのタグを導く。
let private characterTag (slug: string) : string =
    $"%s{tagWord baseOverrides slug}_(%s{series})"

/// 姿1つの検索クエリ。
/// 同じ生徒の他の姿を除外して、他の姿の特徴が頻度へ混ざるのを減らす。
///
/// 除外するのは、自分と自分の上の姿のどれかを直の上に持つ、自分でも自分の上でもない姿である。
/// 素の衣装はキャラクターのタグから全ての衣装違いを除外し、衣装違いは他の衣装違いを除外する。
/// 上の姿は除外できない。自分のタグが上の姿のタグを含意するので、自分の投稿まで消えるため。
/// そのため衣装違いからは素の衣装を除外できず、素の衣装だけを表すタグも無い。
/// 除外した姿の下の姿は、その姿の除外で一緒に外れるので、改めて除外しない。
/// シュン（幼女）は自分の下のシュエリン（水着）を除外し、
/// 素のシュンはシュン（幼女）を除外するだけで、その下のシュエリン（水着）も外れる。
///
/// 一緒に描かれることが多すぎる相手が決まっている対象は、相手の写っている投稿も除外する。
/// 相手はキャラクターのタグで除外するので、相手のどの衣装の投稿も外れる。
///
/// 除外するタグも検索に使えるタグの数に数えられる。
/// 衣装違いが2つまでで、相手の除外が無い生徒なら、どのクエリも3タグに収まる。
/// 収まらない組み合わせを足すと、生徒の一覧の全ての対象を確かめるテストが落ちる。
let query (figures: Roster.Figure list) (figure: Roster.Figure) : string =
    let names = figures |> List.map (fun other -> other.Name, other) |> Map.ofList

    /// 自分と、上の姿を順に辿った名前。
    let rec lineage (current: Roster.Figure) : string list =
        current.Name
        :: (parent current
            |> Option.bind (fun name -> Map.tryFind name names)
            |> Option.map lineage
            |> Option.defaultValue [])

    let own = lineage figure

    let others =
        figures
        |> List.choose (fun other ->
            match parent other with
            | Some name when List.contains name own && not (List.contains other.Name own) ->
                Some $"-%s{term other}"
            | _ -> None)

    let companions =
        Map.tryFind figure.Name companionExclusions
        |> Option.defaultValue []
        |> List.map (fun slug -> $"-%s{characterTag slug}")

    term figure :: others @ companions |> String.concat " "

/// 生徒の一覧から、引く対象を導く。並びは生徒の一覧の姿の順のまま。
let targets (students: Roster.Student list) : DanbooruSnapshot.Target list =
    let figures = Roster.figures students

    figures
    |> List.map (fun figure ->
        { Name = figure.Name
          Query = query figures figure })
