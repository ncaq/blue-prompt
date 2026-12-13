/// スキルのディレクトリと、その生成の入力のディレクトリで名前が決まっているファイルと、その形式の誤りの報告。
/// 同じ名前を複数のモジュールが必要とするため、ここを唯一の出どころにする。
/// どれもディレクトリへ足して使う相対パスとして持つ。
///
/// SKILL.mdとskill.jsonはplugins/のスキルのディレクトリに置く。
/// 手で書く生成の入力は、Claudeのプロジェクトへplugins/を読み込ませても混ざらないように、
/// plugins/の階層を写したinput/の側に置く。
///
/// Nixで組み立てる配布物から除く名前の一覧はflake.nixのnonSkillNamesが別に持っている。
/// Nixへ定数を渡す手段が無いので重複は仕組み上残る。
/// どちらかの名前を変える時はもう片方も直す。
module BluePrompt.SkillFile

open Singulink.IO

/// スキルのファイルが想定した形式ではなかった時の対象パスと理由。
/// フロントマターの欠けや壊れた参照のように、生成を黙って続けてはいけない誤りに使う。
exception SkillFormatError of path: IAbsoluteFilePath * message: string

/// スキル本体。Claude CodeとOpenCodeが読み、Open WebUIのModelのシステムプロンプトにもなる。
let skill: IRelativeFilePath = Paths.parseRelativeFile "SKILL.md"

/// 生徒に固有の手書きの部分を書くファイル。
/// 本文を生成するための入力で、フロントマターと本文を持つ。
let character: IRelativeFilePath = Paths.parseRelativeFile "character.md"

/// 生徒個別スキルとプレイアブルではない登場人物のスキルへ、手で書き足す補足。
/// wikiruのページからは作れない別名と使う時の注意を書く、生成の入力で、置かなくてもよい。
let supplement: IRelativeFilePath = Paths.parseRelativeFile "supplement.md"

/// 代表的な発言を1つ1つのMarkdownとして置くディレクトリ。
/// 本文を生成するための入力で、生徒ごとに0個以上を手で書く。
let quote: IRelativeDirectoryPath = Paths.parseRelativeDirectory "quote"

/// 衣装ごとの見た目の文章を、1つ1つのMarkdownとして置くディレクトリ。
/// ファイルの名前は対象の名前(Roster.slug)で、素の衣装は`yuuka.md`、衣装違いは`yuuka-track.md`になる。
/// 立ち絵などの資料を突き合わせて手で書く、本文を生成するための入力で、まだ書いていない衣装には無い。
let appearance: IRelativeDirectoryPath = Paths.parseRelativeDirectory "appearance"

/// 生徒個別スキルのディレクトリに置く、読んだページの型(Costume)のJSON。
/// 同じ1回の取得からSKILL.mdと並べて書く、SKILL.mdのJSON版にあたる。
/// role-playスキルの本文を、wikiruへアクセスせずに型から組み立てるための入力で、
/// Markdownへ書き出した後の文字列を読み直さずに済むようにする。
let skillJson: IRelativeFilePath = Paths.parseRelativeFile "skill.json"

/// スキル本体の骨格になる、全生徒で共通のテンプレート。
/// 生成の入力なので、input/のプラグインのディレクトリに置く。
let skillTemplate: IRelativeFilePath = Paths.parseRelativeFile "SKILL.template.md"
