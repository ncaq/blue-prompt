module BluePrompt.Test.DescribeSpec

open System
open System.IO
open System.Text.Json.Serialization
open System.Threading.Tasks
open WireMock.ResponseBuilders
open Xunit
open BluePrompt
open BluePrompt.Appearance.Generator
open BluePrompt.Test
open BluePrompt.Test.TestPaths

/// モデルの名前。ファイルの名前に使えない`:`を含む。
[<Literal>]
let private model = "gemma4-31b-mtp:q4_k_m"

/// 立ち絵の中身として渡すバイト列。
let private imageBytes: byte array = [| 1uy; 2uy; 3uy |]

[<Theory>]
[<InlineData("http://localhost:11434", "http://localhost:11434/api/chat")>]
[<InlineData("http://localhost:11434/", "http://localhost:11434/api/chat")>]
[<InlineData("http://host/ollama", "http://host/ollama/api/chat")>]
[<InlineData("http://host/ollama/", "http://host/ollama/api/chat")>]
let ``要求の先のURLはベースURLのパスを保つ`` (baseUrl: string, expected: string) =
    // リバースプロキシの配下に置いたOllamaは、ベースURLがパスを持つ。
    Assert.Equal(Uri expected, Ollama.chatUri (Uri baseUrl))

[<Fact>]
let ``Ollamaへは指示と立ち絵を1件のメッセージとして送り、本文だけを受け取る`` () : Task =
    task {
        // 思考の過程は別の欄で返るので、本文には混ざらない。前後の空白は落とす。
        let response = """{"message":{"thinking":"考え中","content":"\n## 髪\n\n- 本文\n"}}"""

        use server = MockServer.serve (Response.Create().WithBody response)
        use http = Ollama.connect ()

        let! answer, options =
            Ollama.describeImage http (MockServer.baseUri server) model "指示" imageBytes

        Assert.Equal("## 髪\n\n- 本文", answer)
        // 最初の試行で書けた文章には、温度0のオプションが添えられる。
        Assert.Equal(0., options.Temperature)
        Assert.Equal<string list>([ "/api/chat" ], MockServer.requestedPaths server)

        let body = (Seq.exactlyOne server.LogEntries).RequestMessage.Body
        Assert.Contains($"\"model\": \"%s{model}\"", body)
        Assert.Contains("\"role\": \"user\"", body)
        Assert.Contains("\"content\": \"指示\"", body)
        Assert.Contains($"\"%s{Convert.ToBase64String imageBytes}\"", body)
        Assert.Contains("\"stream\": false", body)
        // コンテキストの長さは、Ollamaのオプションの名前のまま送る。
        Assert.Contains("\"num_ctx\": 16384", body)
    }

[<Fact>]
let ``Ollamaの失敗の応答は、理由の入った本文ごとRequestErrorになる`` () : Task =
    task {
        let error = """{"error":"model not found"}"""

        use server = MockServer.serve (Response.Create().WithStatusCode(404).WithBody error)

        use http = Ollama.connect ()
        let baseUri = MockServer.baseUri server

        do!
            Expect.raisesAsync
                (Ollama.RequestError(Uri(baseUri, "/api/chat"), 404, error))
                (fun () -> Ollama.describeImage http baseUri model "指示" imageBytes)

        // モデルの名前の誤りのような要求の側の誤りは、やり直しても変わらないので1回で止める。
        Assert.Equal(1, Seq.length server.LogEntries)
    }

/// サーバが受け取った要求の、温度の指定の行。受け取った順に並べる。
let private temperatures (server: WireMock.Server.WireMockServer) : string list =
    server.LogEntries
    |> Seq.map (fun entry ->
        entry.RequestMessage.Body.Split '\n'
        |> Array.find (fun line -> line.Contains "\"temperature\"")
        |> _.Trim())
    |> List.ofSeq

[<Fact>]
let ``本文が空の応答は、温度を上げてやり直してからEmptyResponseになる`` () : Task =
    task {
        use server =
            MockServer.serve (Response.Create().WithBody """{"message":{"content":"  "}}""")

        use http = Ollama.connect ()

        do!
            Expect.raisesAsync (Ollama.EmptyResponse model) (fun () ->
                Ollama.describeImage http (MockServer.baseUri server) model "指示" imageBytes)

        // 温度が0のままでは同じ結果になるので、やり直すたびに温度を上げる。
        Assert.Equal<string list>(
            [ "\"temperature\": 0,"; "\"temperature\": 0.5,"; "\"temperature\": 0.8," ],
            temperatures server
        )
    }

[<Fact>]
let ``出力の上限で切れた応答は、本文があっても温度を上げてやり直してからTruncatedResponseになる`` () : Task =
    task {
        // 同じ語を繰り返して止まらなくなった出力は、上限で切れて返ってくる。
        let response =
            """{"message":{"content":"toward toward toward"},"done_reason":"length"}"""

        use server = MockServer.serve (Response.Create().WithBody response)
        use http = Ollama.connect ()

        do!
            Expect.raisesAsync (Ollama.TruncatedResponse model) (fun () ->
                Ollama.describeImage http (MockServer.baseUri server) model "指示" imageBytes)

        Assert.Equal(3, Seq.length server.LogEntries)

        // 出力の上限は、Ollamaのオプションの名前のまま送る。
        Assert.Contains("\"num_predict\": 8192", (Seq.head server.LogEntries).RequestMessage.Body)
    }

[<Fact>]
let ``モデルの側の失敗の応答も、温度を上げてやり直してから最後の失敗を伝える`` () : Task =
    task {
        let error = """{"error":"prediction aborted, token repeat limit reached"}"""

        use server = MockServer.serve (Response.Create().WithStatusCode(500).WithBody error)

        use http = Ollama.connect ()
        let baseUri = MockServer.baseUri server

        do!
            Expect.raisesAsync
                (Ollama.RequestError(Uri(baseUri, "/api/chat"), 500, error))
                (fun () -> Ollama.describeImage http baseUri model "指示" imageBytes)

        Assert.Equal(3, Seq.length server.LogEntries)
    }

[<Fact>]
let ``モデルの名前はファイルの名前に使えない文字を置き換える`` () =
    Assert.Equal("gemma4-31b-mtp-q4_k_m", Describe.fileStem model)
    Assert.Equal("hf.co-user-model-Q4", Describe.fileStem "hf.co/user/model:Q4")

[<Fact>]
let ``入力の要約はモデルと指示と立ち絵のどれが変わっても変わる`` () =
    let digests =
        [ Describe.digest "m" "指示" imageBytes
          Describe.digest "n" "指示" imageBytes
          Describe.digest "m" "指示2" imageBytes
          Describe.digest "m" "指示" [| 9uy |]
          // 部分の切れ目だけが違う入力。
          Describe.digest "m指" "示" imageBytes ]

    Assert.Equal(digests.Length, (List.distinct digests).Length)
    Assert.Equal(digests.Head, Describe.digest "m" "指示" imageBytes)

/// 書かせる対象の名前。
[<Literal>]
let private name = "yuuka-track"

/// 立ち絵を取得済みの作業ディレクトリ。
let private workWithPortrait () : TemporaryDirectory =
    let directory = new TemporaryDirectory([])
    let portrait = directory.File $"%s{name}/portrait.png"
    portrait.ParentDirectory.Create()
    File.WriteAllBytes(portrait.PathExport, imageBytes)
    directory

/// 書き手が文章に添えて返す、やり直しで書けたことを表すオプション。
let private options: Ollama.Options =
    { Temperature = 0.5
      Seed = 1
      ContextLength = 16384
      OutputLimit = 8192 }

/// 呼ばれた回数と受け取った指示を覚えながら、決まった文章を返す書き手。
type private Writer(text: string) =
    let mutable prompts: string list = []
    member _.Prompts: string list = List.rev prompts

    member _.Write (prompt: string) (_: byte array) : Task<string * Ollama.Options> =
        prompts <- prompt :: prompts
        Task.FromResult(text, options)

/// 進み具合を捨てて、1件を書かせる。
let private describe
    (writer: Writer)
    (prompt: string)
    (directory: TemporaryDirectory)
    : Task<Describe.Outcome list> =
    task {
        let! results =
            Describe.describe writer.Write model prompt directory.Path (fun _ _ -> ()) [ name ]

        return results |> List.map snd
    }

[<Fact>]
let ``書かせた文章と記録を作業ディレクトリへ置き、同じ入力では書かせ直さない`` () : Task =
    task {
        use directory = workWithPortrait ()
        let writer = Writer "## 髪\n\n- 本文"

        let! first = describe writer "指示" directory
        Assert.Equal<Describe.Outcome list>([ Describe.Described ], first)

        Assert.Equal(
            "## 髪\n\n- 本文\n",
            File.ReadAllText (directory.File $"%s{name}/gemma4-31b-mtp-q4_k_m.md").PathExport
        )

        let record =
            JsonCodec.deserialize<Describe.Record> (
                File.ReadAllText (directory.File $"%s{name}/gemma4-31b-mtp-q4_k_m.json").PathExport
            )

        Assert.Equal(model, record.Model)
        Assert.Equal(Describe.digest model "指示" imageBytes, record.Digest)
        // 書かせた時のオプションも記録に残る。
        Assert.Equal(Include options, record.Options)

        let! second = describe writer "指示" directory
        Assert.Equal<Describe.Outcome list>([ Describe.Skipped ], second)
        // モデルへ渡るのは指示だけで、対象の名前は渡らない。
        Assert.Equal<string list>([ "指示" ], writer.Prompts)
    }

[<Fact>]
let ``オプションの欄を足す前に書いた記録がある見た目も、同じ入力では書かせ直さない`` () : Task =
    task {
        use directory = workWithPortrait ()
        let digest = Describe.digest model "指示" imageBytes
        let stem = $"%s{name}/gemma4-31b-mtp-q4_k_m"
        File.WriteAllText((directory.File $"%s{stem}.md").PathExport, "以前の本文\n")

        File.WriteAllText(
            (directory.File $"%s{stem}.json").PathExport,
            String.concat
                ""
                [ $"""{{"model":"%s{model}","digest":"%s{digest}","""
                  """"describedAt":"2026-12-12T15:00:00+09:00"}""" ]
        )

        let writer = Writer "本文"
        let! outcomes = describe writer "指示" directory

        Assert.Equal<Describe.Outcome list>([ Describe.Skipped ], outcomes)
        Assert.Empty writer.Prompts
    }

[<Fact>]
let ``指示を直すと、既にある出力も書かせ直す`` () : Task =
    task {
        use directory = workWithPortrait ()
        let writer = Writer "本文"

        let! _ = describe writer "指示" directory
        let! outcomes = describe writer "直した指示" directory

        Assert.Equal<Describe.Outcome list>([ Describe.Described ], outcomes)
        Assert.Equal<string list>([ "指示"; "直した指示" ], writer.Prompts)
    }

[<Fact>]
let ``モデルが書けなかった見た目は理由を持って返り、出力を置かずに次の見た目へ進む`` () : Task =
    task {
        use directory = workWithPortrait ()
        let second = directory.File "yuuka/portrait.png"
        second.ParentDirectory.Create()
        File.WriteAllBytes(second.PathExport, [| 9uy |])

        /// 最初の1回だけ失敗する書き手。
        let mutable calls = 0

        let write (_: string) (_: byte array) : Task<string * Ollama.Options> =
            calls <- calls + 1

            if calls = 1 then
                Task.FromException<string * Ollama.Options>(Ollama.EmptyResponse model)
            else
                Task.FromResult("本文", options)

        let! results =
            Describe.describe write model "指示" directory.Path (fun _ _ -> ()) [ name; "yuuka" ]

        Assert.Equal<(string * Describe.Outcome) list>(
            [ name, Describe.Failed (Ollama.EmptyResponse model).Message
              "yuuka", Describe.Described ],
            results
        )

        // 書けなかった見た目には出力も記録も置かないので、次の実行でもう一度試される。
        Assert.Equal<string list>(
            [ "portrait.png" ],
            (directory.Directory name).GetChildFiles() |> Seq.map _.Name |> List.ofSeq
        )
    }

[<Fact>]
let ``立ち絵を取得していない見た目はPortraitMissingになり、モデルを呼ばない`` () : Task =
    task {
        use directory = new TemporaryDirectory([])
        let writer = Writer "本文"

        do!
            Expect.raisesAsync (Describe.PortraitMissing name) (fun () ->
                describe writer "指示" directory)

        Assert.Empty writer.Prompts
    }
