module BluePrompt.Test.ProgramSpec

open System
open System.IO
open Argu
open Xunit
open BluePrompt

/// 末端のサブコマンドの、コマンド名とそこへ辿り着く引数の組。
/// 判別共用体で宣言した順に並べる。
/// ヘルプの並びもケースの並びから決まるため、並び順の期待もこの表が持つ。
let private commands =
    [ "wikiru all", [| "wikiru"; "all"; "--root"; "." |]
      "wikiru appellation",
      [| "wikiru"
         "appellation"
         "--page"
         "キャラ呼称表"
         "--markdown-output"
         "reference.md"
         "--json-output"
         "appellation.json" |]
      "wikiru knowledge", [| "wikiru"; "knowledge"; "--page"; "ページ"; "--output"; "out.md" |]
      "wikiru school",
      [| "wikiru"
         "school"
         "--page"
         "学校別"
         "--markdown-output"
         "reference.md"
         "--json-output"
         "school.json" |]
      "wikiru student-skill",
      [| "wikiru"; "student-skill"; "--page"; "ページ"; "--output"; "SKILL.md" |]
      "wikiru unplayable-skill",
      [| "wikiru"; "unplayable-skill"; "--page"; "ページ"; "--output"; "SKILL.md" |]
      "wikiru check-manifest", [| "wikiru"; "check-manifest" |]
      "wikiru article", [| "wikiru"; "article"; "--page"; "ページ"; "--output"; "out.json" |]
      "wikiru character", [| "wikiru"; "character"; "--page"; "ページ"; "--output"; "out.json" |]
      "roleplay all", [| "roleplay"; "all"; "--root"; "." |]
      "roleplay skill",
      [| "roleplay"
         "skill"
         "--character"
         "ユウカ"
         "--template"
         "plugins/role-play"
         "--appellation"
         "appellation.json"
         "--costume"
         "character-yuuka/character.json"
         "--output"
         "plugins/role-play/skills/yuuka" |]
      "open-webui knowledge",
      [| "open-webui"; "knowledge"; "--skill"; "skills/yuuka"; "--output"; "out" |]
      "open-webui model",
      [| "open-webui"; "model"; "--skill"; "skills/yuuka"; "--output"; "out.json" |]
      "open-webui sync",
      [| "open-webui"
         "sync"
         "--model"
         "models"
         "--base-url"
         "http://localhost:8080" |] ]

/// パースの結果を、表のコマンド名と突き合わせられる文字列にする。
/// 同じ型の引数を取るケースが横に並ぶため、
/// 取り違えても型では気付けないのをここで名前へ落として固定する。
let private parsedName (argv: string array) : string =
    let parser =
        ArgumentParser.Create<Program.RootCommand.Args>(programName = "blue-prompt")

    match (parser.ParseCommandLine argv).GetSubCommand() with
    | Program.RootCommand.Wikiru sub ->
        match sub.GetSubCommand() with
        | Program.WikiruCommand.All _ -> "wikiru all"
        | Program.WikiruCommand.Appellation _ -> "wikiru appellation"
        | Program.WikiruCommand.Knowledge _ -> "wikiru knowledge"
        | Program.WikiruCommand.School _ -> "wikiru school"
        | Program.WikiruCommand.Student_Skill _ -> "wikiru student-skill"
        | Program.WikiruCommand.Unplayable_Skill _ -> "wikiru unplayable-skill"
        | Program.WikiruCommand.Check_Manifest -> "wikiru check-manifest"
        | Program.WikiruCommand.Article _ -> "wikiru article"
        | Program.WikiruCommand.Character _ -> "wikiru character"
    | Program.RootCommand.Roleplay sub ->
        match sub.GetSubCommand() with
        | Program.RolePlayCommand.All _ -> "roleplay all"
        | Program.RolePlayCommand.Skill _ -> "roleplay skill"
    | Program.RootCommand.Open_Webui sub ->
        match sub.GetSubCommand() with
        | Program.OpenWebuiCommand.Knowledge _ -> "open-webui knowledge"
        | Program.OpenWebuiCommand.Model _ -> "open-webui model"
        | Program.OpenWebuiCommand.Sync _ -> "open-webui sync"

[<Fact>]
let ``引数なしでは使い方を表示して0を返す`` () = Assert.Equal(0, Program.main [||])

[<Fact>]
let ``ヘルプの要求は求めた通りの結果なので0を返す`` () =
    Assert.Equal(0, Program.main [| "--help" |])

[<Fact>]
let ``トップレベルの使い方は末端の引数まで展開する`` () =
    let parser =
        ArgumentParser.Create<Program.RootCommand.Args>(programName = "blue-prompt")

    let usage = Program.expandedUsage parser |> String.concat "\n"

    // グループの一覧で終わらず、末端のコマンドの引数まで一度に読める。
    Assert.Contains("--rag-template-file", usage)

[<Fact>]
let ``展開した使い方には全ての末端のサブコマンドが宣言順で並ぶ`` () =
    let parser =
        ArgumentParser.Create<Program.RootCommand.Args>(programName = "blue-prompt")

    let usage = Program.expandedUsage parser |> String.concat "\n"

    // ケースを足してもヘルプへ出ていなければ、ここで引けない。
    // 引数を取らないコマンドは自分の使い方を持たず、グループの一覧の1行にしかならないため、
    // 使い方の見出しで探すこの検査からは外す。
    let positions =
        commands
        |> List.filter (fun (_, argv) -> 2 < argv.Length)
        |> List.map (fun (name, _) ->
            let index = usage.IndexOf($"blue-prompt %s{name}", StringComparison.Ordinal)
            Assert.True(0 <= index, $"%s{name}が使い方に出ていません")
            index)

    // 宣言順に並んでいることを、出現位置が単調増加することで確かめる。
    Assert.Equal<int list>(List.sort positions, positions)

[<Fact>]
let ``コマンド名は判別共用体のケースへ対応する`` () =
    for name, argv in commands do
        Assert.Equal(name, parsedName argv)

[<Fact>]
let ``引数を取らないコマンドもグループの使い方に出る`` () =
    let parser =
        ArgumentParser.Create<Program.RootCommand.Args>(programName = "blue-prompt")

    let usage = Program.expandedUsage parser |> String.concat "\n"
    Assert.Contains("check-manifest", usage)

[<Fact>]
let ``マニフェストの食い違いは種類ごとの見出しの下へ並び空の種類は出ない`` () =
    let report =
        Program.coverageReport
            { MissingStudents = [ "アズサ（レーシング）"; "ラナ" ]
              MissingUnplayables = []
              UnknownStudents = []
              UnknownUnplayables = [ "ラナ" ]
              Upcoming = [] }

    Assert.Equal<string list>(
        [ "キャラクター一覧にあるがstudentsに無いページ:"
          "- アズサ（レーシング）"
          "- ラナ"
          "unplayablesにあるが学校別キャラクター一覧でNPCではないページ:"
          "- ラナ" ],
        report
    )

[<Fact>]
let ``未知のサブコマンドでは非0を返す`` () =
    Assert.Equal(1, Program.main [| "unknown-subcommand" |])

[<Fact>]
let ``グループはあるが未知のサブコマンドでは非0を返す`` () =
    Assert.Equal(1, Program.main [| "wikiru"; "unknown-subcommand" |])

[<Fact>]
let ``必須の引数が足りないopen-webui syncは非0を返す`` () =
    Assert.Equal(1, Program.main [| "open-webui"; "sync" |])

[<Fact>]
let ``既知のサブコマンドへの未知のオプションでは非0を返す`` () =
    // オプション名のタイポが黙って無視されて同期処理へ進んでしまわない。
    Assert.Equal(
        1,
        Program.main
            [| "open-webui"
               "sync"
               "--model"
               "/tmp/models"
               "--base-url"
               "http://localhost:8080"
               "--unknown" |]
    )

[<Fact>]
let ``階層を指定したヘルプの要求も0を返す`` () =
    // 引数が2つあるので手前の全展開では拾われず、ArguのHelpTextの分岐を通る。
    Assert.Equal(0, Program.main [| "wikiru"; "--help" |])

[<Fact>]
let ``同期の失敗は理由だけを表示して非0を返す`` () =
    let temporary = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())
    let models = Path.Combine(temporary, "models")
    let knowledge = Path.Combine(temporary, "knowledge")
    Directory.CreateDirectory models |> ignore
    // 定義のファイルを欠いたコレクションのディレクトリで、生成物の読み込みを失敗させる。
    // 起動待ちより前に落ちるので、インスタンスが無くてもこの分岐を通せる。
    Directory.CreateDirectory(Path.Combine(knowledge, "broken")) |> ignore

    Assert.Equal(
        1,
        Program.main
            [| "open-webui"
               "sync"
               "--model"
               models
               "--base-url"
               "http://localhost:8080"
               "--knowledge"
               knowledge |]
    )

[<Fact>]
let ``実在しないナレッジを挙げたcharacter.mdは名前を並べて非0を返す`` () =
    // 例外の既定のメッセージには実在しない名前が乗らないため、
    // ハンドラを外すとスタックトレースだけが出て止まった理由が消える。
    let root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())

    for skill in Manifest.rolePlaySkills do
        let directory = Path.Combine(root, skill.Output)
        Directory.CreateDirectory directory |> ignore

        File.WriteAllText(
            Path.Combine(directory, SkillFile.character),
            "---\nname: skill\ndescription: 説明\nknowledge: character-nobody\n---\n\n本文\n"
        )

    let captured = new StringWriter()
    let original = Console.Error
    Console.SetError captured

    try
        Assert.Equal(1, Program.main [| "roleplay"; "all"; "--root"; root |])
    finally
        Console.SetError original
        Directory.Delete(root, true)

    let message = captured.ToString()
    Assert.Contains(SkillFile.character, message)
    Assert.Contains("character-nobody", message)

[<Fact>]
let ``character.mdを読めない対象は呼び名と理由を表示して非0を返す`` () =
    // 読み込みの例外をそのまま通すと、未処理の例外としてスタックトレースが出て落ちる。
    let root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())
    Directory.CreateDirectory root |> ignore

    let captured = new StringWriter()
    let original = Console.Error
    Console.SetError captured

    try
        Assert.Equal(1, Program.main [| "roleplay"; "all"; "--root"; root |])
    finally
        Console.SetError original
        Directory.Delete(root, true)

    let message = captured.ToString()
    // 最初の対象で止まり、その呼び名と読めなかったファイルが理由に残る。
    let first = List.head Manifest.rolePlaySkills
    Assert.Contains($"%s{Target.rolePlayName first}: ", message)
    Assert.Contains(SkillFile.character, message)

[<Fact>]
let ``スキルと出力先の組は渡した順に対応する`` () =
    let parser = ArgumentParser.Create<Program.SkillOutput.Args>()

    let pairs =
        Program.skillOutputs (
            parser.Parse
                [| "--skill"
                   "skills/yuuka"
                   "--output"
                   "yuuka.json"
                   "--skill"
                   "skills/noa"
                   "--output"
                   "noa.json" |]
        )

    Assert.Equal<(string * string) list>(
        [ "skills/yuuka", "yuuka.json"; "skills/noa", "noa.json" ],
        pairs
    )

[<Fact>]
let ``スキルと出力先の数が揃わないopen-webui modelは非0を返す`` () =
    // 黙って短い方に合わせると、出力されないスキルがあってもビルドが通ってしまう。
    Assert.Equal(
        1,
        Program.main
            [| "open-webui"
               "model"
               "--skill"
               "skills/yuuka"
               "--skill"
               "skills/noa"
               "--output"
               "yuuka.json" |]
    )

[<Fact>]
let ``open-webui modelは1回の起動で渡した組を全て書き出す`` () =
    let root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())

    let skill (name: string) =
        let directory = Path.Combine(root, "skills", name)
        Directory.CreateDirectory directory |> ignore

        File.WriteAllText(
            Path.Combine(directory, "SKILL.md"),
            $"---\nname: %s{name}\ndescription: 説明\n---\n\n本文\n"
        )

        directory

    let output (name: string) =
        Path.Combine(root, "out", $"%s{name}.json")

    try
        Assert.Equal(
            0,
            Program.main
                [| "open-webui"
                   "model"
                   "--skill"
                   skill "yuuka"
                   "--output"
                   output "yuuka"
                   "--skill"
                   skill "noa"
                   "--output"
                   output "noa" |]
        )

        Assert.True(File.Exists(output "yuuka"))
        Assert.True(File.Exists(output "noa"))
    finally
        Directory.Delete(root, true)

[<Fact>]
let ``コマンドライン引数から接続情報を組み立てられる`` () =
    let parser = ArgumentParser.Create<Program.Sync.Args>()

    let options =
        Program.syncOptions (
            parser.Parse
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

    Assert.Equal("/tmp/models", options.ModelsDirectory)
    // 末尾スラッシュの正規化はOpenWebuiSync側の責務なので、ここでは素通しする。
    Assert.Equal("http://localhost:8080/", options.Url)
    Assert.Equal(Some "qwen3:32b", options.BaseModelId)
    Assert.Equal(Some "/run/credentials/api-key", options.ApiKeyFile)
    Assert.Equal(Some "/tmp/knowledge", options.KnowledgeDirectory)
    Assert.Equal(Some "/tmp/rag-template.txt", options.RagTemplateFile)

[<Fact>]
let ``省略できるオプションを渡さなければNoneのままになる`` () =
    let parser = ArgumentParser.Create<Program.Sync.Args>()

    let options =
        Program.syncOptions (
            parser.Parse [| "--model"; "/tmp/models"; "--base-url"; "http://localhost:8080" |]
        )

    // ModelだけをKnowledgeやRAGテンプレート抜きで同期する運用が成り立つ。
    Assert.Equal(None, options.BaseModelId)
    Assert.Equal(None, options.ApiKeyFile)
    Assert.Equal(None, options.KnowledgeDirectory)
    Assert.Equal(None, options.RagTemplateFile)
