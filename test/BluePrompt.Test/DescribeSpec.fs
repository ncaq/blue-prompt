module BluePrompt.Test.DescribeSpec

open System
open System.IO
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

[<Fact>]
let ``Ollamaへは指示と立ち絵を1件のメッセージとして送り、本文だけを受け取る`` () : Task =
    task {
        // 思考の過程は別の欄で返るので、本文には混ざらない。前後の空白は落とす。
        let response = """{"message":{"thinking":"考え中","content":"\n## 髪\n\n- 本文\n"}}"""

        use server = MockServer.serve (Response.Create().WithBody response)
        use http = Ollama.connect ()

        let! answer = Ollama.describeImage http (MockServer.baseUri server) model "指示" imageBytes

        Assert.Equal("## 髪\n\n- 本文", answer)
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
    }

[<Fact>]
let ``本文が空の応答はEmptyResponseになる`` () : Task =
    task {
        use server =
            MockServer.serve (Response.Create().WithBody """{"message":{"content":"  "}}""")

        use http = Ollama.connect ()

        do!
            Expect.raisesAsync (Ollama.EmptyResponse model) (fun () ->
                Ollama.describeImage http (MockServer.baseUri server) model "指示" imageBytes)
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

/// 呼ばれた回数と受け取った指示を覚えながら、決まった文章を返す書き手。
type private Writer(text: string) =
    let mutable prompts: string list = []
    member _.Prompts: string list = List.rev prompts

    member _.Write (prompt: string) (_: byte array) : Task<string> =
        prompts <- prompt :: prompts
        Task.FromResult text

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

        let! second = describe writer "指示" directory
        Assert.Equal<Describe.Outcome list>([ Describe.Skipped ], second)
        // モデルへ渡るのは指示だけで、対象の名前は渡らない。
        Assert.Equal<string list>([ "指示" ], writer.Prompts)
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
let ``立ち絵を取得していない見た目はPortraitMissingになり、モデルを呼ばない`` () : Task =
    task {
        use directory = new TemporaryDirectory([])
        let writer = Writer "本文"

        do!
            Expect.raisesAsync (Describe.PortraitMissing name) (fun () ->
                describe writer "指示" directory)

        Assert.Empty writer.Prompts
    }
