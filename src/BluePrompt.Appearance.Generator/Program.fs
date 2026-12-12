/// 見た目の生成器のコマンド。
/// danbooruから関連タグのスナップショットを取り、見た目として読んで、F#のソースとして書き出す。
///
/// 引数の決まりは本体(BluePrompt)のコマンドと同じ。
/// 位置引数を使わず全て名前付きのオプションにして、
/// 同じケース名が複数の型に現れるので、判別共用体は1つずつモジュールへ入れる。
module BluePrompt.Appearance.Generator.Program

open Argu
open BluePrompt

/// danbooruのスナップショットを更新するコマンドの引数。
/// 名前を渡さなければ全ての生徒と衣装を取り直し、渡せばその対象だけを取り直す。
module Refresh =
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
module Survey =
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
module Generate =
    // fsharpanalyzer: ignore-line-next IONIDE-012
    type Args =
        | [<ExactlyOnce>] Root of directory: string
        | [<Unique>] Threshold of frequency: float

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Root _ -> "生成物のプロジェクトの場所の基準にするリポジトリのルート。"
                | Threshold _ -> "読むタグの頻度の下限。0から1。省略すると0.4。"

/// 立ち絵を取得するコマンドの引数。
/// 名前を渡さなければ全ての生徒と衣装の立ち絵を取り、渡せばその対象だけを取る。
module PortraitArgs =
    // fsharpanalyzer: ignore-line-next IONIDE-012
    type Args =
        | [<ExactlyOnce>] Root of directory: string
        | Name of name: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Root _ -> "生徒個別スキルのskill.jsonの場所の基準にするリポジトリのルート。"
                | Name _ ->
                    "立ち絵を取る対象の名前。生徒のスラッグか、衣装のスラッグを`-`で繋いだもの(yuuka、yuuka-track)。"
                    + "繰り返せる。省略すると全ての生徒と衣装の立ち絵を取る。"

/// モデルに見た目を文章で書かせるコマンドの引数。
/// 名前を渡さなければ全ての生徒と衣装を回し、渡せばその対象だけを回す。
module DescribeArgs =
    // fsharpanalyzer: ignore-line-next IONIDE-012
    type Args =
        | [<ExactlyOnce>] Root of directory: string
        | [<ExactlyOnce>] Model of name: string
        | Name of name: string
        | [<Unique>] Base_Url of url: string

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Root _ -> "指示のファイルの場所の基準にするリポジトリのルート。"
                | Model _ -> "書かせるOllamaのモデルの名前。画像を読めるモデルを渡す。"
                | Name _ ->
                    "書かせる対象の名前。生徒のスラッグか、衣装のスラッグを`-`で繋いだもの(yuuka、yuuka-track)。"
                    + "繰り返せる。省略すると全ての生徒と衣装を回す。"
                | Base_Url _ -> "OllamaのベースURL。省略するとhttp://localhost:11434。"

// CliPrefixを型へ適用するとArguが用意するヘルプのフラグからも接頭辞が落ちるため、
// サブコマンドの階層でも`--help`が通るように明示する。
// 並びは、取り込みから書き出しへの流れの順で、生成物を作らない確認用を末尾へ置く。
module RootCommand =
    [<CliPrefix(CliPrefix.None); HelpFlags("--help", "-h", "help")>]
    type Args =
        | Refresh of ParseResults<Refresh.Args>
        | Generate of ParseResults<Generate.Args>
        | Portrait of ParseResults<PortraitArgs.Args>
        | Describe of ParseResults<DescribeArgs.Args>
        | Survey of ParseResults<Survey.Args>

        interface IArgParserTemplate with
            member this.Usage =
                match this with
                | Refresh _ ->
                    "danbooruから生徒と衣装ごとの関連タグを取り直してスナップショットを更新する。"
                    + "認証情報を環境変数から読む。danbooruへ取りに行くのはこのコマンドだけ。"
                | Generate _ ->
                    "danbooruのスナップショットを全て見た目として読み、"
                    + "1つの姿につき1つのF#のソースと、名前から見た目を引く索引を、生成物のプロジェクトへ書き出す。"
                | Portrait _ ->
                    "生徒個別スキルのskill.jsonが持つURLから立ち絵とちびキャラを取って、"
                    + "見た目ごとの作業ディレクトリへ置く。"
                    + "取得済みの画像は取り直さない。"
                | Describe _ ->
                    "立ち絵をOllamaのモデルへ見せて、見えているものを文章で書かせる。"
                    + "出力は見た目ごとの作業ディレクトリへ、モデルごとに別のファイルとして置く。"
                    + "今の入力から作った出力が既にある見た目は書かせない。"
                | Survey _ ->
                    "danbooruのスナップショットを全て見た目として読み、" + "枠へ入れたタグと、読めなかったタグと、枠を決められなかったタグを集計する。"

/// サブコマンドの階層を全て展開した使い方。
let rec expandedUsage (parser: ArgumentParser) : string seq =
    seq {
        yield parser.PrintUsage()
        yield! parser.GetSubCommandParsers() |> Seq.collect expandedUsage
    }

/// danbooruから関連タグを取り直して、進み具合と、投稿が1件も無かった対象を表示する。
/// 投稿が1件も無い対象は、生徒の一覧のスラッグから導いたタグの名前がdanbooruと食い違っている。
/// 取得そのものは成功しているが、直すべき対応の漏れなので非0にする。
let private runRefresh (sub: ParseResults<Refresh.Args>) : int =
    let all = Target.targets Roster.students

    let targets =
        match sub.GetResults Refresh.Name with
        | [] -> all
        | names ->
            names
            |> List.map (fun name ->
                match all |> List.tryFind (fun target -> target.Name = name) with
                | Some target -> target
                | None -> sub.Raise $"%s{name}という名前の対象は生徒の一覧にありません。")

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

/// 読むタグの頻度の下限の既定値。
/// タグで拾い切れない特徴は、後で立ち絵を画像として読んで補うので、
/// 取りこぼしを減らすよりも、一緒に描かれる他の生徒の特徴のような誤った値を拾わない方へ寄せる。
[<Literal>]
let private defaultThreshold = 0.4

/// 集計で出すタグの件数の既定値。
[<Literal>]
let private defaultTop = 100

/// リポジトリのルートから見た、生成した見た目のソースを置くプロジェクトのディレクトリ。
let private generatedDirectory =
    Paths.parseRelativeDirectory "src/BluePrompt.Appearance.Generated"

let private runGenerate (sub: ParseResults<Generate.Args>) : int =
    let threshold = sub.GetResult(Generate.Threshold, defaultValue = defaultThreshold)

    let directory =
        sub.PostProcessResult(Generate.Root, Paths.resolveDirectory)
        + generatedDirectory

    let written =
        (task {
            let! readings =
                Survey.readAll
                    (DanbooruSnapshot.defaultDirectory ())
                    threshold
                    (Target.targets Roster.students)

            let! written =
                readings
                |> List.map (fun (target, reading) -> target, reading.Appearance)
                |> Source.writeAll directory

            // 他の生成物と同じく、書き出した直後に整形を済ませて、生成のコマンドだけで内容を確定させる。
            do! Fmt.formatFiles written.Files
            return written
        })
            .GetAwaiter()
            .GetResult()

    printfn $"閾値: %.2f{threshold}"
    printfn $"書き出したソース: %d{written.Files.Length}件 %s{directory.PathDisplay}"

    for file in written.Removed do
        printfn $"対象に無くなったので消した見た目: %s{file.PathDisplay}"

    0

/// 立ち絵とちびキャラを取って、進み具合と、取った件数と飛ばした件数を表示する。
let private runPortrait (sub: ParseResults<PortraitArgs.Args>) : int =
    let all =
        Portrait.targets
            (sub.PostProcessResult(PortraitArgs.Root, Paths.resolveDirectory))
            Roster.students

    let targets =
        match sub.GetResults PortraitArgs.Name with
        | [] -> all
        | names ->
            names
            |> List.map (fun name ->
                match all |> List.tryFind (fun target -> target.Name = name) with
                | Some target -> target
                | None -> sub.Raise $"%s{name}という名前の対象は生徒の一覧にありません。")

    let directory = Portrait.defaultDirectory ()

    // 取ったものだけを1件ずつ表示する。全件を取り直さずに実行した時に、件数分の行が流れるため。
    let progress (target: Portrait.Target) (outcomes: Portrait.Outcomes) : unit =
        if outcomes.Portrait = Portrait.Fetched then
            printfn $"%s{target.Name}: 立ち絵を取得"

        if outcomes.Chibi = Portrait.Fetched then
            printfn $"%s{target.Name}: ちびキャラを取得"

    use http = new System.Net.Http.HttpClient()

    let results =
        (Portrait.refresh http directory progress targets).GetAwaiter().GetResult()

    /// 画像の種類ごとの集計の1行。
    let summary (label: string) (select: Portrait.Outcomes -> Portrait.Outcome) : string =
        let count (outcome: Portrait.Outcome) : int =
            results
            |> List.filter (fun (_, outcomes) -> select outcomes = outcome)
            |> List.length

        $"%s{label}: %d{results.Length}件中取得%d{count Portrait.Fetched}件、"
        + $"取得済み%d{count Portrait.Skipped}件、無し%d{count Portrait.Absent}件"

    stdout.WriteLine(summary "立ち絵" _.Portrait)
    stdout.WriteLine(summary "ちびキャラ" _.Chibi)
    printfn $"置き場所: %s{directory.PathDisplay}"

    // ちびキャラを持たない衣装は、取り直しても変わらないので、名前を挙げて知らせるだけにする。
    for target, outcomes in results do
        if outcomes.Chibi = Portrait.Absent then
            printfn $"ちびキャラの無い対象: %s{target.Name}"

    0

/// リポジトリのルートから見た、立ち絵を見て書く時の指示のファイル。
let private describePrompt = Paths.parseRelativeFile "prompt/appearance/describe.md"

/// モデルに見た目を文章で書かせて、進み具合と、書かせた件数と飛ばした件数を表示する。
let private runDescribe (sub: ParseResults<DescribeArgs.Args>) : int =
    let root = sub.PostProcessResult(DescribeArgs.Root, Paths.resolveDirectory)
    let model = sub.GetResult DescribeArgs.Model

    let baseUri =
        sub.TryPostProcessResult(DescribeArgs.Base_Url, System.Uri)
        |> Option.defaultValue Ollama.defaultBaseUri

    let all = Roster.students |> List.map Roster.slug

    let names =
        match sub.GetResults DescribeArgs.Name with
        | [] -> all
        | names ->
            names
            |> List.map (fun name ->
                if List.contains name all then
                    name
                else
                    sub.Raise $"%s{name}という名前の対象は生徒の一覧にありません。")

    let directory = Portrait.defaultDirectory ()

    let progress (name: string) (outcome: Describe.Outcome) : unit =
        match outcome with
        | Describe.Described -> printfn $"%s{name}: 記述"
        | Describe.Skipped -> ()
        | Describe.Failed reason -> eprintfn $"%s{name}: 失敗 %s{reason}"

    use http = Ollama.connect ()

    let results =
        (task {
            let! prompt = System.IO.File.ReadAllTextAsync (root + describePrompt).PathExport

            return!
                Describe.describe
                    (Ollama.describeImage http baseUri model)
                    model
                    prompt
                    directory
                    progress
                    names
        })
            .GetAwaiter()
            .GetResult()

    /// 結果がその種類だった対象の数。
    let count (isKind: Describe.Outcome -> bool) : int =
        results |> List.filter (snd >> isKind) |> List.length

    let described = count ((=) Describe.Described)
    let skipped = count ((=) Describe.Skipped)
    let failed = results.Length - described - skipped

    printfn $"%s{model}: %d{results.Length}件中記述%d{described}件、記述済み%d{skipped}件、失敗%d{failed}件"

    printfn $"置き場所: %s{directory.PathDisplay}"
    // 書けなかった見た目が残っている時は非0にする。もう一度実行すれば、残りだけが試される。
    if failed = 0 then 0 else 1

let private runSurvey (sub: ParseResults<Survey.Args>) : int =
    let threshold = sub.GetResult(Survey.Threshold, defaultValue = defaultThreshold)
    let top = sub.GetResult(Survey.Top, defaultValue = defaultTop)

    let readings =
        (Survey.readAll
            (DanbooruSnapshot.defaultDirectory ())
            threshold
            (Target.targets Roster.students))
            .GetAwaiter()
            .GetResult()

    printfn $"閾値: %.2f{threshold}"

    for line in Survey.report top readings do
        stdout.WriteLine line

    0

[<EntryPoint>]
let main argv =
    // 既定のExceptionExiterのまま例外で受けて、終了コードを自分で決める。
    // ProcessExiterはその場でプロセスを終わらせるため、テストからmainを呼べなくなる。
    let parser =
        ArgumentParser.Create<RootCommand.Args>(programName = "blue-prompt-appearance")

    // 使い方の確認はエラーではないので標準出力へ出す。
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
            | RootCommand.Refresh args -> runRefresh args
            | RootCommand.Generate args -> runGenerate args
            | RootCommand.Portrait args -> runPortrait args
            | RootCommand.Describe args -> runDescribe args
            | RootCommand.Survey args -> runSurvey args
    with
    | :? ArguParseException as e ->
        // ヘルプの要求は求めた通りの結果なので、標準出力へ出して正常終了にする。
        if e.ErrorCode = ErrorCode.HelpText then
            printfn $"%s{e.Message}"
            0
        else
            eprintfn $"%s{e.Message}"
            1
    // danbooruの認証情報と取得とスナップショットの失敗は、理由と次にすることがメッセージに載っている。
    | Danbooru.CredentialNotFound _ as e -> reportMessage e
    | Danbooru.UserIdMalformed _ as e -> reportMessage e
    | Danbooru.RequestError _ as e -> reportMessage e
    | DanbooruSnapshot.SnapshotNotFound _ as e -> reportMessage e
    | Source.ModuleNameConflict _ as e -> reportMessage e
    // 立ち絵の取得の失敗も、どの対象の何が無いのかがメッセージに載っている。
    | Portrait.SkillJsonNotFound _ as e -> reportMessage e
    | Portrait.PortraitNotFound _ as e -> reportMessage e
    | Portrait.PortraitFormatUnsupported _ as e -> reportMessage e
    | Portrait.RequestError _ as e -> reportMessage e
    // モデルに書かせる時の失敗も、足りないものと次にすることがメッセージに載っている。
    | Describe.PortraitMissing _ as e -> reportMessage e
    | Ollama.RequestError _ as e -> reportMessage e
    | Ollama.EmptyResponse _ as e -> reportMessage e
    | Ollama.TruncatedResponse _ as e -> reportMessage e
