/// open-webui syncの単体テスト。
///
/// 登録や更新が正しく進むことは、
/// 使い捨ての実物のOpen WebUIへ同期するNixOSテスト(test/open-webui-sync.nix)で確かめる。
/// ここでは実物では起こせない応答や、
/// 登録先へ届く前に止まるべき入力の扱いだけを、
/// 決まった応答を返すだけのサーバを相手に確かめる。
module BluePrompt.Test.OpenWebuiSyncSpec

open System
open System.Net
open System.Net.Http
open System.Text.Json
open System.Threading.Tasks
open WireMock.RequestBuilders
open WireMock.ResponseBuilders
open WireMock.Server
open Xunit
open BluePrompt
open BluePrompt.OpenWebuiApi
open BluePrompt.OpenWebuiSync
open BluePrompt.Test.TestPaths

/// 受け取ったリクエスト1つ分の、テストが確かめる内容。
type private ReceivedRequest =
    { Method: string
      Path: string
      Authorization: string option }

/// 決まった応答を返すサーバの、テストから見える面。
type private FixedServer =
    {
        /// 末尾のスラッシュを含まないベースURL。
        Url: string
        /// ここまでに受け取ったリクエスト。
        Received: unit -> ReceivedRequest list
        /// 表では書けない、回数で変わる応答を足すためのWireMockのサーバ。
        Mock: WireMockServer
    }

    /// メソッドとパスが一致したリクエストの数。
    member this.CountOf(method: string, path: string) =
        this.Received()
        |> List.filter (fun request -> request.Method = method && request.Path = path)
        |> List.length

/// メソッドとパスごとに決まった応答を返すサーバを立てて、testへ渡す。
/// クエリ文字列は見ず、表に無いリクエストにはWireMockの既定の404を返す。
/// 表の応答は状態を持たず、回数で変わる応答はテスト側がMockへ足す。
/// 受け取ったリクエストはWireMockの記録から後で確かめる。
let private withFixedServer
    (routes: Map<string * string, int * string>)
    (test: FixedServer -> Task<unit>)
    : Task =
    task {
        use server = WireMockServer.Start()

        for KeyValue((method, path), (status, body)) in routes do
            server
                .Given(Request.Create().UsingMethod(method).WithPath(path))
                .RespondWith(
                    Response
                        .Create()
                        .WithStatusCode(status)
                        .WithHeader("Content-Type", "application/json")
                        .WithBody(body)
                )
            |> ignore

        let received () =
            server.LogEntries
            |> Seq.map (fun entry ->
                let request = entry.RequestMessage

                let authorization =
                    match request.Headers.TryGetValue "Authorization" with
                    | true, values -> Seq.tryHead values
                    | false, _ -> None

                { Method = request.Method
                  Path = request.Path
                  Authorization = authorization })
            |> List.ofSeq

        do!
            test
                { Url = server.Url.TrimEnd '/'
                  Received = received
                  Mock = server }
    }

/// 起動を待ってサインインするまでの応答。
let private signedIn =
    Map
        [ ("GET", "/health"), (200, """{"status":true}""")
          ("POST", "/api/v1/auths/signin"), (200, """{"token":"signed-in-token"}""") ]

/// Modelが未登録で、作成を受け付ける応答。
/// Open WebUIは未登録のidへ401を返す。
let private modelRoutes =
    signedIn
    |> Map.add ("GET", "/api/v1/models/model") (401, """{"detail":"not found"}""")
    |> Map.add ("POST", "/api/v1/models/create") (200, "{}")

/// Knowledgeコレクションが未登録で、作成とファイルの追加を受け付ける応答。
let private knowledgeRoutes =
    modelRoutes
    |> Map.add ("GET", "/api/v1/knowledge/") (200, """{"items":[],"total":0}""")
    |> Map.add
        ("POST", "/api/v1/knowledge/create")
        (200, """{"id":"collection-id","name":"appellation","description":"説明"}""")
    |> Map.add ("GET", "/api/v1/knowledge/collection-id/files") (200, """{"items":[],"total":0}""")
    |> Map.add ("POST", "/api/v1/files/") (200, """{"id":"file-id"}""")
    |> Map.add ("POST", "/api/v1/knowledge/collection-id/file/add") (200, "{}")

/// knowledge:を書かないスキルから作られるのと同じModelForm。
let private makeForm (id: string) : OpenWebui.ModelForm =
    { Id = id
      BaseModelId = None
      Name = id
      Meta =
        { Description = $"%s{id}の説明"
          Knowledge = None }
      Params =
        { System = "プロンプト"
          FunctionCalling = None }
      IsActive = true }

/// knowledge:を書いたスキルから作られるのと同じModelForm。
let private makeFormWithKnowledge (id: string) (knowledgeNames: string list) : OpenWebui.ModelForm =
    let form = makeForm id

    { form with
        Meta =
            { form.Meta with
                Knowledge =
                    Some(
                        knowledgeNames
                        |> List.map (fun name ->
                            { OpenWebui.KnowledgeReference.Id = None
                              Name = name
                              Type = OpenWebui.collectionType })
                    ) }
        Params =
            { form.Params with
                FunctionCalling = Some OpenWebui.legacyFunctionCalling } }

/// Modelの定義のディレクトリへ置く、ModelFormのJSONのファイル。
let private modelFile (fileName: string) (form: OpenWebui.ModelForm) : string * string =
    fileName, OpenWebui.toJson form

/// Knowledgeの定義のディレクトリへ置く、コレクション1つ分のファイル。
/// directoryNameはコレクションのディレクトリの名前で、nameはフォームに書く名前。
let private collectionFiles
    (directoryName: string)
    (name: string)
    (files: (string * string) list)
    : (string * string) list =
    let form: OpenWebuiKnowledge.KnowledgeForm =
        { Name = name
          Description = $"%s{name}の説明" }

    ($"%s{directoryName}/%s{OpenWebuiKnowledge.formFile.Name}", OpenWebuiKnowledge.toJson form)
    :: (files
        |> List.map (fun (fileName, content) ->
            let directory = OpenWebuiKnowledge.filesDirectory.Name
            $"%s{directoryName}/%s{directory}/%s{fileName}", content))

/// 同期へ渡す生成物。一時ディレクトリへ書き出すファイルの名前と中身として持つ。
type private Inputs =
    {
        /// Modelの定義のディレクトリのファイル。
        Models: (string * string) list
        /// Knowledgeの定義のディレクトリのファイル。Noneならディレクトリを渡さない。
        Knowledge: (string * string) list option
        /// APIキーのファイルの中身。Noneならファイルを渡さない。
        ApiKey: string option
    }

/// yuukaのModelだけを同期する生成物。
let private yuukaOnly: Inputs =
    { Models = [ modelFile "yuuka.json" (makeForm "yuuka") ]
      Knowledge = None
      ApiKey = None }

/// `knowledgeRoutes`が作成を受け付けるコレクションを1つ足した生成物。
let private withAppellation: Inputs =
    { yuukaOnly with
        Knowledge = Some(collectionFiles "appellation" "appellation" [ "a.md", "呼称A" ]) }

/// 決まった応答を返すサーバを立て、生成物を一時ディレクトリへ置いて、その接続情報をtestへ渡す。
let private withSync
    (routes: Map<string * string, int * string>)
    (inputs: Inputs)
    (test: FixedServer -> Options -> Task<unit>)
    : Task =
    withFixedServer routes (fun server ->
        task {
            let under (directory: string) (files: (string * string) list) =
                files |> List.map (fun (name, content) -> $"%s{directory}/%s{name}", content)

            use directory =
                new TemporaryDirectory(
                    under "models" inputs.Models
                    @ under "knowledge" (Option.defaultValue [] inputs.Knowledge)
                    @ (inputs.ApiKey |> Option.map (fun key -> "api-key", key) |> Option.toList)
                )

            do!
                test
                    server
                    { ModelsDirectory = directory.Directory "models"
                      Url = server.Url
                      BaseModelId = None
                      ApiKeyFile = inputs.ApiKey |> Option.map (fun _ -> directory.File "api-key")
                      KnowledgeDirectory =
                        inputs.Knowledge |> Option.map (fun _ -> directory.Directory "knowledge")
                      RagTemplateFile = None }
        })

/// 同期がSyncErrorで止まることと、その理由に手掛かりが全て含まれることを確かめる。
/// 短い手掛かりは別の失敗の理由にも一致し得るので、
/// どこで止まったのかが分かるように止まった先のURLなども並べる。
let private assertSyncError (clues: string list) (options: Options) : Task<unit> =
    task {
        let! error = Assert.ThrowsAsync<SyncError>(fun () -> sync options :> Task)
        Assert.All(clues, fun clue -> Assert.Contains(clue, error.message))
    }

[<Fact>]
let ``ベースURLの末尾スラッシュはどの経路で組み立てても落とされる`` () : Task =
    withSync modelRoutes yuukaOnly (fun server options ->
        task {
            // パスは文字列の連結で組み立てるため、
            // 末尾スラッシュが残ると`//health`のような不正なURLになる。
            // CLI以外の経路がOptionsを組み立てても壊れないように、
            // この不変条件はOptionsを持つ側で保つ。
            do!
                sync
                    { options with
                        Url = $"%s{server.Url}/" }

            Assert.Equal(1, server.CountOf("POST", "/api/v1/models/create"))
        })

[<Fact>]
let ``起動の確認が成功するまでやり直してから同期する`` () : Task =
    // 起動の途中のインスタンスは、前段のプロキシなどから成功以外の応答を返す。
    // やり直しの待ちの2秒を1回だけ消費する。
    withSync (Map.remove ("GET", "/health") modelRoutes) yuukaOnly (fun server options ->
        task {
            let health = Request.Create().UsingGet().WithPath("/health")

            server.Mock
                .Given(health)
                .InScenario("起動")
                .WillSetStateTo("起動済み")
                .RespondWith(Response.Create().WithStatusCode(503))
            |> ignore

            server.Mock
                .Given(health)
                .InScenario("起動")
                .WhenStateIs("起動済み")
                .RespondWith(Response.Create().WithStatusCode(200))
            |> ignore

            do! sync options

            Assert.Equal(2, server.CountOf("GET", "/health"))
            Assert.Equal(1, server.CountOf("POST", "/api/v1/models/create"))
        })

/// 起動の確認を除いた要求に付いていたAuthorizationヘッダを、重複なく並べる。
let private authorizations (server: FixedServer) : string option list =
    server.Received()
    |> List.choose (fun request ->
        match request.Path with
        | "/health" -> None
        | _ -> Some request.Authorization)
    |> List.distinct

[<Fact>]
let ``APIキーのファイルを指定するとBearerヘッダとして送られる`` () : Task =
    withSync
        modelRoutes
        { yuukaOnly with
            ApiKey = Some "secret-key\n" }
        (fun server options ->
            task {
                do! sync options

                Assert.Equal<string option list>(
                    [ Some "Bearer secret-key" ],
                    authorizations server
                )
                // 資格情報が与えられている以上サインインは要らない。
                Assert.Equal(0, server.CountOf("POST", "/api/v1/auths/signin"))
            })

[<Fact>]
let ``APIキーを指定しないとサインインしたトークンがBearerヘッダとして送られる`` () : Task =
    withSync modelRoutes yuukaOnly (fun server options ->
        task {
            do! sync options

            // サインインの要求そのものだけが、ヘッダを持たない。
            Assert.Equal<string option list>(
                [ None; Some "Bearer signed-in-token" ],
                authorizations server
            )
        })

[<Fact>]
let ``サインインに失敗すると止まり書き込みへ進まない`` () : Task =
    // 認証を有効にしたインスタンスでは固定の資格情報が通らない。
    let routes =
        modelRoutes
        |> Map.add ("POST", "/api/v1/auths/signin") (400, """{"detail":"Invalid credentials"}""")

    withSync routes yuukaOnly (fun server options ->
        task {
            let! error = Assert.ThrowsAsync<HttpRequestException>(fun () -> sync options :> Task)

            Assert.Equal(Nullable HttpStatusCode.BadRequest, error.StatusCode)
            Assert.Equal(0, server.CountOf("POST", "/api/v1/models/create"))
        })

[<Fact>]
let ``サインインの応答にtokenが無いと止まる`` () : Task =
    let routes =
        modelRoutes
        |> Map.add ("POST", "/api/v1/auths/signin") (200, """{"detail":"ok"}""")

    withSync routes yuukaOnly (fun server options ->
        task {
            let! error = Assert.ThrowsAsync<JsonException>(fun () -> sync options :> Task)

            // 何が足りないのか分かるようにフィールドの名前が含まれる。
            Assert.Contains("token", error.Message)
            // 別の応答の読み込みで止まっても上の確かめは通るので、サインインまで進んだことを見る。
            Assert.Equal(1, server.CountOf("POST", "/api/v1/auths/signin"))
            Assert.Equal(0, server.CountOf("POST", "/api/v1/models/create"))
        })

[<Fact>]
let ``存在確認のGETがサーバエラーを返すとSyncErrorで止まり作成へ進まない`` () : Task =
    // サーバエラーを未登録とみなして作成へ進むと、意図しない作成につながる。
    let routes =
        modelRoutes
        |> Map.add ("GET", "/api/v1/models/model") (500, """{"detail":"internal error"}""")

    withSync routes yuukaOnly (fun server options ->
        task {
            // 失敗の理由が調査できるようにステータスコードが含まれる。
            do! assertSyncError [ "yuukaの存在確認に失敗"; "500" ] options
            Assert.Equal(0, server.CountOf("POST", "/api/v1/models/create"))
        })

[<Fact>]
let ``同じidのModel定義が複数あるとSyncErrorで止まる`` () : Task =
    // 別のファイル名で同じidの定義を置く。
    let inputs =
        { yuukaOnly with
            Models = yuukaOnly.Models @ [ modelFile "duplicated.json" (makeForm "yuuka") ] }

    withSync modelRoutes inputs (fun server options ->
        task {
            // どの定義が衝突したのか調査できるようにidが含まれる。
            do! assertSyncError [ "Modelのidが重複"; "yuuka" ] options
            // 後勝ちの上書きが起きないように、登録先へ触れる前に止まる。
            Assert.Empty(server.Received())
        })

[<Fact>]
let ``同じ名前のKnowledgeコレクションが複数あるとSyncErrorで止まる`` () : Task =
    // 別のディレクトリ名で同じ名前の定義を置く。
    let inputs =
        { yuukaOnly with
            Knowledge =
                Some(
                    collectionFiles "appellation" "appellation" [ "a.md", "呼称A" ]
                    @ collectionFiles "duplicated" "appellation" [ "b.md", "呼称B" ]
                ) }

    withSync knowledgeRoutes inputs (fun server options ->
        task {
            do! assertSyncError [ "名前が重複"; "appellation" ] options
            Assert.Empty(server.Received())
        })

[<Fact>]
let ``紐付け先のKnowledgeが同期の対象に無いとSyncErrorで止まる`` () : Task =
    let inputs =
        { withAppellation with
            Models = [ modelFile "yuuka.json" (makeFormWithKnowledge "yuuka" [ "typo-name" ]) ] }

    withSync knowledgeRoutes inputs (fun server options ->
        task {
            // 綴りの誤りに気付けるように参照先の名前が含まれる。
            do! assertSyncError [ "同期の対象にありません"; "typo-name" ] options
            // 参照が外れたModelを黙って登録しない。
            Assert.Equal(0, server.CountOf("POST", "/api/v1/models/create"))
        })

[<Fact>]
let ``アップロードの応答にidが無いと止まる`` () : Task =
    // 応答の形が変わった状況を模す。
    // idのキーが無い応答は読み込みの時点でJsonExceptionで止まる。
    // キーがあって値が空の応答は読み込みを通ってしまうので、別のテストが受け持つ。
    let routes =
        knowledgeRoutes
        |> Map.add ("POST", "/api/v1/files/") (200, """{"detail":"ok"}""")

    withSync routes withAppellation (fun server options ->
        task {
            let! error = Assert.ThrowsAsync<JsonException>(fun () -> sync options :> Task)

            // 何が足りないのか分かるようにフィールドの名前が含まれる。
            Assert.Contains("id", error.Message)
            // `id`は`invalid`のようなJSONの一般的なエラーメッセージにも含まれる。
            // アップロードより前の応答で止まっても上の確かめは通るので、アップロードまで進んだことを見る。
            Assert.Equal(1, server.CountOf("POST", "/api/v1/files/"))
            Assert.Equal(0, server.CountOf("POST", "/api/v1/knowledge/collection-id/file/add"))
        })

// 打ち切りが壊れると同じページを辿り続けて返らなくなるため、時間を区切る。
[<Fact(Timeout = 30000)>]
let ``総件数に届かなくても空のページが返れば一覧の取得を打ち切る`` () : Task =
    // 実物では起こしにくい、総件数と中身が食い違った応答を模す。
    // このサーバはクエリ文字列を見ないので、どのページを求めても空のページが返る。
    let routes =
        knowledgeRoutes
        |> Map.add
            ("GET", "/api/v1/knowledge/collection-id/files")
            (200, """{"items":[],"total":5}""")

    withSync routes withAppellation (fun server options ->
        task {
            do! sync options

            Assert.Equal(1, server.CountOf("GET", "/api/v1/knowledge/collection-id/files"))
        })

/// コレクションのファイル一覧への要求の数。
/// 空のidで組み立てたURLはパスの形が崩れるので、末尾だけで数える。
let private filesRequestCount (server: FixedServer) : int =
    server.Received()
    |> List.filter (fun request -> request.Path.EndsWith("/files", StringComparison.Ordinal))
    |> List.length

[<Fact>]
let ``アップロードの応答のidが空だとSyncErrorで止まる`` () : Task =
    // キーがあっても値が空なら、読み込みは通ってしまう。
    // そのまま進むと空のfile_idでコレクションへの追加が飛ぶ。
    let routes =
        knowledgeRoutes |> Map.add ("POST", "/api/v1/files/") (200, """{"id":""}""")

    withSync routes withAppellation (fun server options ->
        task {
            do! assertSyncError [ "/api/v1/files/の応答のidが空です" ] options
            Assert.Equal(0, server.CountOf("POST", "/api/v1/knowledge/collection-id/file/add"))
        })

[<Fact>]
let ``コレクションの作成の応答のidが空だとSyncErrorで止まる`` () : Task =
    // 空のidのまま進むと、`/api/v1/knowledge//files`のような壊れたURLへ要求が飛ぶ。
    let routes =
        knowledgeRoutes
        |> Map.add
            ("POST", "/api/v1/knowledge/create")
            (200, """{"id":"","name":"appellation","description":"説明"}""")

    withSync routes withAppellation (fun server options ->
        task {
            do! assertSyncError [ "/api/v1/knowledge/createの応答のidが空です" ] options
            Assert.Equal(0, filesRequestCount server)
        })

[<Fact>]
let ``登録済みのコレクションのidが空だとSyncErrorで止まる`` () : Task =
    let collection = """{"id":"","name":"appellation","description":"説明"}"""

    let routes =
        knowledgeRoutes
        |> Map.add
            ("GET", "/api/v1/knowledge/")
            (200, $$"""{"items":[%%s{{collection}}],"total":1}""")

    withSync routes withAppellation (fun server options ->
        task {
            do! assertSyncError [ "/api/v1/knowledge/の応答のidが空です" ] options
            Assert.Equal(0, filesRequestCount server)
        })

[<Fact>]
let ``要約は対象の総数と書き込んだ件数を1行にまとめる`` () =
    Assert.Equal(
        "同期完了: Model 152件中変更1件、Knowledge 336件中変更0件、RAGテンプレート変更なし",
        summaryLine
            { Models = { Total = 152; Changed = 1 }
              Knowledge = Some { Total = 336; Changed = 0 }
              RagTemplateUpdated = Some false }
    )

[<Fact>]
let ``要約は同期の対象にしなかったKnowledgeとRAGテンプレートを省く`` () =
    Assert.Equal(
        "同期完了: Model 2件中変更2件",
        summaryLine
            { Models = { Total = 2; Changed = 2 }
              Knowledge = None
              RagTemplateUpdated = None }
    )

[<Fact>]
let ``要約はRAGテンプレートを書き換えたことを伝える`` () =
    Assert.Equal(
        "同期完了: Model 0件中変更0件、RAGテンプレート更新",
        summaryLine
            { Models = { Total = 0; Changed = 0 }
              Knowledge = None
              RagTemplateUpdated = Some true }
    )
