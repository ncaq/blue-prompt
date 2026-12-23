/// 見た目のタグをdanbooruから引く対象の導出。
/// 生徒の一覧の生徒と衣装から、danbooruのタグと検索クエリを決める。
///
/// danbooruはキャラクターを`yuuka_(blue_archive)`、
/// 衣装違いを`yuuka_(track)_(blue_archive)`のタグで表す。
/// 衣装違いのタグが付いた投稿にはキャラクターのタグも付くので、通常衣装だけを表すタグは無い。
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

/// 生徒と衣装の組み合わせの形では表せない対象の、検索に使う語。キーは対象の名前(Roster.slug)。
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
let term (student: Roster.Student) : string =
    match Map.tryFind (Roster.slug student) termOverrides with
    | Some term -> term
    | None ->
        let character = tagWord baseOverrides student.Base

        match student.Costume with
        | None -> $"%s{character}_(%s{series})"
        | Some costume -> $"%s{character}_(%s{tagWord costumeOverrides costume})_(%s{series})"

/// 一緒に描かれることが多すぎて、相手の特徴が自分の頻度へ混ざる対象と、その相手。
/// キーが混ざる側の対象の名前(Roster.slug)で、値が検索から除外する相手の生徒のスラッグ。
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
let private companionExclusions: Map<string, string list> =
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

/// 生徒の衣装1つ分の検索クエリ。
/// 同じ生徒の他の衣装違いを除外して、他の衣装の特徴が頻度へ混ざるのを減らす。
/// 素の衣装はキャラクターのタグから全ての衣装違いを除外したものになる。
/// 衣装違いからは素の衣装を除外できない。素の衣装だけを表すタグが無いため。
///
/// 一緒に描かれることが多すぎる相手が決まっている対象は、相手の写っている投稿も除外する。
/// 相手はキャラクターのタグで除外するので、相手のどの衣装の投稿も外れる。
///
/// 除外するタグも検索に使えるタグの数に数えられる。
/// 衣装違いが2つまでで、相手の除外が無い生徒なら、どのクエリも3タグに収まる。
/// 収まらない組み合わせを足すと、生徒の一覧の全ての対象を確かめるテストが落ちる。
let query (students: Roster.Student list) (student: Roster.Student) : string =
    let others =
        students
        |> List.choose (fun other ->
            if other.Base = student.Base && other.Costume.IsSome && other <> student then
                Some $"-%s{term other}"
            else
                None)

    let companions =
        Map.tryFind (Roster.slug student) companionExclusions
        |> Option.defaultValue []
        |> List.map (fun slug -> $"-%s{characterTag slug}")

    term student :: others @ companions |> String.concat " "

/// 生徒の一覧から、引く対象を導く。並びは生徒の一覧の順のまま。
let targets (students: Roster.Student list) : DanbooruSnapshot.Target list =
    students
    |> List.map (fun student ->
        { Name = Roster.slug student
          Query = query students student })
