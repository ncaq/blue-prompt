/// リポジトリの生成物の一覧と、その一括更新。
/// 一覧は外部の設定ファイルではなくここにF#の値として書く。
/// コンパイラが型を検査し、コメントも書け、パーサも要らない。
/// 生成コマンドは元々コンパイルしてから走るので、足す手間も変わらない。
/// 新しい生徒は個別コマンドで生成してから、以後の一括更新に含めるためここへ足す。
module BluePrompt.Manifest

open System.IO
open System.Threading.Tasks
open Singulink.IO

/// 一括更新で失敗した対象の表示名と原因。
/// 原因の例外だけではどの対象で落ちたのか分からないことがあるため、表示名を添える。
exception GenerationFailed of name: string * error: exn

/// ナレッジのスキルを置くディレクトリ。パスはリポジトリのルートからの相対。
let private knowledgeSkillsDirectory: IRelativeDirectoryPath =
    Paths.parseRelativeDirectory "plugins/jp-wikiru-bluearchive/skills"

/// ナレッジのスキルのディレクトリ。パスはリポジトリのルートからの相対。
let private knowledgeSkillDirectory (name: string) : IRelativeDirectoryPath =
    knowledgeSkillsDirectory + Paths.parseRelativeDirectory name

/// role-playスキルのテンプレートを置くディレクトリ。パスはリポジトリのルートからの相対。
let private rolePlayDirectory: IRelativeDirectoryPath =
    Paths.parseRelativeDirectory "plugins/role-play"

/// キャラ呼称表の生成物。role-playスキルの生成も読むため、パスを共有する。
let private appellationJson: IRelativeFilePath =
    knowledgeSkillDirectory "appellation" + Paths.parseRelativeFile "reference.json"

/// 生徒1人の衣装1つ分のwikiruのページと、生成物の置き場所を決める名前。
/// 生徒個別のナレッジのスキルと、role-playスキルが読む衣装は全てこの1行から導出するので、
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
    }

/// 生徒個別のナレッジのスキル名。
/// スキルはwikiruのページ1つ、つまり衣装1つごとに分かれるので、costumeを接頭辞にする。
/// 素はcostume-<base>、衣装違いはcostume-<base>-<costume>。
let studentSkillName (student: Student) : string =
    match student.Costume with
    | None -> $"costume-%s{student.Base}"
    | Some costume -> $"costume-%s{student.Base}-%s{costume}"

/// 生徒個別のナレッジのスキルのディレクトリ。パスはリポジトリのルートからの相対。
let private studentSkillDirectory (student: Student) : IRelativeDirectoryPath =
    knowledgeSkillDirectory (studentSkillName student)

/// 実装済みの全生徒。衣装違いもwikiruのページが分かれているため1行ずつ持つ。
/// 並びはベースの生徒の五十音順で、素の衣装を先頭に衣装違いが続く。
/// 出典はwikiruのキャラクター一覧で、プレイアブルではない登場人物は含めずunplayablesへ置く。
let students: Student list =
    [ { Page = "アイリ"
        Base = "airi"
        Costume = None }
      { Page = "アイリ（バンド）"
        Base = "airi"
        Costume = Some "band" }
      { Page = "アオバ"
        Base = "aoba"
        Costume = None }
      { Page = "アカネ"
        Base = "akane"
        Costume = None }
      { Page = "アカネ（バニーガール）"
        Base = "akane"
        Costume = Some "bunny-girl" }
      { Page = "アカネ（制服）"
        Base = "akane"
        Costume = Some "uniform" }
      { Page = "アカリ"
        Base = "akari"
        Costume = None }
      { Page = "アカリ（正月）"
        Base = "akari"
        Costume = Some "new-year" }
      { Page = "アコ"
        Base = "ako"
        Costume = None }
      { Page = "アコ（ドレス）"
        Base = "ako"
        Costume = Some "dress" }
      { Page = "アスナ"
        Base = "asuna"
        Costume = None }
      { Page = "アスナ（バニーガール）"
        Base = "asuna"
        Costume = Some "bunny-girl" }
      { Page = "アスナ（制服）"
        Base = "asuna"
        Costume = Some "uniform" }
      { Page = "アズサ"
        Base = "azusa"
        Costume = None }
      { Page = "アズサ（レーシング）"
        Base = "azusa"
        Costume = Some "racing" }
      { Page = "アズサ（水着）"
        Base = "azusa"
        Costume = Some "swimsuit" }
      { Page = "アツコ"
        Base = "atsuko"
        Costume = None }
      { Page = "アツコ（水着）"
        Base = "atsuko"
        Costume = Some "swimsuit" }
      { Page = "アヤネ"
        Base = "ayane"
        Costume = None }
      { Page = "アヤネ（水着）"
        Base = "ayane"
        Costume = Some "swimsuit" }
      { Page = "アリス"
        Base = "aris"
        Costume = None }
      { Page = "アリス（メイド）"
        Base = "aris"
        Costume = Some "maid" }
      { Page = "アリス（臨戦）"
        Base = "aris"
        Costume = Some "battle" }
      { Page = "アル"
        Base = "aru"
        Costume = None }
      { Page = "アル（ドレス）"
        Base = "aru"
        Costume = Some "dress" }
      { Page = "アル（正月）"
        Base = "aru"
        Costume = Some "new-year" }
      { Page = "アンナ"
        Base = "anna"
        Costume = None }
      { Page = "イオリ"
        Base = "iori"
        Costume = None }
      { Page = "イオリ（水着）"
        Base = "iori"
        Costume = Some "swimsuit" }
      { Page = "イズナ"
        Base = "izuna"
        Costume = None }
      { Page = "イズナ（水着）"
        Base = "izuna"
        Costume = Some "swimsuit" }
      { Page = "イズミ"
        Base = "izumi"
        Costume = None }
      { Page = "イズミ（正月）"
        Base = "izumi"
        Costume = Some "new-year" }
      { Page = "イズミ（水着）"
        Base = "izumi"
        Costume = Some "swimsuit" }
      { Page = "イチカ"
        Base = "ichika"
        Costume = None }
      { Page = "イチカ（水着）"
        Base = "ichika"
        Costume = Some "swimsuit" }
      { Page = "イブキ"
        Base = "ibuki"
        Costume = None }
      { Page = "イブキ（水着）"
        Base = "ibuki"
        Costume = Some "swimsuit" }
      { Page = "イロハ"
        Base = "iroha"
        Costume = None }
      { Page = "イロハ（水着）"
        Base = "iroha"
        Costume = Some "swimsuit" }
      { Page = "ウイ"
        Base = "ui"
        Costume = None }
      { Page = "ウイ（水着）"
        Base = "ui"
        Costume = Some "swimsuit" }
      { Page = "ウタハ"
        Base = "utaha"
        Costume = None }
      { Page = "ウタハ（応援団）"
        Base = "utaha"
        Costume = Some "cheer-squad" }
      { Page = "ウミカ"
        Base = "umika"
        Costume = None }
      { Page = "ウララ"
        Base = "urara"
        Costume = None }
      { Page = "エイミ"
        Base = "eimi"
        Costume = None }
      { Page = "エイミ（水着）"
        Base = "eimi"
        Costume = Some "swimsuit" }
      { Page = "エイミ（臨戦）"
        Base = "eimi"
        Costume = Some "battle" }
      { Page = "エリ"
        Base = "eri"
        Costume = None }
      { Page = "エリカ"
        Base = "erika"
        Costume = None }
      { Page = "エリナ"
        Base = "erina"
        Costume = None }
      { Page = "オトギ"
        Base = "otogi"
        Costume = None }
      { Page = "カエデ"
        Base = "kaede"
        Costume = None }
      { Page = "カスミ"
        Base = "kasumi"
        Costume = None }
      { Page = "カスミ（水着）"
        Base = "kasumi"
        Costume = Some "swimsuit" }
      { Page = "カズサ"
        Base = "kazusa"
        Costume = None }
      { Page = "カズサ（バンド）"
        Base = "kazusa"
        Costume = Some "band" }
      { Page = "カノエ"
        Base = "kanoe"
        Costume = None }
      { Page = "カホ"
        Base = "kaho"
        Costume = None }
      { Page = "カヨコ"
        Base = "kayoko"
        Costume = None }
      { Page = "カヨコ（ドレス）"
        Base = "kayoko"
        Costume = Some "dress" }
      { Page = "カヨコ（正月）"
        Base = "kayoko"
        Costume = Some "new-year" }
      { Page = "カリン"
        Base = "karin"
        Costume = None }
      { Page = "カリン（バニーガール）"
        Base = "karin"
        Costume = Some "bunny-girl" }
      { Page = "カリン（制服）"
        Base = "karin"
        Costume = Some "uniform" }
      { Page = "カンナ"
        Base = "kanna"
        Costume = None }
      { Page = "カンナ（水着）"
        Base = "kanna"
        Costume = Some "swimsuit" }
      { Page = "キキョウ"
        Base = "kikyou"
        Costume = None }
      { Page = "キキョウ（水着）"
        Base = "kikyou"
        Costume = Some "swimsuit" }
      { Page = "キサキ"
        Base = "kisaki"
        Costume = None }
      { Page = "キサキ（水着）"
        Base = "kisaki"
        Costume = Some "swimsuit" }
      { Page = "キララ"
        Base = "kirara"
        Costume = None }
      { Page = "キリノ"
        Base = "kirino"
        Costume = None }
      { Page = "キリノ（水着）"
        Base = "kirino"
        Costume = Some "swimsuit" }
      { Page = "クルミ"
        Base = "kurumi"
        Costume = None }
      { Page = "ケイ"
        Base = "kei"
        Costume = None }
      { Page = "ココナ"
        Base = "kokona"
        Costume = None }
      { Page = "ココロ"
        Base = "kokoro"
        Costume = None }
      { Page = "コタマ"
        Base = "kotama"
        Costume = None }
      { Page = "コタマ（キャンプ）"
        Base = "kotama"
        Costume = Some "camp" }
      { Page = "コトネ"
        Base = "kotone"
        Costume = None }
      { Page = "コトリ"
        Base = "kotori"
        Costume = None }
      { Page = "コトリ（応援団）"
        Base = "kotori"
        Costume = Some "cheer-squad" }
      { Page = "コノカ"
        Base = "konoka"
        Costume = None }
      { Page = "コハル"
        Base = "koharu"
        Costume = None }
      { Page = "コハル（水着）"
        Base = "koharu"
        Costume = Some "swimsuit" }
      { Page = "コユキ"
        Base = "koyuki"
        Costume = None }
      { Page = "コユキ（パジャマ）"
        Base = "koyuki"
        Costume = Some "pajama" }
      { Page = "サオリ"
        Base = "saori"
        Costume = None }
      { Page = "サオリ（ドレス）"
        Base = "saori"
        Costume = Some "dress" }
      { Page = "サオリ（水着）"
        Base = "saori"
        Costume = Some "swimsuit" }
      { Page = "サキ"
        Base = "saki"
        Costume = None }
      { Page = "サキ（水着）"
        Base = "saki"
        Costume = Some "swimsuit" }
      { Page = "サクラコ"
        Base = "sakurako"
        Costume = None }
      { Page = "サクラコ（アイドル）"
        Base = "sakurako"
        Costume = Some "idol" }
      { Page = "サツキ"
        Base = "satsuki"
        Costume = None }
      { Page = "サツキ（水着）"
        Base = "satsuki"
        Costume = Some "swimsuit" }
      { Page = "サヤ"
        Base = "saya"
        Costume = None }
      { Page = "サヤ（私服）"
        Base = "saya"
        Costume = Some "casual" }
      { Page = "シグレ"
        Base = "shigure"
        Costume = None }
      { Page = "シグレ（温泉）"
        Base = "shigure"
        Costume = Some "hot-spring" }
      { Page = "シズコ"
        Base = "shizuko"
        Costume = None }
      { Page = "シズコ（水着）"
        Base = "shizuko"
        Costume = Some "swimsuit" }
      { Page = "シミコ"
        Base = "shimiko"
        Costume = None }
      { Page = "シュン"
        Base = "shun"
        Costume = None }
      { Page = "シュン（幼女）"
        Base = "shun"
        Costume = Some "small" }
      { Page = "シュン（水着）"
        Base = "shun"
        Costume = Some "swimsuit" }
      { Page = "シロコ"
        Base = "shiroko"
        Costume = None }
      { Page = "シロコ（ライディング）"
        Base = "shiroko"
        Costume = Some "riding" }
      { Page = "シロコ（水着）"
        Base = "shiroko"
        Costume = Some "swimsuit" }
      { Page = "シロコ＊テラー"
        Base = "shiroko-terror"
        Costume = None }
      { Page = "ジュリ"
        Base = "juri"
        Costume = None }
      { Page = "ジュリ（アルバイト）"
        Base = "juri"
        Costume = Some "part-timer" }
      { Page = "ジュンコ"
        Base = "junko"
        Costume = None }
      { Page = "ジュンコ（正月）"
        Base = "junko"
        Costume = Some "new-year" }
      { Page = "スズミ"
        Base = "suzumi"
        Costume = None }
      { Page = "スズミ（マジカル）"
        Base = "suzumi"
        Costume = Some "magical" }
      { Page = "スバル"
        Base = "subaru"
        Costume = None }
      { Page = "スミレ"
        Base = "sumire"
        Costume = None }
      { Page = "スミレ（アルバイト）"
        Base = "sumire"
        Costume = Some "part-timer" }
      { Page = "セイア"
        Base = "seia"
        Costume = None }
      { Page = "セイア（水着）"
        Base = "seia"
        Costume = Some "swimsuit" }
      { Page = "セナ"
        Base = "sena"
        Costume = None }
      { Page = "セナ（私服）"
        Base = "sena"
        Costume = Some "casual" }
      { Page = "セリカ"
        Base = "serika"
        Costume = None }
      { Page = "セリカ（正月）"
        Base = "serika"
        Costume = Some "new-year" }
      { Page = "セリカ（水着）"
        Base = "serika"
        Costume = Some "swimsuit" }
      { Page = "セリナ"
        Base = "serina"
        Costume = None }
      { Page = "セリナ（クリスマス）"
        Base = "serina"
        Costume = Some "christmas" }
      { Page = "タカネ"
        Base = "takane"
        Costume = None }
      { Page = "チアキ"
        Base = "chiaki"
        Costume = None }
      { Page = "チアキ（水着）"
        Base = "chiaki"
        Costume = Some "swimsuit" }
      { Page = "チェリノ"
        Base = "cherino"
        Costume = None }
      { Page = "チェリノ（温泉）"
        Base = "cherino"
        Costume = Some "hot-spring" }
      { Page = "チセ"
        Base = "chise"
        Costume = None }
      { Page = "チセ（水着）"
        Base = "chise"
        Costume = Some "swimsuit" }
      { Page = "チナツ"
        Base = "chinatsu"
        Costume = None }
      { Page = "チナツ（温泉）"
        Base = "chinatsu"
        Costume = Some "hot-spring" }
      { Page = "チヒロ"
        Base = "chihiro"
        Costume = None }
      { Page = "ツクヨ"
        Base = "tsukuyo"
        Costume = None }
      { Page = "ツクヨ（ドレス）"
        Base = "tsukuyo"
        Costume = Some "dress" }
      { Page = "ツバキ"
        Base = "tsubaki"
        Costume = None }
      { Page = "ツバキ（ガイド）"
        Base = "tsubaki"
        Costume = Some "guide" }
      { Page = "ツムギ"
        Base = "tsumugi"
        Costume = None }
      { Page = "ツルギ"
        Base = "tsurugi"
        Costume = None }
      { Page = "ツルギ（水着）"
        Base = "tsurugi"
        Costume = Some "swimsuit" }
      { Page = "トキ"
        Base = "toki"
        Costume = None }
      { Page = "トキ（バニーガール）"
        Base = "toki"
        Costume = Some "bunny-girl" }
      { Page = "トキ（臨戦）"
        Base = "toki"
        Costume = Some "battle" }
      { Page = "トモエ"
        Base = "tomoe"
        Costume = None }
      { Page = "トモエ（チーパオ）"
        Base = "tomoe"
        Costume = Some "qipao" }
      { Page = "ナギサ"
        Base = "nagisa"
        Costume = None }
      { Page = "ナギサ（水着）"
        Base = "nagisa"
        Costume = Some "swimsuit" }
      { Page = "ナグサ"
        Base = "nagusa"
        Costume = None }
      { Page = "ナグサ（水着）"
        Base = "nagusa"
        Costume = Some "swimsuit" }
      { Page = "ナツ"
        Base = "natsu"
        Costume = None }
      { Page = "ナツ（バンド）"
        Base = "natsu"
        Costume = Some "band" }
      { Page = "ニコ"
        Base = "niko"
        Costume = None }
      { Page = "ニヤ"
        Base = "niya"
        Costume = None }
      { Page = "ネル"
        Base = "neru"
        Costume = None }
      { Page = "ネル（バニーガール）"
        Base = "neru"
        Costume = Some "bunny-girl" }
      { Page = "ネル（制服）"
        Base = "neru"
        Costume = Some "uniform" }
      { Page = "ノア"
        Base = "noa"
        Costume = None }
      { Page = "ノア（パジャマ）"
        Base = "noa"
        Costume = Some "pajama" }
      { Page = "ノゾミ"
        Base = "nozomi"
        Costume = None }
      { Page = "ノドカ"
        Base = "nodoka"
        Costume = None }
      { Page = "ノドカ（温泉）"
        Base = "nodoka"
        Costume = Some "hot-spring" }
      { Page = "ノノミ"
        Base = "nonomi"
        Costume = None }
      { Page = "ノノミ（水着）"
        Base = "nonomi"
        Costume = Some "swimsuit" }
      { Page = "ハスミ"
        Base = "hasumi"
        Costume = None }
      { Page = "ハスミ（体操服）"
        Base = "hasumi"
        Costume = Some "track" }
      { Page = "ハスミ（水着）"
        Base = "hasumi"
        Costume = Some "swimsuit" }
      { Page = "ハナエ"
        Base = "hanae"
        Costume = None }
      { Page = "ハナエ（クリスマス）"
        Base = "hanae"
        Costume = Some "christmas" }
      { Page = "ハナコ"
        Base = "hanako"
        Costume = None }
      { Page = "ハナコ（水着）"
        Base = "hanako"
        Costume = Some "swimsuit" }
      { Page = "ハルカ"
        Base = "haruka"
        Costume = None }
      { Page = "ハルカ（ドレス）"
        Base = "haruka"
        Costume = Some "dress" }
      { Page = "ハルカ（正月）"
        Base = "haruka"
        Costume = Some "new-year" }
      { Page = "ハルナ"
        Base = "haruna"
        Costume = None }
      { Page = "ハルナ（体操服）"
        Base = "haruna"
        Costume = Some "track" }
      { Page = "ハルナ（正月）"
        Base = "haruna"
        Costume = Some "new-year" }
      { Page = "ハレ"
        Base = "hare"
        Costume = None }
      { Page = "ハレ（キャンプ）"
        Base = "hare"
        Costume = Some "camp" }
      { Page = "ヒカリ"
        Base = "hikari"
        Costume = None }
      { Page = "ヒナ"
        Base = "hina"
        Costume = None }
      { Page = "ヒナ（ドレス）"
        Base = "hina"
        Costume = Some "dress" }
      { Page = "ヒナ（水着）"
        Base = "hina"
        Costume = Some "swimsuit" }
      { Page = "ヒナタ"
        Base = "hinata"
        Costume = None }
      { Page = "ヒナタ（水着）"
        Base = "hinata"
        Costume = Some "swimsuit" }
      { Page = "ヒビキ"
        Base = "hibiki"
        Costume = None }
      { Page = "ヒビキ（応援団）"
        Base = "hibiki"
        Costume = Some "cheer-squad" }
      { Page = "ヒフミ"
        Base = "hifumi"
        Costume = None }
      { Page = "ヒフミ（レーシング）"
        Base = "hifumi"
        Costume = Some "racing" }
      { Page = "ヒフミ（水着）"
        Base = "hifumi"
        Costume = Some "swimsuit" }
      { Page = "ヒマリ"
        Base = "himari"
        Costume = None }
      { Page = "ヒマリ（臨戦）"
        Base = "himari"
        Costume = Some "battle" }
      { Page = "ヒヨリ"
        Base = "hiyori"
        Costume = None }
      { Page = "ヒヨリ（水着）"
        Base = "hiyori"
        Costume = Some "swimsuit" }
      { Page = "フィーナ"
        Base = "fina"
        Costume = None }
      { Page = "フィーナ（ガイド）"
        Base = "fina"
        Costume = Some "guide" }
      { Page = "フウカ"
        Base = "fuuka"
        Costume = None }
      { Page = "フウカ（正月）"
        Base = "fuuka"
        Costume = Some "new-year" }
      { Page = "フブキ"
        Base = "fubuki"
        Costume = None }
      { Page = "フブキ（水着）"
        Base = "fubuki"
        Costume = Some "swimsuit" }
      { Page = "フユ"
        Base = "fuyu"
        Costume = None }
      { Page = "ホシノ"
        Base = "hoshino"
        Costume = None }
      { Page = "ホシノ（水着）"
        Base = "hoshino"
        Costume = Some "swimsuit" }
      { Page = "ホシノ（臨戦）"
        Base = "hoshino"
        Costume = Some "battle" }
      { Page = "マキ"
        Base = "maki"
        Costume = None }
      { Page = "マキ（キャンプ）"
        Base = "maki"
        Costume = Some "camp" }
      { Page = "マコト"
        Base = "makoto"
        Costume = None }
      { Page = "マコト（水着）"
        Base = "makoto"
        Costume = Some "swimsuit" }
      { Page = "マシロ"
        Base = "mashiro"
        Costume = None }
      { Page = "マシロ（水着）"
        Base = "mashiro"
        Costume = Some "swimsuit" }
      { Page = "マナミ"
        Base = "manami"
        Costume = None }
      { Page = "マリー"
        Base = "mari"
        Costume = None }
      { Page = "マリー（アイドル）"
        Base = "mari"
        Costume = Some "idol" }
      { Page = "マリー（体操服）"
        Base = "mari"
        Costume = Some "track" }
      { Page = "マリナ"
        Base = "marina"
        Costume = None }
      { Page = "マリナ（チーパオ）"
        Base = "marina"
        Costume = Some "qipao" }
      { Page = "ミカ"
        Base = "mika"
        Costume = None }
      { Page = "ミカ（水着）"
        Base = "mika"
        Costume = Some "swimsuit" }
      { Page = "ミサキ"
        Base = "misaki"
        Costume = None }
      { Page = "ミサキ（水着）"
        Base = "misaki"
        Costume = Some "swimsuit" }
      { Page = "ミチル"
        Base = "michiru"
        Costume = None }
      { Page = "ミチル（ドレス）"
        Base = "michiru"
        Costume = Some "dress" }
      { Page = "ミドリ"
        Base = "midori"
        Costume = None }
      { Page = "ミドリ（メイド）"
        Base = "midori"
        Costume = Some "maid" }
      { Page = "ミナ"
        Base = "mina"
        Costume = None }
      { Page = "ミネ"
        Base = "mine"
        Costume = None }
      { Page = "ミネ（アイドル）"
        Base = "mine"
        Costume = Some "idol" }
      { Page = "ミノリ"
        Base = "minori"
        Costume = None }
      { Page = "ミモリ"
        Base = "mimori"
        Costume = None }
      { Page = "ミモリ（水着）"
        Base = "mimori"
        Costume = Some "swimsuit" }
      { Page = "ミヤコ"
        Base = "miyako"
        Costume = None }
      { Page = "ミヤコ（水着）"
        Base = "miyako"
        Costume = Some "swimsuit" }
      { Page = "ミユ"
        Base = "miyu"
        Costume = None }
      { Page = "ミユ（水着）"
        Base = "miyu"
        Costume = Some "swimsuit" }
      { Page = "ミヨ"
        Base = "miyo"
        Costume = None }
      { Page = "ムツキ"
        Base = "mutsuki"
        Costume = None }
      { Page = "ムツキ（ドレス）"
        Base = "mutsuki"
        Costume = Some "dress" }
      { Page = "ムツキ（正月）"
        Base = "mutsuki"
        Costume = Some "new-year" }
      { Page = "メグ"
        Base = "megu"
        Costume = None }
      { Page = "メル"
        Base = "meru"
        Costume = None }
      { Page = "モエ"
        Base = "moe"
        Costume = None }
      { Page = "モエ（水着）"
        Base = "moe"
        Costume = Some "swimsuit" }
      { Page = "モミジ"
        Base = "momiji"
        Costume = None }
      { Page = "モモイ"
        Base = "momoi"
        Costume = None }
      { Page = "モモイ（メイド）"
        Base = "momoi"
        Costume = Some "maid" }
      { Page = "ヤクモ"
        Base = "yakumo"
        Costume = None }
      { Page = "ユウカ"
        Base = "yuuka"
        Costume = None }
      { Page = "ユウカ（パジャマ）"
        Base = "yuuka"
        Costume = Some "pajama" }
      { Page = "ユウカ（体操服）"
        Base = "yuuka"
        Costume = Some "track" }
      { Page = "ユカリ"
        Base = "yukari"
        Costume = None }
      { Page = "ユカリ（水着）"
        Base = "yukari"
        Costume = Some "swimsuit" }
      { Page = "ユズ"
        Base = "yuzu"
        Costume = None }
      { Page = "ユズ（メイド）"
        Base = "yuzu"
        Costume = Some "maid" }
      { Page = "ユズ（臨戦）"
        Base = "yuzu"
        Costume = Some "battle" }
      { Page = "ヨシミ"
        Base = "yoshimi"
        Costume = None }
      { Page = "ヨシミ（バンド）"
        Base = "yoshimi"
        Costume = Some "band" }
      { Page = "ラナ"
        Base = "rana"
        Costume = None }
      { Page = "ラブ"
        Base = "love"
        Costume = None }
      { Page = "リオ"
        Base = "rio"
        Costume = None }
      { Page = "リオ（臨戦）"
        Base = "rio"
        Costume = Some "battle" }
      { Page = "リツ"
        Base = "ritsu"
        Costume = None }
      { Page = "ルミ"
        Base = "rumi"
        Costume = None }
      { Page = "レイ"
        Base = "rei"
        Costume = None }
      { Page = "レイサ"
        Base = "reisa"
        Costume = None }
      { Page = "レイサ（マジカル）"
        Base = "reisa"
        Costume = Some "magical" }
      { Page = "レイジョ"
        Base = "reijo"
        Costume = None }
      { Page = "レナ"
        Base = "rena"
        Costume = None }
      { Page = "レンゲ"
        Base = "renge"
        Costume = None }
      { Page = "レンゲ（水着）"
        Base = "renge"
        Costume = Some "swimsuit" }
      { Page = "ワカモ"
        Base = "wakamo"
        Costume = None }
      { Page = "ワカモ（水着）"
        Base = "wakamo"
        Costume = Some "swimsuit" }
      { Page = "御坂美琴"
        Base = "misaka-mikoto"
        Costume = None }
      { Page = "佐天涙子"
        Base = "saten-ruiko"
        Costume = None }
      { Page = "初音ミク"
        Base = "hatsune-miku"
        Costume = None }
      { Page = "食蜂操祈"
        Base = "shokuhou-misaki"
        Costume = None } ]

/// プレイアブルではない登場人物。
/// 未実装の生徒と、アロナのように生徒ではない人物の両方を含む。
/// ロールプレイの対象にせず、生徒の会話で話題に上った時に設定を引くためのナレッジだけを持つ。
/// wikiruはNPCと呼ぶが、未実装の生徒も生徒なので、生成物でもコードでもその呼び方はしない。
/// 生徒ではない人物も含むため、スキルの説明ではcharacter、本文では登場人物と呼ぶ。
type Unplayable =
    {
        /// wikiruのページ名。
        Page: string
        /// グローバル版の英語表記から作ったスラッグ。ナレッジのスキル名の元になる。
        /// 生徒と違って作中で呼び名が定まっていない人物もいるため、
        /// 日本語の読みではなくbluearchive.wikiのNPCのカテゴリのページ名に揃える。
        Slug: string
    }

/// プレイアブルではない登場人物のナレッジのスキル名。
/// ページが1つだけの人物として、生徒と同じくcostume-<slug>にする。
let unplayableSkillName (unplayable: Unplayable) : string = $"costume-%s{unplayable.Slug}"

/// wikiruの学校別キャラクター一覧でレアリティがNPCとされている全員。
/// 並びはページ名の五十音順。
/// 実装されて生徒になったら、ここから外してstudentsへ移し、
/// costume-<slug>のディレクトリを生徒の命名で生成し直す。
let unplayables: Unplayable list =
    [ { Page = "アオイ"; Slug = "aoi" }
      { Page = "アキラ"; Slug = "akira" }
      { Page = "アケミ"; Slug = "akemi" }
      { Page = "アザミ"; Slug = "azami" }
      { Page = "アスカ"; Slug = "asuka" }
      { Page = "アミ"; Slug = "ami" }
      { Page = "アヤメ"; Slug = "ayame" }
      { Page = "アユム"; Slug = "ayumu" }
      { Page = "アラタ"; Slug = "arata" }
      { Page = "アロナ"; Slug = "arona" }
      { Page = "カイ"; Slug = "kai" }
      // 5人で1ページなので、個人ではなく戦隊の名前で1つにする。
      { Page = "カイテンジャー"; Slug = "kaitenger" }
      { Page = "カグヤ"; Slug = "kaguya" }
      { Page = "カナエ"; Slug = "kanae" }
      { Page = "カノン"; Slug = "kanon" }
      { Page = "カヤ"; Slug = "kaya" }
      { Page = "カレン"; Slug = "karen" }
      { Page = "クズノハ"; Slug = "kuzunoha" }
      { Page = "コクリコ"; Slug = "kokuriko" }
      { Page = "サナエ"; Slug = "sanae" }
      { Page = "サヨ"; Slug = "sayo" }
      { Page = "サユリ"; Slug = "sayuri" }
      { Page = "シノン"; Slug = "shinon" }
      { Page = "シュロ"; Slug = "shuro" }
      { Page = "ショウコ"; Slug = "shouko" }
      { Page = "スイコ"; Slug = "suiko" }
      { Page = "スオウ"; Slug = "suou" }
      { Page = "スミカ"; Slug = "sumika" }
      { Page = "スモモ"; Slug = "sumomo" }
      { Page = "ソラ"; Slug = "sora" }
      { Page = "ツバサ"; Slug = "tsubasa" }
      { Page = "ナゴミ"; Slug = "nagomi" }
      { Page = "ナツキ"; Slug = "natsuki" }
      { Page = "ナナミ"; Slug = "nanami" }
      { Page = "ニヤニヤ教授"
        Slug = "professor-smug" }
      { Page = "ハイネ"; Slug = "haine" }
      { Page = "ヒロミ"; Slug = "hiromi" }
      { Page = "プラナ"; Slug = "plana" }
      { Page = "マイ"; Slug = "mai" }
      { Page = "マイア"; Slug = "maia" }
      { Page = "マキナ"; Slug = "makina" }
      { Page = "マユミ"; Slug = "mayumi" }
      { Page = "ミスズ"; Slug = "misuzu" }
      { Page = "ミツキ"; Slug = "mitsuki" }
      { Page = "ミナト"; Slug = "minato" }
      { Page = "ミライ"; Slug = "mirai" }
      { Page = "モモカ"; Slug = "momoka" }
      { Page = "ユキノ"; Slug = "yukino" }
      { Page = "ユメ"; Slug = "yume" }
      { Page = "ヨウコ"; Slug = "youko" }
      { Page = "リン"; Slug = "rin" }
      { Page = "連邦生徒会長"
        Slug = "student-council-president" }
      // 会長を自称する別人。bluearchive.wikiには個別のページが無く、
      // 連邦生徒会長のページの立ち絵に添えられた(False)の表記に揃える。
      { Page = "連邦生徒会長（金髪）"
        Slug = "student-council-president-false" } ]

/// 学校別キャラクター一覧のページ名。
/// 生成の対象であり、プレイアブルではない登場人物の漏れを調べる出典でもあるため共有する。
[<Literal>]
let private schoolPage = "学校別"

/// キャラクター一覧のページ名。生徒の漏れを調べる出典。
[<Literal>]
let private characterListPage = "キャラクター一覧"

/// wikiruから取り込む対象。パスはリポジトリのルートからの相対。
let wikiruTargets: Target.WikiruTarget<IRelativeFilePath> list =
    let schoolDirectory = knowledgeSkillDirectory "character-index-by-group"

    [ Target.Appellation(
          "キャラ呼称表",
          knowledgeSkillDirectory "appellation" + Paths.parseRelativeFile "reference.md",
          appellationJson
      )
      Target.School(
          schoolPage,
          schoolDirectory + Paths.parseRelativeFile "reference.md",
          schoolDirectory + Paths.parseRelativeFile "reference.json"
      ) ]
    @ (students
       |> List.map (fun student ->
           Target.StudentSkill(student.Page, studentSkillDirectory student + SkillFile.skill)))
    @ (unplayables
       |> List.map (fun unplayable ->
           Target.UnplayableSkill(
               unplayable.Page,
               knowledgeSkillDirectory (unplayableSkillName unplayable) + SkillFile.skill
           )))

/// テンプレートから本文を生成するrole-playスキル。パスはリポジトリのルートからの相対。
/// 素の衣装の1行からベースの生徒ごとに1つ導出する。
/// 衣装は同じベースの生徒の全ての行で、生徒個別スキルが置いたskill.jsonから読む。
/// 素の衣装を先頭に、衣装違いは衣装のスラッグの順に並べる。
let rolePlaySkills: Target.RolePlaySkill<IRelativeDirectoryPath, IRelativeFilePath> list =
    let skillsDirectory = rolePlayDirectory + Paths.parseRelativeDirectory "skills"

    let skillOf
        (student: Student)
        : Target.RolePlaySkill<IRelativeDirectoryPath, IRelativeFilePath> =
        { Caller = student.Page
          Template = rolePlayDirectory
          Appellation = appellationJson
          Costumes =
            students
            |> List.filter (fun costume -> costume.Base = student.Base)
            |> List.sortBy _.Costume
            |> List.map (fun costume -> studentSkillDirectory costume + SkillFile.skillJson)
          Output = skillsDirectory + Paths.parseRelativeDirectory student.Base }

    students
    |> List.choose (fun student ->
        match student.Costume with
        | None -> Some(skillOf student)
        | Some _ -> None)

/// wikiruの一覧とマニフェストを突き合わせた結果。どれもwikiruのページ名の列。
/// 前の4つはマニフェストを直すべき食い違いで、Upcomingだけは知らせるだけの情報。
type Coverage =
    {
        /// キャラクター一覧にあるのにstudentsに無いページ。足し忘れた生徒と衣装違い。
        MissingStudents: string list
        /// 学校別キャラクター一覧でNPCとされているのにunplayablesに無いページ。
        MissingUnplayables: string list
        /// studentsにあるのにキャラクター一覧に無いページ。改名されたか綴りを間違えている。
        UnknownStudents: string list
        /// unplayablesにあるのに学校別キャラクター一覧でNPCとされていないページ。
        /// 実装されて生徒になったか、改名されたか綴りを間違えている。
        UnknownUnplayables: string list
        /// 学校別キャラクター一覧では生徒とされているのに、キャラクター一覧にもstudentsにも無いページ。
        /// 実装が告知されただけの生徒で、個別ページはプロフィールもボイスも雛形のことが多い。
        /// キャラクター一覧へ載ればMissingStudentsとして現れるため、ここでは漏れとして扱わない。
        Upcoming: string list
    }

/// マニフェストを直すべき食い違いがあるかどうか。
let hasGap (coverage: Coverage) : bool =
    [ coverage.MissingStudents
      coverage.MissingUnplayables
      coverage.UnknownStudents
      coverage.UnknownUnplayables ]
    |> List.exists (List.isEmpty >> not)

/// マニフェストのページ名と、wikiruの一覧から読んだページ名を突き合わせる。
/// 生徒はキャラクター一覧を、プレイアブルではない登場人物は学校別キャラクター一覧を出典にする。
/// 学校別キャラクター一覧は衣装違いを持たず、キャラクター一覧はプレイアブルではない登場人物を持たないため、
/// 片方だけでは全体を確かめられない。
/// 結果の並びは、wikiru側から来るものは一覧の順、マニフェスト側から来るものはマニフェストの順。
/// 取得と切り離してあるので、wikiruへ取りに行かずに検証できる。
let coverageOf
    (studentPages: string list)
    (unplayablePages: string list)
    (characterList: string list)
    (school: School.Entry list)
    : Coverage =
    let isUnplayable (entry: School.Entry) = entry.Rarity = School.unplayableRarity

    // カイテンジャーの5人は同じページを指すため、ページ名にすると重複する。
    let pagesWhere (predicate: School.Entry -> bool) =
        school
        |> List.choose (fun entry ->
            if predicate entry then
                Some(School.entryPage entry)
            else
                None)
        |> List.distinct

    let listed = List.distinct characterList
    let schoolUnplayables = pagesWhere isUnplayable

    let without (known: string list) (pages: string list) =
        let known = Set.ofList known
        pages |> List.filter (fun page -> not (Set.contains page known))

    { MissingStudents = listed |> without studentPages
      MissingUnplayables = schoolUnplayables |> without unplayablePages
      UnknownStudents = studentPages |> without listed
      UnknownUnplayables = unplayablePages |> without schoolUnplayables
      Upcoming = pagesWhere (isUnplayable >> not) |> without (listed @ studentPages) }

/// wikiruの2つの一覧を取得して、マニフェストとの食い違いを調べる。
/// リポジトリのファイルは読まず、何も書き出さない。
let checkCoverage () : Task<Coverage> =
    task {
        let characterList = Wikiru.fetchCharacterListPages characterListPage
        let school = Wikiru.fetchSchoolEntries schoolPage
        let! characterList = characterList
        let! school = school

        return
            coverageOf
                (students |> List.map _.Page)
                (unplayables |> List.map _.Page)
                characterList
                school
    }

/// 同時に進める対象の数。
/// wikiru側の負荷は1台のPCから送る量では誤差だが、
/// 無駄に並べても利益が無いため、常識的な数に収める。
[<Literal>]
let degreeOfParallelism: int = 16

/// 名前付きの処理を同時実行数を絞って並列に走らせ、結果を入力の並びで返す。
/// 失敗した処理があれば新しい処理を始めず、走っている処理を待ってから、
/// 失敗した処理の名前を添えたGenerationFailedを送出する。
/// 複数が失敗した時に報告するのはそのうち1つだけになる。
let runBounded (degree: int) (works: (string * (unit -> Task<'T>)) list) : Task<'T list> =
    task {
        let works = Array.ofList works
        let results = Array.zeroCreate works.Length

        do!
            Parallel.ForEachAsync(
                seq { 0 .. works.Length - 1 },
                ParallelOptions(MaxDegreeOfParallelism = degree),
                fun index _ ->
                    let name, work = works[index]

                    ValueTask(
                        task {
                            try
                                let! result = work ()
                                results[index] <- result
                            with error ->
                                return raise (GenerationFailed(name, error))
                        }
                    )
            )

        return List.ofArray results
    }

/// character.mdが挙げるナレッジのうち実在しなかった名前を、character.mdのパスごとに並べたもの。
exception KnowledgeSkillMissing of failures: (IAbsoluteFilePath * string list) list

/// 生徒個別スキルとプレイアブルではない登場人物のスキルの名前。
/// スキル名は出力先のディレクトリの名前と一致する。
/// ユメを語るホシノのように、生徒がプレイアブルではない登場人物のナレッジを引けるとよい場合があるため、
/// character.mdが挙げてよい名前にはそのスキルも含める。
let costumeSkillNames (targets: Target.WikiruTarget<IRelativeFilePath> list) : Set<string> =
    targets
    |> List.choose (function
        | Target.StudentSkill(_, output)
        | Target.UnplayableSkill(_, output) -> Some output.ParentDirectory.Name
        | _ -> None)
    |> Set.ofList

/// character.mdが挙げるナレッジのうち、
/// 生徒個別スキルやプレイアブルではない登場人物のスキルとして実在しない名前を集める。
/// この名前は生成物へ参照先としてそのまま書き出されるため、
/// 綴りを間違えても生成対象を足し忘れても、生成物の差分だけでは気付けない。
/// 実在するものだけになっていれば空を返す。
let missingKnowledgeSkills
    (known: Set<string>)
    (declared: (IAbsoluteFilePath * string list) list)
    : (IAbsoluteFilePath * string list) list =
    declared
    |> List.choose (fun (path, knowledge) ->
        match
            RolePlay.studentKnowledgeNames knowledge
            |> List.filter (fun name -> not (Set.contains name known))
        with
        | [] -> None
        | missing -> Some(path, missing))

/// role-playスキルのcharacter.mdが挙げるナレッジが、
/// 全て実在する生徒個別スキルかプレイアブルではない登場人物のスキルかを確かめる。
/// 実在しない名前があればKnowledgeSkillMissingを送出する。
/// wikiruTargetsとrolePlaySkillsの両方を知っているのはここだけなので、この検査もここが持つ。
///
/// character.mdが無い場合やフロントマターが壊れている場合は、
/// 書き出しの中で起きた時と同じく、対象の名前を添えたGenerationFailedを送出する。
let private checkKnowledgeSkills (root: IAbsoluteDirectoryPath) : Task<unit> =
    task {
        let! declared =
            rolePlaySkills
            |> List.map (fun skill ->
                task {
                    let path = root + skill.Output + SkillFile.character

                    try
                        let! content = File.ReadAllTextAsync path.PathExport
                        return path, (Frontmatter.parse path content).Knowledge
                    with error ->
                        return raise (GenerationFailed(Target.rolePlayName skill, error))
                })
            |> Task.WhenAll

        match missingKnowledgeSkills (costumeSkillNames wikiruTargets) (List.ofArray declared) with
        | [] -> ()
        | failures -> return raise (KnowledgeSkillMissing failures)
    }

/// role-playスキルのSKILL.mdを全て並列に書き出し、書いたパスを返す。整形は掛けない。
/// 失敗した時の扱いはrunBoundedのとおり。
let writeRolePlaySkills (root: IAbsoluteDirectoryPath) : Task<IAbsoluteFilePath list> =
    task {
        // ナレッジの検査が効くのはこの一括の経路だけで、roleplay skillの単体の生成は素通りする。
        // 掛ける場所を増やしても、Manifestへ足す前のスキルはrolePlaySkillsに載っておらず検査の対象にならない。
        // どちらにせよManifestへ足した後の一括更新で落ちるので、ここ1箇所に留める。
        do! checkKnowledgeSkills root

        let! paths =
            rolePlaySkills
            |> List.map (fun skill ->
                Target.rolePlayName skill,
                (fun () -> Target.writeRolePlay (Target.resolveRolePlay root skill)))
            |> runBounded degreeOfParallelism

        return List.concat paths
    }

/// role-playスキルを全て生成し直してから、まとめてnix fmtを掛ける。
/// wikiruへはアクセスしないため、テンプレートの変更の反映と生成物の検査に使う。
let createRolePlaySkills (root: IAbsoluteDirectoryPath) : Task<unit> =
    task {
        let! paths = writeRolePlaySkills root
        do! Fmt.formatFiles paths
    }

/// wikiruの対象を全て並列に取得して書き出し、
/// 続けてrole-playスキルを生成し直してから、まとめてnix fmtを1回だけ掛ける。
/// 失敗した時の扱いはrunBoundedのとおりで、整形もrole-playスキルの生成もしない。
/// role-playスキルは呼称表と生徒個別スキルが書いた型のJSONを読むため、
/// それらが古いままかもしれない時には生成し直さない。
let createAll (root: IAbsoluteDirectoryPath) : Task<unit> =
    task {
        // ナレッジの検査はwikiruへアクセスせず手元のファイルだけで結果が決まるので、
        // 取得より先に掛ける。
        // 後段のwriteRolePlaySkillsでも走るが、そこまで進むと綴りの間違い1つで全ページの取得を待たされる上に、
        // 書き出したwikiruの生成物が整形されないままディスクへ残る。
        do! checkKnowledgeSkills root

        let! wikiruPaths =
            wikiruTargets
            |> List.map (fun target ->
                Target.wikiruName target,
                (fun () -> Target.writeWikiru (Target.resolveWikiru root target)))
            |> runBounded degreeOfParallelism

        let! rolePlayPaths = writeRolePlaySkills root
        do! Fmt.formatFiles (List.concat wikiruPaths @ rolePlayPaths)
    }
