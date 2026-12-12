module BluePrompt.Test.ProgramSpec

open System
open System.IO
open Argu
open Singulink.IO
open Xunit
open BluePrompt
open BluePrompt.Test.TestPaths

/// サブコマンドの階層を束ねる一番上のパーサ。
let private rootParser =
    ArgumentParser.Create<Program.RootCommand.Args>(programName = "blue-prompt")

/// 末端のサブコマンドの、コマンド名とそこへ辿り着く引数の組。
/// 判別共用体で宣言した順に並べる。
/// ヘルプの並びもケースの並びから決まるため、並び順の期待もこの表が持つ。
let private commands: (string * string list) list =
    [ "wikiru refresh", [ "wikiru"; "refresh"; "--page"; "ページ" ]
      "wikiru all", [ "wikiru"; "all"; "--root"; "." ]
      "wikiru appellation",
      [ "wikiru"
        "appellation"
        "--page"
        "キャラ呼称表"
        "--markdown-output"
        "reference.md"
        "--json-output"
        "reference.json" ]
      "wikiru knowledge", [ "wikiru"; "knowledge"; "--page"; "ページ"; "--output"; "out.md" ]
      "wikiru school",
      [ "wikiru"
        "school"
        "--page"
        "学校別"
        "--markdown-output"
        "reference.md"
        "--json-output"
        "reference.json" ]
      "wikiru student-skill", [ "wikiru"; "student-skill"; "--page"; "ページ"; "--output"; "SKILL.md" ]
      "wikiru unplayable-skill",
      [ "wikiru"; "unplayable-skill"; "--page"; "ページ"; "--output"; "SKILL.md" ]
      "wikiru check-manifest", [ "wikiru"; "check-manifest" ]
      "wikiru article", [ "wikiru"; "article"; "--page"; "ページ"; "--output"; "out.json" ]
      "wikiru costume", [ "wikiru"; "costume"; "--page"; "ページ"; "--output"; "out.json" ]
      "danbooru refresh", [ "danbooru"; "refresh"; "--name"; "yuuka-track" ]
      "appearance survey", [ "appearance"; "survey"; "--threshold"; "0.4"; "--top"; "10" ]
      "appearance generate", [ "appearance"; "generate"; "--root"; "."; "--threshold"; "0.4" ]
      "roleplay all", [ "roleplay"; "all"; "--root"; "." ]
      "roleplay skill",
      [ "roleplay"
        "skill"
        "--character"
        "ユウカ"
        "--template"
        "plugins/role-play"
        "--appellation"
        "reference.json"
        "--costume"
        "costume-yuuka/skill.json"
        "--output"
        "plugins/role-play/skills/yuuka" ]
      "open-webui knowledge",
      [ "open-webui"; "knowledge"; "--skill"; "skills/yuuka"; "--output"; "out" ]
      "open-webui model",
      [ "open-webui"; "model"; "--skill"; "skills/yuuka"; "--output"; "out.json" ]
      "open-webui sync",
      [ "open-webui"
        "sync"
        "--model"
        "models"
        "--base-url"
        "http://localhost:8080" ] ]

/// パースの結果を、表のコマンド名と突き合わせられる文字列にする。
/// 同じ型の引数を取るケースが横に並ぶため、
/// 取り違えても型では気付けないのをここで名前へ落として固定する。
let private parsedName (argv: string list) : string =
    match (rootParser.ParseCommandLine(Array.ofList argv)).GetSubCommand() with
    | Program.RootCommand.Wikiru sub ->
        match sub.GetSubCommand() with
        | Program.WikiruCommand.Refresh _ -> "wikiru refresh"
        | Program.WikiruCommand.All _ -> "wikiru all"
        | Program.WikiruCommand.Appellation _ -> "wikiru appellation"
        | Program.WikiruCommand.Knowledge _ -> "wikiru knowledge"
        | Program.WikiruCommand.School _ -> "wikiru school"
        | Program.WikiruCommand.Student_Skill _ -> "wikiru student-skill"
        | Program.WikiruCommand.Unplayable_Skill _ -> "wikiru unplayable-skill"
        | Program.WikiruCommand.Check_Manifest -> "wikiru check-manifest"
        | Program.WikiruCommand.Article _ -> "wikiru article"
        | Program.WikiruCommand.Costume _ -> "wikiru costume"
    | Program.RootCommand.Danbooru sub ->
        match sub.GetSubCommand() with
        | Program.DanbooruCommand.Refresh _ -> "danbooru refresh"
    | Program.RootCommand.Appearance sub ->
        match sub.GetSubCommand() with
        | Program.AppearanceCommand.Survey _ -> "appearance survey"
        | Program.AppearanceCommand.Generate _ -> "appearance generate"
    | Program.RootCommand.Roleplay sub ->
        match sub.GetSubCommand() with
        | Program.RolePlayCommand.All _ -> "roleplay all"
        | Program.RolePlayCommand.Skill _ -> "roleplay skill"
    | Program.RootCommand.Open_Webui sub ->
        match sub.GetSubCommand() with
        | Program.OpenWebuiCommand.Knowledge _ -> "open-webui knowledge"
        | Program.OpenWebuiCommand.Model _ -> "open-webui model"
        | Program.OpenWebuiCommand.Sync _ -> "open-webui sync"

/// コマンドライン引数を渡してmainを呼び、終了コードを返す。
let private run (argv: string list) : int = Program.main (Array.ofList argv)

[<Fact>]
let ``コマンド名は判別共用体のケースへ対応する`` () =
    Assert.Equal<string list>(List.map fst commands, commands |> List.map (snd >> parsedName))

[<Fact>]
let ``展開した使い方には全ての末端のサブコマンドが宣言順で並ぶ`` () =
    let usage = Program.expandedUsage rootParser |> String.concat "\n"

    // ケースを足してもヘルプへ出ていなければ、ここで引けない。
    // 引数を取らないコマンドは自分の使い方を持たず、グループの一覧の1行にしかならないため、
    // 使い方の見出しで探すこの検査からは外して、名前が出ていることだけを見る。
    let positions =
        commands
        |> List.choose (fun (name, argv) ->
            if 2 < argv.Length then
                Some(usage.IndexOf($"blue-prompt %s{name}", StringComparison.Ordinal))
            else
                None)

    Assert.DoesNotContain(-1, positions)
    // 宣言順に並んでいることを、出現位置が単調増加することで確かめる。
    Assert.Equal<int list>(List.sort positions, positions)
    Assert.Contains("check-manifest", usage)

/// コマンドライン引数と終了コード。使い方の確認は0で、使い方の誤りは1になる。
let private exitCodes: (string list * int) list =
    [ // 引数なしでは使い方を表示する。
      [], 0
      [ "--help" ], 0
      // 引数が2つあるので手前の全展開では拾われず、ArguのHelpTextの分岐を通る。
      [ "wikiru"; "--help" ], 0
      [ "unknown-subcommand" ], 1
      [ "wikiru"; "unknown-subcommand" ], 1
      // 必須の引数が足りない。
      [ "open-webui"; "sync" ], 1
      // オプション名のタイポが黙って無視されて同期処理へ進んでしまわない。
      [ "open-webui"
        "sync"
        "--model"
        "/tmp/models"
        "--base-url"
        "http://localhost:8080"
        "--unknown" ],
      1
      // 末尾の空白はSingulinkが既定で拒否する名前で、パスの解決で失敗する。
      // 解決の例外を素通りさせると、スタックトレースを出して落ちる。
      [ "wikiru"; "knowledge"; "--page"; "ページ"; "--output"; "out.md " ], 1 ]

[<Fact>]
let ``使い方の確認は0を使い方の誤りは1を返す`` () =
    Assert.Equal<(string list * int) list>(
        exitCodes,
        exitCodes |> List.map (fun (argv, _) -> argv, run argv)
    )

[<Fact>]
let ``マニフェストの食い違いは種類ごとの見出しの下へ並び空の種類は出ない`` () =
    Assert.Equal<string list>(
        [ "キャラクター一覧にあるがstudentsに無いページ:"
          "- アズサ（レーシング）"
          "- ラナ"
          "unplayablesにあるが学校別キャラクター一覧でNPCではないページ:"
          "- ラナ" ],
        Program.coverageReport
            { MissingStudents = [ "アズサ（レーシング）"; "ラナ" ]
              MissingUnplayables = []
              UnknownStudents = []
              UnknownUnplayables = [ "ラナ" ]
              Upcoming = [] }
    )

/// actionの間に標準エラーへ書かれた文字を、actionの結果と組にして返す。
let private captureError (action: unit -> 'T) : 'T * string =
    use captured = new StringWriter()
    let original = Console.Error
    Console.SetError captured

    try
        let result = action ()
        result, captured.ToString()
    finally
        Console.SetError original

/// 変換できる最小のスキルのSKILL.md。
let private skillMd (name: string) : string =
    $"---\nname: %s{name}\ndescription: 説明\n---\n\n本文\n"

[<Fact>]
let ``同期の失敗は理由だけを表示して非0を返す`` () =
    // 定義のファイルを欠いたコレクションのディレクトリで、生成物の読み込みを失敗させる。
    // 起動待ちより前に落ちるので、インスタンスが無くてもこの分岐を通せる。
    use directory =
        new TemporaryDirectory([ "models/placeholder.txt", ""; "knowledge/broken/files/a.md", "" ])

    let code, message =
        captureError (fun () ->
            run
                [ "open-webui"
                  "sync"
                  "--model"
                  (directory.Directory "models").PathExport
                  "--base-url"
                  "http://localhost:8080"
                  "--knowledge"
                  (directory.Directory "knowledge").PathExport ])

    Assert.Equal(1, code)
    Assert.Contains("knowledge.jsonがありません", message)

[<Fact>]
let ``実在しないナレッジを挙げたcharacter.mdは名前を並べて非0を返す`` () =
    // 例外の既定のメッセージには実在しない名前が乗らないため、
    // ハンドラを外すとスタックトレースだけが出て止まった理由が消える。
    use root =
        new TemporaryDirectory(
            Manifest.rolePlaySkills
            |> List.map (fun skill ->
                (skill.Output + SkillFile.character).PathDisplay,
                "---\nname: skill\ndescription: 説明\nknowledge: costume-nobody\n---\n\n本文\n")
        )

    let code, message =
        captureError (fun () -> run [ "roleplay"; "all"; "--root"; root.Path.PathExport ])

    Assert.Equal(1, code)
    Assert.Contains(SkillFile.character.Name, message)
    Assert.Contains("costume-nobody", message)

[<Fact>]
let ``character.mdを読めない対象は呼び名と理由を表示して非0を返す`` () =
    // 読み込みの例外をそのまま通すと、未処理の例外としてスタックトレースが出て落ちる。
    use root = new TemporaryDirectory([])

    let code, message =
        captureError (fun () -> run [ "roleplay"; "all"; "--root"; root.Path.PathExport ])

    Assert.Equal(1, code)
    // 最初の対象で止まり、その呼び名と読めなかったファイルが理由に残る。
    Assert.Contains($"%s{(List.head Manifest.rolePlaySkills).Caller}: ", message)
    Assert.Contains(SkillFile.character.Name, message)

[<Fact>]
let ``スキルと出力先の組は渡した順に対応する`` () =
    let pairs =
        Program.skillOutputs
            Paths.resolveFile
            (ArgumentParser.Create<Program.SkillOutput.Args>().Parse
                [| "--skill"
                   "skills/yuuka"
                   "--output"
                   "yuuka.json"
                   "--skill"
                   "skills/noa"
                   "--output"
                   "noa.json" |])

    // 相対パスはカレントディレクトリを基準に解決される。
    let current = DirectoryPath.GetCurrent()

    Assert.Equal<(IAbsoluteDirectoryPath * IAbsoluteFilePath) list>(
        [ current + Paths.parseRelativeDirectory "skills/yuuka",
          current + Paths.parseRelativeFile "yuuka.json"
          current + Paths.parseRelativeDirectory "skills/noa",
          current + Paths.parseRelativeFile "noa.json" ],
        pairs
    )

/// yuukaとnoaの2つのスキルを置いた一時ディレクトリ。
let private twoSkills () : TemporaryDirectory =
    new TemporaryDirectory(
        [ "skills/yuuka/SKILL.md", skillMd "yuuka"
          "skills/noa/SKILL.md", skillMd "noa" ]
    )

/// 2つのスキルを、それぞれの名前の出力先と組にして変換するコマンドライン引数。
let private convertBoth (kind: string) (root: TemporaryDirectory) : string list =
    [ "open-webui"; kind ]
    @ ([ "yuuka"; "noa" ]
       |> List.collect (fun name ->
           [ "--skill"
             (root.Directory $"skills/%s{name}").PathExport
             "--output"
             (root.File $"out/%s{name}").PathExport ]))

[<Fact>]
let ``スキルと出力先の数が揃わないopen-webui modelは何も書き出さずに非0を返す`` () =
    // 黙って短い方に合わせると、出力されないスキルがあってもビルドが通ってしまう。
    // スキルは実在させて、変換の失敗ではなく数の検査で止まったことを確かめる。
    use root = twoSkills ()
    let argv = convertBoth "model" root

    // 末尾の出力先を1つ落として、数を揃えなくする。
    Assert.Equal(1, run (List.take (argv.Length - 2) argv))
    // 数の検査が書き出しより後ろにあると、1組目だけが書き出されて残る。
    Assert.False (root.File "out/yuuka").Exists

[<Fact>]
let ``open-webui modelは1回の起動で渡した組を対応する出力先へ書き出す`` () =
    use root = twoSkills ()

    Assert.Equal(0, run (convertBoth "model" root))

    // 出力があるだけでなく、それぞれの出力先に組にしたスキルの中身が入っている。
    Assert.Equal<string list>(
        [ "yuuka"; "noa" ],
        [ "yuuka"; "noa" ]
        |> List.map (fun name ->
            (OpenWebui.ofJson
                (root.File $"out/%s{name}")
                (File.ReadAllText (root.File $"out/%s{name}").PathExport))
                .Id)
    )

[<Fact>]
let ``open-webui knowledgeは1回の起動で渡した組を対応する出力先へ書き出す`` () =
    use root = twoSkills ()

    Assert.Equal(0, run (convertBoth "knowledge" root))

    let written (name: string) : string * bool =
        let directory = root.Directory $"out/%s{name}"

        (OpenWebuiKnowledge.ofJson (
            File.ReadAllText (directory + OpenWebuiKnowledge.formFile).PathExport
        ))
            .Name,
        (directory + OpenWebuiKnowledge.filesDirectory).Exists

    Assert.Equal<(string * bool) list>(
        [ "yuuka", true; "noa", true ],
        List.map written [ "yuuka"; "noa" ]
    )

[<Fact>]
let ``コマンドライン引数から接続情報を組み立てられる`` () =
    let options =
        Program.syncOptions (
            ArgumentParser.Create<Program.Sync.Args>().Parse
                [| "--model"
                   "/tmp/models"
                   "--base-url"
                   "http://localhost:8080/"
                   "--base-model-id"
                   "qwen3:32b"
                   "--api-key-file"
                   "/run/credentials/api-key"
                   "--knowledge"
                   "/tmp/knowledge"
                   "--rag-template-file"
                   "/tmp/rag-template.txt" |]
        )

    let expected: OpenWebuiSync.Options =
        { ModelsDirectory = Paths.resolveDirectory "/tmp/models"
          // 末尾スラッシュの正規化はOpenWebuiSync側の責務なので、ここでは素通しする。
          Url = "http://localhost:8080/"
          BaseModelId = Some "qwen3:32b"
          ApiKeyFile = Some(Paths.resolveFile "/run/credentials/api-key")
          KnowledgeDirectory = Some(Paths.resolveDirectory "/tmp/knowledge")
          RagTemplateFile = Some(Paths.resolveFile "/tmp/rag-template.txt") }

    Assert.Equal(expected, options)
