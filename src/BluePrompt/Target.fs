/// 生成対象の型と、対象ごとの書き出しと整形。
/// 個別コマンドと一括更新のマニフェストが同じ型で対象を表し、
/// 種別と引数の対応と種別ごとの振り分けをここ1箇所に置く。
///
/// ファイルを書き出すだけの関数はwrite、書き出してnix fmtまで掛ける関数はcreateと名付ける。
/// generateは値を作る語でIOを含む関数には合わないため、書き出す関数の名前には使わない。
module BluePrompt.Target

open System.Threading.Tasks
open Singulink.IO

/// wikiruから取り込む対象。wikiruの個別コマンドの種別と1対1に対応する。
/// 確認用のarticleとcostumeは生成物を作らないため含めない。
///
/// 出力先のファイルのパスの種類を型引数に取る。
/// マニフェストはリポジトリのルートからの相対パスで書き、
/// 書き出すのはルートを足した絶対パスになってからなので、
/// ルートを足し忘れた対象を書き出しへ渡すとコンパイルが止まる。
type WikiruTarget<'File> =
    | Appellation of page: string * markdownOutput: 'File * jsonOutput: 'File
    | Knowledge of page: string * output: 'File
    | School of page: string * markdownOutput: 'File * jsonOutput: 'File
    /// supplementは手で書き足す補足のsupplement.mdのパス。
    /// 生成の入力は配布するplugins/ではなくinput/に置くので、出力先とは別に受け取る。
    /// ファイルが無ければ補足無しとして扱い、Noneなら探しもしない。
    | StudentSkill of page: string * output: 'File * supplement: 'File option
    | UnplayableSkill of page: string * output: 'File * supplement: 'File option

/// テンプレートから本文を生成するrole-playスキル。
/// パスの種類を型引数に取る理由はWikiruTargetと同じ。
type RolePlaySkill<'Directory, 'File> =
    {
        Caller: string
        /// SKILL.template.mdを置いたディレクトリ。
        Template: 'Directory
        /// character.mdとquote/とappearance/を置いた、生徒ごとの生成の入力のディレクトリ。
        /// 配布するplugins/から入力を外すため、書き出し先のOutputとは別のディレクトリになる。
        Input: 'Directory
        /// 呼称表のreference.jsonのパス。
        Appellation: 'File
        /// 衣装ごとの、生徒個別スキルが置いたskill.jsonのパス。並びが本文の衣装の並びになる。
        Costumes: 'File list
        /// SKILL.mdを書き出すスキルのディレクトリ。
        Output: 'Directory
    }

/// 失敗の報告に使う対象の表示名。取得元のページ名で見分ける。
let wikiruName (target: WikiruTarget<'File>) : string =
    match target with
    | Appellation(page = page)
    | Knowledge(page = page)
    | School(page = page)
    | StudentSkill(page = page)
    | UnplayableSkill(page = page) -> page

/// 失敗の報告に使う対象の表示名。演じる生徒の呼び名で見分ける。
let rolePlayName (skill: RolePlaySkill<'Directory, 'File>) : string = skill.Caller

/// 対象のパスをルートからの相対として解決する。
/// マニフェストはリポジトリのルートからの相対パスで対象を書くため、
/// 実行時に指定されたルートと結合してから書き出す。
let resolveWikiru
    (root: IAbsoluteDirectoryPath)
    (target: WikiruTarget<IRelativeFilePath>)
    : WikiruTarget<IAbsoluteFilePath> =
    let resolve (path: IRelativeFilePath) = root + path

    match target with
    | Appellation(page, markdownOutput, jsonOutput) ->
        Appellation(page, resolve markdownOutput, resolve jsonOutput)
    | Knowledge(page, output) -> Knowledge(page, resolve output)
    | School(page, markdownOutput, jsonOutput) ->
        School(page, resolve markdownOutput, resolve jsonOutput)
    | StudentSkill(page, output, supplement) ->
        StudentSkill(page, resolve output, Option.map resolve supplement)
    | UnplayableSkill(page, output, supplement) ->
        UnplayableSkill(page, resolve output, Option.map resolve supplement)

/// スキルのパスをルートからの相対として解決する。挙動はresolveWikiruと同じ。
let resolveRolePlay
    (root: IAbsoluteDirectoryPath)
    (skill: RolePlaySkill<IRelativeDirectoryPath, IRelativeFilePath>)
    : RolePlaySkill<IAbsoluteDirectoryPath, IAbsoluteFilePath> =
    { Caller = skill.Caller
      Template = root + skill.Template
      Input = root + skill.Input
      Appellation = root + skill.Appellation
      Costumes = skill.Costumes |> List.map (fun path -> root + path)
      Output = root + skill.Output }

/// writeWikiruがスナップショットから読むwikiruのページ名。
/// スナップショットへ取り込むページはここから導出するので、
/// writeWikiruが読むページを増やした時は、ここにも同じページを挙げる。
/// 挙げ忘れると、取り直した直後の生成がSnapshotPageMissingで止まる。
let wikiruPages (target: WikiruTarget<'File>) : string list =
    match target with
    | Appellation(page = page)
    | Knowledge(page = page)
    | School(page = page)
    | StudentSkill(page = page)
    | UnplayableSkill(page = page) -> [ page ]

/// 対象をwikiruのスナップショットから読んで書き出し、書いたパスを返す。整形は掛けない。
/// 読むページはwikiruPagesと揃える。
let writeWikiru (target: WikiruTarget<IAbsoluteFilePath>) : Task<IAbsoluteFilePath list> =
    match target with
    | Appellation(page, markdownOutput, jsonOutput) ->
        Wikiru.writeAppellation page markdownOutput jsonOutput
    | Knowledge(page, output) -> Wikiru.writeKnowledge page output
    | School(page, markdownOutput, jsonOutput) -> Wikiru.writeSchool page markdownOutput jsonOutput
    | StudentSkill(page, output, supplement) -> Wikiru.writeStudentSkill page supplement output
    | UnplayableSkill(page, output, supplement) ->
        Wikiru.writeUnplayableSkill page supplement output

/// スキルの本文を併置された生成物から書き出し、書いたパスを返す。整形は掛けない。
let writeRolePlay
    (skill: RolePlaySkill<IAbsoluteDirectoryPath, IAbsoluteFilePath>)
    : Task<IAbsoluteFilePath list> =
    RolePlay.writeSkill
        skill.Caller
        skill.Template
        skill.Input
        skill.Appellation
        skill.Costumes
        RolePlay.generatedAppearances
        skill.Output

/// 書き出した直後にnix fmtを掛けて、生成コマンドだけで内容が確定するようにする。
/// nixの起動とtreefmtの評価が所要時間の支配項なので、
/// 複数のファイルを書き出す対象も1回の起動でまとめて整形する。
let private writeThenFormat (write: Task<IAbsoluteFilePath list>) : Task<unit> =
    task {
        let! paths = write
        do! Fmt.formatFiles paths
    }

/// 対象を書き出してnix fmtまで掛ける。wikiruの個別コマンドの入口。
let createWikiru (target: WikiruTarget<IAbsoluteFilePath>) : Task<unit> =
    writeThenFormat (writeWikiru target)

/// スキルの本文を書き出してnix fmtまで掛ける。roleplay skillコマンドの入口。
let createRolePlay (skill: RolePlaySkill<IAbsoluteDirectoryPath, IAbsoluteFilePath>) : Task<unit> =
    writeThenFormat (writeRolePlay skill)
