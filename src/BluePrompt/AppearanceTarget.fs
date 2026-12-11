/// 見た目のタグをdanbooruから引く対象の導出。
/// マニフェストの生徒と衣装から、danbooruのタグと検索クエリを決める。
///
/// danbooruはキャラクターを`yuuka_(blue_archive)`、
/// 衣装違いを`yuuka_(track)_(blue_archive)`のタグで表す。
/// 衣装違いのタグが付いた投稿にはキャラクターのタグも付くので、通常衣装だけを表すタグは無い。
module BluePrompt.AppearanceTarget

/// 作品を表す、タグの末尾の括弧。
[<Literal>]
let private series = "blue_archive"

/// マニフェストのスラッグは語を`-`で繋ぎ、danbooruのタグは`_`で繋ぐ。
let private toTagWord (slug: string) : string = slug.Replace('-', '_')

/// 生徒のスラッグのうち、danbooruのタグでの名前が機械的に導けないもの。
/// キーがマニフェストのスラッグで、値がdanbooruの名前。
/// danbooruはローマ字の綴りを独自に決めている。
let private baseOverrides: Map<string, string> =
    Map [ "fina", "pina"; "love", "rabu" ]

/// 衣装のスラッグのうち、danbooruのタグでの名前が機械的に導けないもの。
/// キーがマニフェストのスラッグで、値がdanbooruの名前。
/// マニフェストのスラッグはwikiruの衣装名を訳したもので、danbooruの命名とは別に決まっている。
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

/// スナップショットのファイルの名前になる、対象を見分ける名前。
/// 素の衣装は生徒のスラッグそのままで、衣装違いは衣装のスラッグを`-`で繋ぐ。
let name (student: Manifest.Student) : string =
    match student.Costume with
    | None -> student.Base
    | Some costume -> $"%s{student.Base}-%s{costume}"

/// 生徒と衣装の組み合わせの形では表せない対象の、検索に使う語。キーは対象の名前。
///
/// シュン(幼女)は同じ人物だが、衣装違いではなく別の名前のキャラクターのタグとして登録されている。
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
          "kei", $"kei_(student)_(%s{series})"
          "misaka-mikoto", $"misaka_mikoto %s{series}"
          "saten-ruiko", $"saten_ruiko %s{series}"
          "shokuhou-misaki", $"shokuhou_misaki %s{series}" ]

/// 生徒の衣装1つ分を表す、検索に使う語。
/// 衣装違いは衣装違いのタグで、素の衣装は全ての衣装の投稿に付くキャラクターのタグになる。
let term (student: Manifest.Student) : string =
    match Map.tryFind (name student) termOverrides with
    | Some term -> term
    | None ->
        let character = tagWord baseOverrides student.Base

        match student.Costume with
        | None -> $"%s{character}_(%s{series})"
        | Some costume -> $"%s{character}_(%s{tagWord costumeOverrides costume})_(%s{series})"

/// 一緒に描かれることが多すぎて、相手の特徴が自分の頻度へ混ざる生徒の組。
/// キーが混ざる側の生徒のスラッグで、値が検索から除外する相手の生徒のスラッグ。
///
/// 投稿の少ない生徒が、決まった相手と一緒に描かれてばかりいると、
/// 相手の見た目のタグが閾値を超える頻度で付いてしまう。
/// 頻度の閾値では落とせないので、相手が写っている投稿を検索から外す。
///
/// トモエはチェリノと一緒に描かれることが多く、チェリノの付け髭がトモエの頻度へ0.4ほど混ざっていた。
let private companionExclusions: Map<string, string list> =
    Map [ "tomoe", [ "cherino" ] ]

/// 生徒のスラッグから、その生徒の全ての衣装の投稿に付くキャラクターのタグを導く。
let private characterTag (slug: string) : string =
    $"%s{tagWord baseOverrides slug}_(%s{series})"

/// 生徒の衣装1つ分の検索クエリ。
/// 同じ生徒の他の衣装違いを除外して、他の衣装の特徴が頻度へ混ざるのを減らす。
/// 素の衣装はキャラクターのタグから全ての衣装違いを除外したものになる。
/// 衣装違いからは素の衣装を除外できない。素の衣装だけを表すタグが無いため。
///
/// 一緒に描かれることが多すぎる相手が決まっている生徒は、相手の写っている投稿も除外する。
/// 相手はキャラクターのタグで除外するので、相手のどの衣装の投稿も外れる。
///
/// 除外するタグも検索に使えるタグの数に数えられる。
/// 衣装違いが2つまでで、相手の除外が無い生徒なら、どのクエリも3タグに収まる。
/// 収まらない組み合わせを足すと、マニフェストの全ての対象を確かめるテストが落ちる。
let query (students: Manifest.Student list) (student: Manifest.Student) : string =
    let others =
        students
        |> List.choose (fun other ->
            if other.Base = student.Base && other.Costume.IsSome && other <> student then
                Some $"-%s{term other}"
            else
                None)

    let companions =
        Map.tryFind student.Base companionExclusions
        |> Option.defaultValue []
        |> List.map (fun slug -> $"-%s{characterTag slug}")

    term student :: others @ companions |> String.concat " "

/// 生徒の一覧から、引く対象を導く。並びは生徒の一覧の順のまま。
let targets (students: Manifest.Student list) : DanbooruSnapshot.Target list =
    students
    |> List.map (fun student ->
        { Name = name student
          Query = query students student })
