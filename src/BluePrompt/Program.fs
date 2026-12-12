module BluePrompt.Program

open System.Threading.Tasks
open Argu
open Singulink.IO

// サブコマンドは外部システムとの接点で階層へ分ける。
// wikiruから取り込むものはwikiru、
// 外部と話さずリポジトリ内で完結するものはroleplay、
// Open WebUI向けの生成と同期はopen-webuiにぶら下がる。
// 並び順はこの取り込みから送り出しへの流れの順で、
// 各グループの中は辞書順、生成物を作らない確認用だけを末尾へ置く。
// 判別共用体のケースの並びがそのままヘルプの並びになるため、順序の定義はここだけにある。
// ヘルプはArguが各ケースのUsageから組み立てるので、
// サブコマンドを足す時もケースを足すだけで、手書きの使い方の文字列は持たない。
//
// 引数は位置引数を使わず全て名前付きのオプションにする。
// 必須のものはExactlyOnceで縛り、渡し忘れも重複もArguに弾かせる。
// 繰り返して受け取る引数だけはMandatoryにして、渡し忘れだけをArguに弾かせる。
// 複数の引数が組になるといったArguでは縛れない約束は、取り出す所で自分で確かめる。
//
// パスの引数はArguが文字列としてしか受け取れないため、判別共用体のフィールドはstringのままにする。
// 取り出す所でPostProcessResultを通してカレントディレクトリを基準に絶対パスへ解決し、
// その先へは文字列のパスを流さない。
// 読めないパスはPostProcessResultが使い方の誤りとして報告する。
//
// 同じケース名が複数の階層に現れるため、判別共用体は1つずつモジュールへ入れる。
// F#は後から宣言したケースが前のものを隠すので、
// モジュールで名前空間を分けないと`Knowledge`のような名前が意図しない型へ解決される。
// RequireQualifiedAccessでも隠れなくなるが、
// FCSのSimplifyNamesがこの属性を見ておらず、
// 省略するとコンパイルが通らない修飾まで冗長と報告するためリントが通らない。
//
// 引数の判別共用体は、IONIDE-012の指摘に従ってなるべく構造体にする。
// ただし複数のケースを持つ構造体の判別共用体は、ケースの間でフィールド名が重複できない。
// Arguはフィールド名を`--output <path>`のようにヘルプの値の名前として出すため、
// 重複を避けて名前を変えるとヘルプの表記が崩れる。
// 同じ名前を複数のケースで使う型は構造体にせず、指摘を無視する。

/// マニフェストの対象をまとめて扱うコマンドの引数。
/// マニフェストの対象はリポジトリのルートからの相対パスなので、その基準だけを取る。
module Root =
    [<Struct>]
    type Args =
        | [<ExactlyOnce>] Root of directory: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Root _ -> "マニフェストの相対パスの基準にするリポジトリのルート。"

/// スナップショットを更新するコマンドの引数。
/// ページ名を渡さなければマニフェストが読む全てのページを取り直し、
/// 渡せばそのページだけを取り直す。
module Refresh =
    [<Struct>]
    type Args =
        | Page of name: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Page _ -> "取り直すwikiruのページ名。繰り返せる。省略するとマニフェストが読む全てのページを取り直す。"

/// danbooruのスナップショットを更新するコマンドの引数。
/// 名前を渡さなければマニフェストの全ての生徒と衣装を取り直し、
/// 渡せばその対象だけを取り直す。
module DanbooruRefresh =
    [<Struct>]
    type Args =
        | Name of name: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Name _ ->
                    "取り直す対象の名前。生徒のスラッグか、衣装のスラッグを`-`で繋いだもの(yuuka、yuuka-track)。"
                    + "繰り返せる。省略すると全ての生徒と衣装を取り直す。"

/// 見た目の読み取りを集計するコマンドの引数。
module AppearanceSurveyArgs =
    [<Struct>]
    type Args =
        | [<Unique>] Threshold of frequency: float
        | [<Unique>] Top of count: int

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Threshold _ -> "読むタグの頻度の下限。0から1。省略すると0.4。"
                | Top _ -> "読めなかったタグと決められなかったタグを、上から何件出すか。省略すると100。"

/// 見た目のソースを生成するコマンドの引数。
module AppearanceGenerateArgs =
    // fsharpanalyzer: ignore-line-next IONIDE-012
    type Args =
        | [<ExactlyOnce>] Root of directory: string
        | [<Unique>] Threshold of frequency: float

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Root _ -> "生成物のプロジェクトの場所の基準にするリポジトリのルート。"
                | Threshold _ -> "読むタグの頻度の下限。0から1。省略すると0.4。"

/// wikiruのページ名と単一の出力先だけを取るコマンドの引数。
module PageOutput =
    [<Struct>]
    type Args =
        | [<ExactlyOnce>] Page of name: string
        | [<ExactlyOnce>] Output of path: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Page _ -> "読むwikiruのページ名。"
                | Output _ -> "書き出すファイルのパス。"

/// キャラ呼称表や学校別一覧のように、
/// 構造化したテーブルから参照用と機械読み出し用の2つを書き出すコマンドの引数。
module MarkdownJsonOutput =
    // fsharpanalyzer: ignore-line-next IONIDE-012
    type Args =
        | [<ExactlyOnce>] Page of name: string
        | [<ExactlyOnce>] Markdown_Output of path: string
        | [<ExactlyOnce>] Json_Output of path: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Page _ -> "読むwikiruのページ名。"
                | Markdown_Output _ -> "LLM参照用のreference.mdの出力パス。"
                | Json_Output _ -> "機械読み出し用のJSONの出力パス。"

/// スキルのディレクトリを読んで出力先へ書き出すコマンドの引数。
///
/// スキルと出力先の組は繰り返して渡せる。
/// 1件の変換は数ミリ秒で終わるのに、起動のたびにランタイムの立ち上げとJITで0.2秒ほど掛かるため、
/// 全スキル分を生成するビルドがスキルごとに起動し直すと、スキルの数に比例して遅くなる。
/// 1回の起動でまとめて変換できるように、組を何度でも受け取る。
module SkillOutput =
    [<Struct>]
    type Args =
        | [<Mandatory>] Skill of directory: string
        | [<Mandatory>] Output of path: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Skill _ -> "変換元のスキルのディレクトリ。--outputと組にして繰り返せる。"
                | Output _ -> "書き出す先のパス。渡した順に--skillと対応する。"

module RolePlaySkill =
    // fsharpanalyzer: ignore-line-next IONIDE-012
    type Args =
        | [<ExactlyOnce>] Character of name: string
        | [<ExactlyOnce>] Template of directory: string
        | [<ExactlyOnce>] Appellation of path: string
        | [<Mandatory>] Costume of path: string
        | [<ExactlyOnce>] Output of directory: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Character _ -> "演じる生徒の呼び名。"
                | Template _ -> "SKILL.template.mdを置いたディレクトリ。"
                | Appellation _ -> "生成済みの呼称表のreference.jsonのパス。"
                | Costume _ -> "衣装ごとの、生徒個別スキルが置いたskill.jsonのパス。並べた順が本文の衣装の順になる。"
                | Output _ -> "SKILL.mdを書き出すスキルのディレクトリ。"

module Sync =
    // fsharpanalyzer: ignore-line-next IONIDE-012
    type Args =
        | [<ExactlyOnce>] Model of directory: string
        | [<ExactlyOnce>] Base_Url of url: string
        | [<Unique>] Base_Model_Id of id: string
        | [<Unique>] Api_Key_File of path: string
        | [<Unique>] Knowledge of directory: string
        | [<Unique>] Rag_Template_File of path: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Model _ -> "open-webui modelが生成したModelFormのJSON群のディレクトリ。"
                | Base_Url _ -> "同期先のOpen WebUIのベースURL。"
                | Base_Model_Id _ -> "生成したModelの土台にするモデルのid。"
                | Api_Key_File _ -> "APIキーを書いたファイルのパス。省略すると認証を無効にしたインスタンスとして扱う。"
                | Knowledge _ -> "open-webui knowledgeの生成物のディレクトリ。与えるとKnowledgeも同期して紐付ける。"
                | Rag_Template_File _ -> "同期するRAGプロンプトテンプレートのファイル。"

// CliPrefixを型へ適用するとArguが用意するヘルプのフラグからも接頭辞が落ちるため、
// サブコマンドの階層でも`--help`が通るように明示する。
module WikiruCommand =
    [<CliPrefix(CliPrefix.None); HelpFlags("--help", "-h", "help")>]
    type Args =
        | Refresh of ParseResults<Refresh.Args>
        | All of ParseResults<Root.Args>
        | Appellation of ParseResults<MarkdownJsonOutput.Args>
        | Knowledge of ParseResults<PageOutput.Args>
        | School of ParseResults<MarkdownJsonOutput.Args>
        | Student_Skill of ParseResults<PageOutput.Args>
        | Unplayable_Skill of ParseResults<PageOutput.Args>
        // 引数を取らないため、明示しないとサブコマンドではなくスイッチとして扱われる。
        | [<SubCommand>] Check_Manifest
        | Article of ParseResults<PageOutput.Args>
        | Costume of ParseResults<PageOutput.Args>

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Refresh _ ->
                    "wikiruからページを取り直してスナップショットを更新する。"
                    + "wikiruへ取りに行くのはこのコマンドだけで、他のコマンドはスナップショットだけを読む。"
                | All _ -> "マニフェストの対象をスナップショットから並列に書き出し、role-playスキルも生成し直してから、まとめてnix fmtを掛ける。"
                | Appellation _ -> "キャラ呼称表を構造化し、参照用のreference.mdと機械読み出し用のJSONを書き出す。"
                | Knowledge _ -> "記事をMarkdown化してナレッジファイルとして書き出す。"
                | School _ -> "学校別キャラクター一覧を構造化し、学校ごとの一覧のreference.mdと機械読み出し用のJSONを書き出す。"
                | Student_Skill _ ->
                    "生徒個別ページから事実セクションを抜き出し、スキル定義ごとSKILL.mdとして書き出す。"
                    + "role-playスキルが読む型のskill.jsonも同じディレクトリへ書き出す。"
                | Unplayable_Skill _ -> "プレイアブルではない登場人物のページから事実セクションを抜き出し、スキル定義ごとSKILL.mdとして書き出す。"
                | Check_Manifest -> "wikiruのキャラクター一覧と学校別キャラクター一覧をマニフェストと突き合わせ、漏れているページを表示する。"
                | Article _ -> "記事を読んだ構造をMarkdownにせずJSONのまま書き出す。読み方の確認用。"
                | Costume _ -> "生徒個別ページを専用の型として読んだ構造をJSONのまま書き出す。読み方の確認用。"

module RolePlayCommand =
    [<CliPrefix(CliPrefix.None); HelpFlags("--help", "-h", "help")>]
    type Args =
        | All of ParseResults<Root.Args>
        | Skill of ParseResults<RolePlaySkill.Args>

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | All _ -> "マニフェストのrole-playスキルを全て生成し直してから、まとめてnix fmtを掛ける。"
                | Skill _ -> "テンプレートへcharacter.mdと衣装ごとの参照データと呼称表を流し込んでSKILL.mdを書き出す。"

module OpenWebuiCommand =
    [<CliPrefix(CliPrefix.None); HelpFlags("--help", "-h", "help")>]
    type Args =
        | Knowledge of ParseResults<SkillOutput.Args>
        | Model of ParseResults<SkillOutput.Args>
        | Sync of ParseResults<Sync.Args>

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Knowledge _ -> "SKILL.mdとリンクされた参照ファイルを見出しの単位へ分割してKnowledgeの定義を書き出す。"
                | Model _ -> "SKILL.mdの本文をシステムプロンプトへ焼き込んだModelFormのJSONを書き出す。"
                | Sync _ -> "生成したModelとKnowledgeをインスタンスへ同期する。差分が無ければ書き込まない。"

module DanbooruCommand =
    [<CliPrefix(CliPrefix.None); HelpFlags("--help", "-h", "help")>]
    type Args =
        | Refresh of ParseResults<DanbooruRefresh.Args>

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Refresh _ ->
                    "danbooruから生徒と衣装ごとの関連タグを取り直してスナップショットを更新する。"
                    + "認証情報を環境変数から読む。danbooruへ取りに行くのはこのコマンドだけ。"

module AppearanceCommand =
    [<CliPrefix(CliPrefix.None); HelpFlags("--help", "-h", "help")>]
    type Args =
        | Survey of ParseResults<AppearanceSurveyArgs.Args>
        | Generate of ParseResults<AppearanceGenerateArgs.Args>

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Generate _ ->
                    "danbooruのスナップショットを全て見た目として読み、" + "1つの姿につき1つのF#のソースとして、生成物のプロジェクトへ書き出す。"
                | Survey _ ->
                    "danbooruのスナップショットを全て見た目として読み、" + "枠へ入れたタグと、読めなかったタグと、枠を決められなかったタグを集計する。"

module RootCommand =
    [<CliPrefix(CliPrefix.None); HelpFlags("--help", "-h", "help")>]
    type Args =
        | Wikiru of ParseResults<WikiruCommand.Args>
        | Danbooru of ParseResults<DanbooruCommand.Args>
        | Appearance of ParseResults<AppearanceCommand.Args>
        | Roleplay of ParseResults<RolePlayCommand.Args>
        | Open_Webui of ParseResults<OpenWebuiCommand.Args>

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Wikiru _ -> "wikiruのページのスナップショットを更新し、そこから生成物を書き出す。"
                | Danbooru _ -> "danbooruから見た目のタグのスナップショットを更新する。"
                | Appearance _ -> "danbooruのスナップショットを見た目として読む。"
                | Roleplay _ -> "リポジトリ内の生成物だけでrole-playスキルの本文を組み立てる。"
                | Open_Webui _ -> "Open WebUI向けの定義を生成してインスタンスへ同期する。"

/// サブコマンドの階層を全て展開した使い方。
/// この規模なら階層を辿らせるより、どんなコマンドがあるのか一度に見せるほうが分かりやすい。
let rec expandedUsage (parser: ArgumentParser) : string seq =
    seq {
        yield parser.PrintUsage()
        yield! parser.GetSubCommandParsers() |> Seq.collect expandedUsage
    }

/// 書き出しを待って終了コードにする。
let private run (work: Task<unit>) : int =
    work.GetAwaiter().GetResult()
    0

/// マニフェストとwikiruの一覧の食い違いを種類ごとに並べる。空の種類は出さない。
/// 直すべき食い違いと、知らせるだけの実装前の生徒は、読み分けられるように見出しを分ける。
let coverageReport (coverage: Manifest.Coverage) : string list =
    [ "キャラクター一覧にあるがstudentsに無いページ", coverage.MissingStudents
      "学校別キャラクター一覧でNPCだがunplayablesに無いページ", coverage.MissingUnplayables
      "studentsにあるがキャラクター一覧に無いページ", coverage.UnknownStudents
      "unplayablesにあるが学校別キャラクター一覧でNPCではないページ", coverage.UnknownUnplayables
      "参考: 学校別キャラクター一覧にだけある実装前の生徒のページ", coverage.Upcoming ]
    |> List.collect (fun (title, pages) ->
        match pages with
        | [] -> []
        | pages -> $"%s{title}:" :: List.map (fun page -> $"- %s{page}") pages)

/// マニフェストの漏れを調べて表示し、直すべき食い違いがあれば非0にする。
/// 求めた通りの結果なので、食い違いも標準出力へ出す。
let private runCheckManifest () : int =
    let coverage = (Manifest.checkCoverage ()).GetAwaiter().GetResult()

    for line in coverageReport coverage do
        printfn $"%s{line}"

    if Manifest.hasGap coverage then
        1
    else
        stdout.WriteLine "マニフェストに漏れはありません"
        0

/// マニフェストの相対パスの基準にするリポジトリのルートを取り出す。
let private root (sub: ParseResults<Root.Args>) : IAbsoluteDirectoryPath =
    sub.PostProcessResult(Root.Root, Paths.resolveDirectory)

let private runWikiru (args: ParseResults<WikiruCommand.Args>) : int =
    /// wikiruのページ名と出力先だけを取るコマンドの共通の取り出し。
    let pageOutput (sub: ParseResults<PageOutput.Args>) =
        sub.GetResult PageOutput.Page, sub.PostProcessResult(PageOutput.Output, Paths.resolveFile)

    /// wikiruのページ名とMarkdownとJSONの出力先を取るコマンドの共通の取り出し。
    let markdownJsonOutput (sub: ParseResults<MarkdownJsonOutput.Args>) =
        sub.GetResult MarkdownJsonOutput.Page,
        sub.PostProcessResult(MarkdownJsonOutput.Markdown_Output, Paths.resolveFile),
        sub.PostProcessResult(MarkdownJsonOutput.Json_Output, Paths.resolveFile)

    /// 引数から組み立てた生成対象を書き出して整形する。
    let create (target: Target.WikiruTarget<IAbsoluteFilePath>) = run (Target.createWikiru target)

    match args.GetSubCommand() with
    | WikiruCommand.Refresh sub ->
        match sub.GetResults Refresh.Page with
        | [] -> run (Manifest.refreshSnapshot ())
        | pages -> run (Wikiru.refreshPages pages)
    | WikiruCommand.All sub -> run (Manifest.createAll (root sub))
    | WikiruCommand.Appellation sub -> create (Target.Appellation(markdownJsonOutput sub))
    | WikiruCommand.Knowledge sub -> create (Target.Knowledge(pageOutput sub))
    | WikiruCommand.School sub -> create (Target.School(markdownJsonOutput sub))
    | WikiruCommand.Student_Skill sub -> create (Target.StudentSkill(pageOutput sub))
    | WikiruCommand.Unplayable_Skill sub -> create (Target.UnplayableSkill(pageOutput sub))
    | WikiruCommand.Check_Manifest -> runCheckManifest ()
    | WikiruCommand.Article sub -> run (pageOutput sub ||> Wikiru.writeArticleJson)
    | WikiruCommand.Costume sub -> run (pageOutput sub ||> Wikiru.writeCostumeJson)

/// danbooruから関連タグを取り直して、進み具合と、投稿が1件も無かった対象を表示する。
/// 投稿が1件も無い対象は、マニフェストのスラッグから導いたタグの名前がdanbooruと食い違っている。
/// 取得そのものは成功しているが、直すべき対応の漏れなので非0にする。
let private runDanbooruRefresh (sub: ParseResults<DanbooruRefresh.Args>) : int =
    let all = AppearanceTarget.targets Manifest.students

    let targets =
        match sub.GetResults DanbooruRefresh.Name with
        | [] -> all
        | names ->
            names
            |> List.map (fun name ->
                match all |> List.tryFind (fun target -> target.Name = name) with
                | Some target -> target
                | None -> sub.Raise $"%s{name}という名前の対象はマニフェストにありません。")

    use client =
        Danbooru.connect Danbooru.production (Danbooru.credentialFromEnvironment ())

    let progress (target: DanbooruSnapshot.Target) (snapshot: DanbooruSnapshot.Snapshot) : unit =
        printfn $"%s{target.Name}: %d{snapshot.Result.PostCount}件 %s{target.Query}"

    let results =
        (DanbooruSnapshot.refresh client (DanbooruSnapshot.defaultDirectory ()) progress targets)
            .GetAwaiter()
            .GetResult()

    match results |> List.filter (fun (_, snapshot) -> snapshot.Result.PostCount = 0) with
    | [] -> 0
    | empties ->
        stderr.WriteLine "投稿が1件も無い対象があります。タグの名前の対応を直してください:"

        for target, _ in empties do
            eprintfn $"- %s{target.Name}: %s{target.Query}"

        1

let private runDanbooru (args: ParseResults<DanbooruCommand.Args>) : int =
    match args.GetSubCommand() with
    | DanbooruCommand.Refresh sub -> runDanbooruRefresh sub

/// 読むタグの頻度の下限の既定値。
/// タグで拾い切れない特徴は、後で立ち絵を画像として読んで補うので、
/// 取りこぼしを減らすよりも、一緒に描かれる他の生徒の特徴のような誤った値を拾わない方へ寄せる。
[<Literal>]
let private defaultThreshold = 0.4

/// 集計で出すタグの件数の既定値。
[<Literal>]
let private defaultTop = 100

/// リポジトリのルートから見た、生成した見た目のソースを置くプロジェクトのディレクトリ。
let private generatedAppearanceDirectory =
    Paths.parseRelativeDirectory "src/BluePrompt.Appearance.Generated"

let private runAppearance (args: ParseResults<AppearanceCommand.Args>) : int =
    match args.GetSubCommand() with
    | AppearanceCommand.Generate sub ->
        let threshold =
            sub.GetResult(AppearanceGenerateArgs.Threshold, defaultValue = defaultThreshold)

        let directory =
            sub.PostProcessResult(AppearanceGenerateArgs.Root, Paths.resolveDirectory)
            + generatedAppearanceDirectory

        let written =
            (task {
                let! readings =
                    AppearanceSurvey.readAll
                        (DanbooruSnapshot.defaultDirectory ())
                        threshold
                        (AppearanceTarget.targets Manifest.students)

                let! written =
                    readings
                    |> List.map (fun (target, reading) -> target, reading.Appearance)
                    |> AppearanceSource.writeAll directory

                // 他の生成物と同じく、書き出した直後に整形を済ませて、生成のコマンドだけで内容を確定させる。
                do! Fmt.formatFiles written.Files
                return written
            })
                .GetAwaiter()
                .GetResult()

        printfn $"閾値: %.2f{threshold}"
        printfn $"書き出した見た目: %d{written.Files.Length}件 %s{directory.PathDisplay}"

        for file in written.Removed do
            printfn $"対象に無くなったので消した見た目: %s{file.PathDisplay}"

        0
    | AppearanceCommand.Survey sub ->
        let threshold =
            sub.GetResult(AppearanceSurveyArgs.Threshold, defaultValue = defaultThreshold)

        let top = sub.GetResult(AppearanceSurveyArgs.Top, defaultValue = defaultTop)

        let readings =
            (AppearanceSurvey.readAll
                (DanbooruSnapshot.defaultDirectory ())
                threshold
                (AppearanceTarget.targets Manifest.students))
                .GetAwaiter()
                .GetResult()

        printfn $"閾値: %.2f{threshold}"

        for line in AppearanceSurvey.report top readings do
            stdout.WriteLine line

        0

let private runRolePlay (args: ParseResults<RolePlayCommand.Args>) : int =
    match args.GetSubCommand() with
    | RolePlayCommand.All sub -> run (Manifest.createRolePlaySkills (root sub))
    | RolePlayCommand.Skill sub ->
        run (
            Target.createRolePlay
                { Caller = sub.GetResult RolePlaySkill.Character
                  Template = sub.PostProcessResult(RolePlaySkill.Template, Paths.resolveDirectory)
                  Appellation = sub.PostProcessResult(RolePlaySkill.Appellation, Paths.resolveFile)
                  Costumes = sub.PostProcessResults(RolePlaySkill.Costume, Paths.resolveFile)
                  Output = sub.PostProcessResult(RolePlaySkill.Output, Paths.resolveDirectory) }
        )

/// 同期先への接続情報を引数から組み立てる。
let syncOptions (args: ParseResults<Sync.Args>) : OpenWebuiSync.Options =
    { ModelsDirectory = args.PostProcessResult(Sync.Model, Paths.resolveDirectory)
      Url = args.GetResult Sync.Base_Url
      BaseModelId = args.TryGetResult Sync.Base_Model_Id
      ApiKeyFile = args.TryPostProcessResult(Sync.Api_Key_File, Paths.resolveFile)
      KnowledgeDirectory = args.TryPostProcessResult(Sync.Knowledge, Paths.resolveDirectory)
      RagTemplateFile = args.TryPostProcessResult(Sync.Rag_Template_File, Paths.resolveFile) }

/// スキルと出力先を、渡された順に対応させた組にする。
/// 出力先はModelではファイル、Knowledgeではディレクトリなので、解決のしかたを受け取る。
/// 数が揃っていないとどれとどれが組なのかが決まらないので、使い方の誤りとして止める。
let skillOutputs
    (resolveOutput: string -> 'Output)
    (args: ParseResults<SkillOutput.Args>)
    : (IAbsoluteDirectoryPath * 'Output) list =
    let skills = args.PostProcessResults(SkillOutput.Skill, Paths.resolveDirectory)
    let outputs = args.PostProcessResults(SkillOutput.Output, resolveOutput)

    if List.length skills = List.length outputs then
        List.zip skills outputs
    else
        args.Raise
            $"--skillが%d{List.length skills}個で--outputが%d{List.length outputs}個なので、組になっていません。"

let private runOpenWebui (args: ParseResults<OpenWebuiCommand.Args>) : int =
    /// 組を渡された順に1つずつ書き出す。
    /// 何も書き出さないうちに使い方の誤りで止まれるように、組は書き出しを始める前に揃える。
    let writeEach
        (resolveOutput: string -> 'Output)
        (write: IAbsoluteDirectoryPath -> 'Output -> Task<unit>)
        (sub: ParseResults<SkillOutput.Args>)
        =
        let pairs = skillOutputs resolveOutput sub

        run (
            task {
                for skill, output in pairs do
                    do! write skill output
            }
        )

    match args.GetSubCommand() with
    | OpenWebuiCommand.Knowledge sub ->
        writeEach Paths.resolveDirectory OpenWebuiKnowledge.writeKnowledge sub
    | OpenWebuiCommand.Model sub -> writeEach Paths.resolveFile OpenWebui.writeModel sub
    | OpenWebuiCommand.Sync sub -> run (OpenWebuiSync.sync (syncOptions sub))

[<EntryPoint>]
let main argv =
    // 既定のExceptionExiterのまま例外で受けて、終了コードを自分で決める。
    // ProcessExiterはその場でプロセスを終わらせるため、テストからmainを呼べなくなる。
    let parser = ArgumentParser.Create<RootCommand.Args>(programName = "blue-prompt")

    // 使い方の確認はエラーではないので標準出力へ出す。
    // ヘルプのフラグはArguが持つものをそのまま使い、ここでは並べ直さない。
    let printExpandedUsage () =
        printfn $"""%s{expandedUsage parser |> String.concat "\n"}"""
        0

    /// 理由と次にすることをメッセージに載せた例外を、スタックトレースではなくメッセージだけで報告する。
    let reportMessage (error: exn) =
        eprintfn $"%s{error.Message}"
        1

    try
        match argv with
        | [||] -> printExpandedUsage ()
        | [| flag |] when List.contains flag parser.HelpFlags -> printExpandedUsage ()
        | _ ->
            match (parser.ParseCommandLine argv).GetSubCommand() with
            | RootCommand.Wikiru args -> runWikiru args
            | RootCommand.Danbooru args -> runDanbooru args
            | RootCommand.Appearance args -> runAppearance args
            | RootCommand.Roleplay args -> runRolePlay args
            | RootCommand.Open_Webui args -> runOpenWebui args
    with
    | :? ArguParseException as e ->
        // ヘルプの要求は求めた通りの結果なので、標準出力へ出して正常終了にする。
        if e.ErrorCode = ErrorCode.HelpText then
            printfn $"%s{e.Message}"
            0
        else
            eprintfn $"%s{e.Message}"
            1
    // SyncErrorで止めた同期の失敗は、スタックトレースではなく理由だけを表示する。
    | OpenWebuiSync.SyncError message ->
        eprintfn $"%s{message}"
        1
    // スナップショットの取得と読み出しの失敗は、どのページなのかと次にすることが理由に載っている。
    | Page.FetchError _ as e -> reportMessage e
    | Page.SnapshotNotFound _ as e -> reportMessage e
    | Page.SnapshotDirectoryUnexpected _ as e -> reportMessage e
    | Page.SnapshotIndexUnreadable _ as e -> reportMessage e
    | Page.SnapshotPageMissing _ as e -> reportMessage e
    | Page.SnapshotBroken _ as e -> reportMessage e
    // danbooruの認証情報と取得とスナップショットの失敗も、理由と次にすることがメッセージに載っている。
    | Danbooru.CredentialNotFound _ as e -> reportMessage e
    | Danbooru.UserIdMalformed _ as e -> reportMessage e
    | Danbooru.RequestError _ as e -> reportMessage e
    | DanbooruSnapshot.SnapshotNotFound _ as e -> reportMessage e
    | AppearanceSource.ModuleNameConflict _ as e -> reportMessage e
    // 一括更新の失敗は、どの対象で落ちたのかを理由に添えて表示する。
    | Manifest.GenerationFailed(name, error) ->
        eprintfn $"%s{name}: %s{error.Message}"
        1
    // 節を1つも読み取れなかった時も、どのページなのかを表示する。
    // 単体の生成ではこの経路しか無く、一括更新でも既定のメッセージにはページ名が乗らない。
    | Wikiru.StudentSectionNotFound pageName ->
        eprintfn $"%s{pageName}: ナレッジとして残す節が1つもありません"
        1
    // 説明に載せる姓を作れなかった時も、同じ理由でどのページなのかを表示する。
    | Wikiru.StudentFullNameNotFound pageName ->
        eprintfn $"%s{pageName}: プロフィールにフルネームがありません"
        1
    | Wikiru.StudentFullNameMismatch(pageName, fullName) ->
        eprintfn $"%s{pageName}: フルネーム「%s{fullName}」がページ名と名前で繋がりません"
        1
    // ナレッジの検査の失敗も、どのcharacter.mdのどの名前が実在しないのかを並べて表示する。
    // 例外の既定のメッセージにはこれが乗らないため、ここで出さないと止まった理由が消える。
    | Manifest.KnowledgeSkillMissing failures ->
        for path, names in failures do
            eprintfn $"""%s{path.PathDisplay}: 実在しないナレッジのスキル: %s{String.concat ", " names}"""

        1
