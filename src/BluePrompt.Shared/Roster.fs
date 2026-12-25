/// 実装済みの生徒と衣装の一覧。
/// 一覧は外部の設定ファイルではなくここにF#の値として書く。
/// コンパイラが型を検査し、コメントも書け、パーサも要らない。
///
/// 本体(BluePrompt)のマニフェストと、見た目の生成器(BluePrompt.Appearance.Generator)の両方が読む。
/// 生成器は本体を参照できないので、共有のライブラリに置いている。
/// 本体は生成した見た目のソースを参照するため、生成器が本体を参照すると、
/// 生成物がコンパイルできなくなった時に生成器もビルドできず、生成し直せなくなる。
module BluePrompt.Roster

/// スタイルで姿の変わる衣装の、スタイル1つ分の姿。
/// スタイルはゲーム内の編成画面で切り替える同じ衣装の別の形で、
/// wikiruは1つのページの中で、基本情報やスキルの節をスタイルごとのタブに分けて書く。
type Style =
    {
        /// wikiruのページの、そのスタイルのタブのラベル。
        Tab: string
        /// 姿を見分ける名前。Figure.Nameになる。
        Name: string
    }

/// 生徒1人の衣装1つ分のwikiruのページと、生成物の置き場所を決める名前。
/// 生徒個別のナレッジのスキルと、role-playスキルが読む衣装は全てこの値から導出するので、
/// 対応の食い違いが起きない。
type Student =
    {
        /// wikiruのページ名。素の衣装は生徒名そのままで、衣装違いは「生徒名（衣装名）」。
        Page: string
        /// ベースの生徒のローマ字のスラッグ。
        /// role-playスキルのディレクトリ名と、ナレッジのスキル名の元になる。
        Base: string
        /// 衣装を英語へ訳したスラッグ。素の衣装ならNone。
        Costume: string option
        /// スタイルで姿の変わる衣装の、スタイルごとの姿。並びはページのタブの順。
        /// スタイルを持たない衣装と、スタイルを切り替えても姿の変わらない衣装では空。
        Styles: Style list
    }

/// 生徒の衣装1つ分を見分ける名前。
/// 素の衣装は生徒のスラッグそのままで、衣装違いは衣装のスラッグを`-`で繋ぐ(yuuka、yuuka-track)。
/// ナレッジのスキル名の元になり、スタイルで姿の変わらない衣装では姿の名前にもなる。
let slug (student: Student) : string =
    match student.Costume with
    | None -> student.Base
    | Some costume -> $"%s{student.Base}-%s{costume}"

/// 見た目を持つ姿1つ。
/// ふつうは衣装1つにあたり、スタイルで姿の変わる衣装ではスタイル1つにあたる。
/// 見た目はwikiruのページではなく姿ごとに決まるので、
/// danbooruの検索、立ち絵、生成した見た目、手で書く見た目の文章はこの単位で扱う。
type Figure =
    {
        /// 姿を見せる衣装。
        Student: Student
        /// スタイルのタブのラベル。衣装がスタイルで姿を変えなければNone。
        Style: string option
        /// 姿を見分ける名前。
        /// danbooruのスナップショットと、立ち絵を置く作業ディレクトリと、見た目の文章のファイルの名前になり、
        /// 生成した見た目を引く索引のキーになる。
        Name: string
    }

/// 衣装の並びを、見た目を持つ姿の並びにする。
/// スタイルで姿の変わる衣装はスタイルごとの姿に、それ以外の衣装は衣装の名前の姿1つになる。
/// 並びは衣装の並びのままで、スタイルはタブの順に続く。
let figures (students: Student list) : Figure list =
    students
    |> List.collect (fun student ->
        match student.Styles with
        | [] ->
            [ { Student = student
                Style = None
                Name = slug student } ]
        | styles ->
            styles
            |> List.map (fun style ->
                { Student = student
                  Style = Some style.Tab
                  Name = style.Name }))

/// ナレッジのスキルを置くディレクトリ。パスはリポジトリのルートからの相対。
let knowledgeSkillsDirectory: Singulink.IO.IRelativeDirectoryPath =
    SkillFile.pluginsDirectory
    + Paths.parseRelativeDirectory "jp-wikiru-bluearchive"
    + SkillFile.skillsDirectory

/// 生徒個別のナレッジのスキル名。
/// スキルはwikiruのページ1つ、つまり衣装1つごとに分かれるので、costumeを接頭辞にする。
/// 素はcostume-<base>、衣装違いはcostume-<base>-<costume>。
let studentSkillName (student: Student) : string = $"costume-%s{slug student}"

/// 生徒個別のナレッジのスキルのディレクトリ。パスはリポジトリのルートからの相対。
/// 本体はここへSKILL.mdとskill.jsonを書き出し、見た目の生成器はskill.jsonから立ち絵のURLを読む。
let studentSkillDirectory (student: Student) : Singulink.IO.IRelativeDirectoryPath =
    knowledgeSkillsDirectory
    + Paths.parseRelativeDirectory (studentSkillName student)

/// ベースの生徒1人分の行を、素の衣装を先頭にして衣装違いを続けた並びにする。
/// 衣装違いは、wikiruのページ名の括弧の中の衣装名と、それを英語へ訳したスラッグの組で書く。
/// 衣装違いのページ名は全て「生徒名（衣装名）」の形なので、生徒名を繰り返さずに済む。
let private student
    (name: string)
    (slug: string)
    (costumes: (string * string) list)
    : Student list =
    { Page = name
      Base = slug
      Costume = None
      Styles = [] }
    :: (costumes
        |> List.map (fun (costumeName, costumeSlug) ->
            { Page = $"%s{name}（%s{costumeName}）"
              Base = slug
              Costume = Some costumeSlug
              Styles = [] }))

/// 生徒1人分の行のうち、スタイルで姿の変わる衣装違いへ、スタイルごとの姿を足す。
/// スタイルは、wikiruのページのタブのラベルと、姿の名前の組で、タブの順に書く。
/// 先頭のタブはページ名と同じ姿なので、姿の名前には衣装の名前をそのまま使う。
/// 名前の衣装違いが行に無ければ、書き間違いなので止める。
let private styled
    (costume: string)
    (styles: (string * string) list)
    (students: Student list)
    : Student list =
    if not (students |> List.exists (fun student -> student.Costume = Some costume)) then
        invalidArg (nameof costume) $"衣装違いがありません: %s{costume}"

    students
    |> List.map (fun student ->
        if student.Costume = Some costume then
            { student with
                Styles = styles |> List.map (fun (tab, name) -> { Tab = tab; Name = name }) }
        else
            student)

/// 実装済みの全生徒。ベースの生徒1人を1行で書く。
/// 衣装違いもwikiruのページが分かれているため、展開した後は衣装ごとに1つの要素になる。
/// 並びはベースの生徒の五十音順で、素の衣装を先頭に衣装違いが続く。
/// 出典はwikiruのキャラクター一覧で、プレイアブルではない登場人物は含めずunplayablesへ置く。
///
/// スタイルで姿の変わる衣装だけは、行の後ろへスタイルごとの姿を足す。
/// ホシノ（臨戦）もページを防御型と攻撃型のタブに分けるが、
/// 立ち絵で違うのは盾を構えるか背負うかだけで、姿は変わらないので足さない。
let students: Student list =
    List.concat
        [ student "アイリ" "airi" [ "バンド", "band" ]
          student "アオバ" "aoba" []
          student "アカネ" "akane" [ "バニーガール", "bunny-girl"; "制服", "uniform" ]
          student "アカリ" "akari" [ "正月", "new-year" ]
          student "アコ" "ako" [ "ドレス", "dress" ]
          student "アスナ" "asuna" [ "バニーガール", "bunny-girl"; "制服", "uniform" ]
          student "アズサ" "azusa" [ "レーシング", "racing"; "水着", "swimsuit" ]
          student "アツコ" "atsuko" [ "水着", "swimsuit" ]
          student "アヤネ" "ayane" [ "水着", "swimsuit" ]
          student "アリス" "aris" [ "メイド", "maid"; "臨戦", "battle" ]
          student "アル" "aru" [ "ドレス", "dress"; "正月", "new-year" ]
          student "アンナ" "anna" []
          student "イオリ" "iori" [ "水着", "swimsuit" ]
          student "イズナ" "izuna" [ "水着", "swimsuit" ]
          student "イズミ" "izumi" [ "正月", "new-year"; "水着", "swimsuit" ]
          student "イチカ" "ichika" [ "水着", "swimsuit" ]
          student "イブキ" "ibuki" [ "水着", "swimsuit" ]
          student "イロハ" "iroha" [ "水着", "swimsuit" ]
          student "ウイ" "ui" [ "水着", "swimsuit" ]
          student "ウタハ" "utaha" [ "応援団", "cheer-squad" ]
          student "ウミカ" "umika" []
          student "ウララ" "urara" []
          student "エイミ" "eimi" [ "水着", "swimsuit"; "臨戦", "battle" ]
          student "エリ" "eri" []
          student "エリカ" "erika" []
          student "エリナ" "erina" []
          student "オトギ" "otogi" []
          student "カエデ" "kaede" []
          student "カスミ" "kasumi" [ "水着", "swimsuit" ]
          student "カズサ" "kazusa" [ "バンド", "band" ]
          student "カノエ" "kanoe" []
          student "カホ" "kaho" []
          student "カヨコ" "kayoko" [ "ドレス", "dress"; "正月", "new-year" ]
          student "カリン" "karin" [ "バニーガール", "bunny-girl"; "制服", "uniform" ]
          student "カンナ" "kanna" [ "水着", "swimsuit" ]
          student "キキョウ" "kikyou" [ "水着", "swimsuit" ]
          student "キサキ" "kisaki" [ "水着", "swimsuit" ]
          student "キララ" "kirara" []
          student "キリノ" "kirino" [ "水着", "swimsuit" ]
          student "クルミ" "kurumi" []
          student "ケイ" "kei" []
          student "ココナ" "kokona" []
          student "ココロ" "kokoro" []
          student "コタマ" "kotama" [ "キャンプ", "camp" ]
          student "コトネ" "kotone" []
          student "コトリ" "kotori" [ "応援団", "cheer-squad" ]
          student "コノカ" "konoka" []
          student "コハル" "koharu" [ "水着", "swimsuit" ]
          student "コユキ" "koyuki" [ "パジャマ", "pajama" ]
          student "サオリ" "saori" [ "ドレス", "dress"; "水着", "swimsuit" ]
          student "サキ" "saki" [ "水着", "swimsuit" ]
          student "サクラコ" "sakurako" [ "アイドル", "idol" ]
          student "サツキ" "satsuki" [ "水着", "swimsuit" ]
          student "サヤ" "saya" [ "私服", "casual" ]
          student "シグレ" "shigure" [ "温泉", "hot-spring" ]
          student "シズコ" "shizuko" [ "水着", "swimsuit" ]
          student "シミコ" "shimiko" [ "マジカル", "magical" ]
          // 水着はシュンのままの姿と、シュン（幼女）と同じ子供の姿のシュエリンを切り替える。
          student "シュン" "shun" [ "幼女", "small"; "水着", "swimsuit" ]
          |> styled "swimsuit" [ "シュン（水着）", "shun-swimsuit"; "シュエリン（水着）", "shun-small-swimsuit" ]
          student "シロコ" "shiroko" [ "ライディング", "riding"; "水着", "swimsuit" ]
          student "シロコ＊テラー" "shiroko-terror" []
          student "ジュリ" "juri" [ "アルバイト", "part-timer" ]
          student "ジュンコ" "junko" [ "正月", "new-year" ]
          student "スズミ" "suzumi" [ "マジカル", "magical" ]
          student "スバル" "subaru" []
          student "スミレ" "sumire" [ "アルバイト", "part-timer" ]
          student "セイア" "seia" [ "水着", "swimsuit" ]
          student "セナ" "sena" [ "私服", "casual" ]
          student "セリカ" "serika" [ "正月", "new-year"; "水着", "swimsuit" ]
          student "セリナ" "serina" [ "クリスマス", "christmas" ]
          student "タカネ" "takane" []
          student "チアキ" "chiaki" [ "水着", "swimsuit" ]
          student "チェリノ" "cherino" [ "温泉", "hot-spring" ]
          student "チセ" "chise" [ "水着", "swimsuit" ]
          student "チナツ" "chinatsu" [ "温泉", "hot-spring" ]
          student "チヒロ" "chihiro" []
          student "ツクヨ" "tsukuyo" [ "ドレス", "dress" ]
          student "ツバキ" "tsubaki" [ "ガイド", "guide" ]
          student "ツムギ" "tsumugi" []
          student "ツルギ" "tsurugi" [ "水着", "swimsuit" ]
          student "トキ" "toki" [ "バニーガール", "bunny-girl"; "臨戦", "battle" ]
          student "トモエ" "tomoe" [ "チーパオ", "qipao" ]
          student "ナギサ" "nagisa" [ "水着", "swimsuit" ]
          student "ナグサ" "nagusa" [ "水着", "swimsuit" ]
          student "ナツ" "natsu" [ "バンド", "band" ]
          student "ニコ" "niko" []
          student "ニヤ" "niya" []
          student "ネル" "neru" [ "バニーガール", "bunny-girl"; "制服", "uniform" ]
          student "ノア" "noa" [ "パジャマ", "pajama" ]
          student "ノゾミ" "nozomi" []
          student "ノドカ" "nodoka" [ "温泉", "hot-spring" ]
          student "ノノミ" "nonomi" [ "水着", "swimsuit" ]
          student "ハスミ" "hasumi" [ "体操服", "track"; "水着", "swimsuit" ]
          student "ハナエ" "hanae" [ "クリスマス", "christmas" ]
          student "ハナコ" "hanako" [ "水着", "swimsuit" ]
          student "ハルカ" "haruka" [ "ドレス", "dress"; "正月", "new-year" ]
          student "ハルナ" "haruna" [ "体操服", "track"; "正月", "new-year" ]
          student "ハレ" "hare" [ "キャンプ", "camp" ]
          student "ヒカリ" "hikari" []
          student "ヒナ" "hina" [ "ドレス", "dress"; "水着", "swimsuit" ]
          student "ヒナタ" "hinata" [ "水着", "swimsuit" ]
          student "ヒビキ" "hibiki" [ "応援団", "cheer-squad" ]
          student "ヒフミ" "hifumi" [ "レーシング", "racing"; "水着", "swimsuit" ]
          student "ヒマリ" "himari" [ "臨戦", "battle" ]
          student "ヒヨリ" "hiyori" [ "水着", "swimsuit" ]
          student "フィーナ" "fina" [ "ガイド", "guide" ]
          student "フウカ" "fuuka" [ "正月", "new-year" ]
          student "フブキ" "fubuki" [ "水着", "swimsuit" ]
          student "フユ" "fuyu" []
          student "ホシノ" "hoshino" [ "水着", "swimsuit"; "臨戦", "battle" ]
          student "マキ" "maki" [ "キャンプ", "camp" ]
          student "マコト" "makoto" [ "水着", "swimsuit" ]
          student "マシロ" "mashiro" [ "水着", "swimsuit" ]
          student "マナミ" "manami" []
          student "マリー" "mari" [ "アイドル", "idol"; "体操服", "track" ]
          student "マリナ" "marina" [ "チーパオ", "qipao" ]
          student "ミカ" "mika" [ "水着", "swimsuit" ]
          student "ミサキ" "misaki" [ "水着", "swimsuit" ]
          student "ミチル" "michiru" [ "ドレス", "dress" ]
          student "ミドリ" "midori" [ "メイド", "maid" ]
          student "ミナ" "mina" []
          student "ミネ" "mine" [ "アイドル", "idol" ]
          student "ミノリ" "minori" []
          student "ミモリ" "mimori" [ "水着", "swimsuit" ]
          student "ミヤコ" "miyako" [ "水着", "swimsuit" ]
          student "ミユ" "miyu" [ "水着", "swimsuit" ]
          student "ミヨ" "miyo" []
          student "ムツキ" "mutsuki" [ "ドレス", "dress"; "正月", "new-year" ]
          student "メグ" "megu" []
          student "メル" "meru" []
          student "モエ" "moe" [ "水着", "swimsuit" ]
          student "モミジ" "momiji" []
          student "モモイ" "momoi" [ "メイド", "maid" ]
          student "ヤクモ" "yakumo" []
          student "ユウカ" "yuuka" [ "パジャマ", "pajama"; "体操服", "track" ]
          student "ユカリ" "yukari" [ "水着", "swimsuit" ]
          student "ユズ" "yuzu" [ "メイド", "maid"; "臨戦", "battle" ]
          student "ヨシミ" "yoshimi" [ "バンド", "band" ]
          student "ラナ" "rana" []
          student "ラブ" "love" []
          student "リオ" "rio" [ "臨戦", "battle" ]
          student "リツ" "ritsu" []
          student "ルミ" "rumi" []
          student "レイ" "rei" []
          student "レイサ" "reisa" [ "マジカル", "magical" ]
          student "レイジョ" "reijo" []
          student "レナ" "rena" []
          student "レンゲ" "renge" [ "水着", "swimsuit" ]
          student "ワカモ" "wakamo" [ "水着", "swimsuit" ]
          student "御坂美琴" "misaka-mikoto" []
          student "佐天涙子" "saten-ruiko" []
          student "初音ミク" "hatsune-miku" []
          student "食蜂操祈" "shokuhou-misaki" [] ]
