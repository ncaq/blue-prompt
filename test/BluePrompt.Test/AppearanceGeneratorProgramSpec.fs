module BluePrompt.Test.AppearanceGeneratorProgramSpec

open Argu
open Xunit
open BluePrompt.Appearance.Generator

let private parser = ArgumentParser.Create<Program.RootCommand.Args>()

/// 見た目の生成器のコマンド名と、そのコマンドとして通る引数。
let private commands: (string * string list) list =
    [ "refresh", [ "refresh"; "--name"; "yuuka-track" ]
      "generate", [ "generate"; "--root"; "."; "--threshold"; "0.4" ]
      "portrait", [ "portrait"; "--root"; "."; "--name"; "yuuka-track" ]
      "describe", [ "describe"; "--root"; "."; "--model"; "gemma4"; "--name"; "yuuka-track" ]
      "survey", [ "survey"; "--threshold"; "0.4"; "--top"; "10" ] ]

/// パースの結果を、表のコマンド名と突き合わせられる文字列にする。
let private parsedName (argv: string list) : string =
    match (parser.ParseCommandLine(Array.ofList argv)).GetSubCommand() with
    | Program.RootCommand.Refresh _ -> "refresh"
    | Program.RootCommand.Generate _ -> "generate"
    | Program.RootCommand.Portrait _ -> "portrait"
    | Program.RootCommand.Describe _ -> "describe"
    | Program.RootCommand.Survey _ -> "survey"

[<Fact>]
let ``生成器のコマンド名は判別共用体のケースへ対応する`` () =
    Assert.Equal<string list>(List.map fst commands, commands |> List.map (snd >> parsedName))

[<Fact>]
let ``生成器は使い方の確認を0で、使い方の誤りを1で終える`` () =
    Assert.Equal(0, Program.main [||])
    Assert.Equal(0, Program.main [| "--help" |])
    Assert.Equal(1, Program.main [| "unknown-subcommand" |])
    // 必須の引数が足りない。
    Assert.Equal(1, Program.main [| "generate" |])
