module BluePrompt.Test.PageSpec

open System
open System.Net
open System.Net.Sockets
open System.Threading.Tasks
open AngleSharp
open AngleSharp.Dom
open AngleSharp.Html.Dom
open Falco.Markup
open WireMock.RequestBuilders
open WireMock.ResponseBuilders
open WireMock.Server
open Xunit
open BluePrompt
open BluePrompt.Test.HtmlFixture
open BluePrompt.Test.MockServer
open BluePrompt.Test.TestPaths

/// 本文に文字だけを持つページを返す応答。
let private textResponse (text: string) : IResponseBuilder =
    htmlResponse (renderDocument [ Text.raw text ])

/// 指定したステータスでHTMLを返す応答。
let private statusResponse (status: int) (text: string) : IResponseBuilder =
    (textResponse text).WithStatusCode(status)

/// 取得したDOM全体をHTMLの文字列にして返す。読み込みキャッシュは使わない。
/// 取得の挙動を、返ってきた中身の文字で確かめるための足場。
/// テストを待たせないために、やり直しの間隔は呼び出し側が0で渡す。
let private fetchHtml (delays: TimeSpan list) (url: Uri) : Task<string> =
    Page.fetchWith
        { RetryDelays = delays
          CacheDirectory = None }
        url
        (fun document -> document.ToHtml())

/// やり直しを1回だけ、待たずに行う間隔。
let private retryOnce: TimeSpan list = [ TimeSpan.Zero ]

[<Fact>]
let ``本文が空のエラー応答は本来のステータスで報告される`` () : Task =
    task {
        // 空ドキュメント検知が先に働くと、ボディ無しの404が接続失敗と同じstatus=0へ潰れて、
        // 原因調査時に「サーバへ繋がらなかった」と誤読させる。
        use server = serve (Response.Create().WithStatusCode 404)
        let url = baseUri server

        do! Expect.raisesAsync (Page.FetchError(url, 404)) (fun () -> fetchHtml [] url)
    }

[<Fact>]
let ``接続できない場合はFetchErrorになる`` () : Task =
    task {
        // AngleSharpのローダーは接続拒否やDNS解決失敗でも例外を投げず、
        // status=200の空ドキュメントを返すため、
        // 検知しないと空のHTMLが正常な取得として静かに返ってしまう。
        // 空きポートを確保してすぐ閉じることで、確実に接続拒否になるURLを作る。
        // localhostがIPv4とIPv6のどちらへ解決されても拒否されるように、両方を受けるソケットで確保する。
        let listener = TcpListener.Create 0
        listener.Start()
        let port = (listener.LocalEndpoint :?> IPEndPoint).Port
        listener.Stop()
        let url = Uri $"http://localhost:%d{port}/"

        // レスポンス自体を得られなかった取得失敗はstatus=0として現れる。
        // status=0はリトライの対象なので、待たされないようにやり直さずに呼ぶ。
        do! Expect.raisesAsync (Page.FetchError(url, 0)) (fun () -> fetchHtml [] url)
    }

[<Fact>]
let ``一時的な失敗はリトライして回復する`` () : Task =
    task {
        // サーバの一時的な不調を模して、最初の2回だけ500を返し3回目で成功させる。
        use server = WireMockServer.Start()

        server
            .Given(anyRequest ())
            .InScenario("一時的な不調")
            .WillSetStateTo("回復", 2)
            .RespondWith(statusResponse 500 "server error")
        |> ignore

        server
            .Given(anyRequest ())
            .InScenario("一時的な不調")
            .WhenStateIs("回復")
            .RespondWith(textResponse "recovered body")
        |> ignore

        let! fetched = fetchHtml [ TimeSpan.Zero; TimeSpan.Zero ] (baseUri server)

        Assert.Contains("recovered body", fetched)
        Assert.Equal(3, Seq.length server.LogEntries)
    }

[<Fact>]
let ``リトライが尽きたら失敗がそのまま届く`` () : Task =
    task {
        use server = serve (statusResponse 503 "unavailable")
        let url = baseUri server

        do! Expect.raisesAsync (Page.FetchError(url, 503)) (fun () -> fetchHtml retryOnce url)

        // 最初の1回とリトライの1回で、リクエストは2回になる。
        Assert.Equal(2, Seq.length server.LogEntries)
    }

[<Fact>]
let ``一時的でない失敗はリトライしない`` () : Task =
    task {
        // 404はやり直しても結果が変わらないため、リトライ間隔が残っていても1回で諦める。
        use server = serve (statusResponse 404 "not found")
        let url = baseUri server

        do! Expect.raisesAsync (Page.FetchError(url, 404)) (fun () -> fetchHtml retryOnce url)

        Assert.Equal(1, Seq.length server.LogEntries)
    }

[<Fact>]
let ``http以外のスキームはArgumentExceptionになる`` () : Task =
    // ブラウザ経由でなくなった今、このガードがローカルファイル読み出しを防ぐ唯一の砦。
    Assert.ThrowsAsync<ArgumentException>(fun () -> fetchHtml [] (Uri "file:///etc/passwd") :> Task)
    :> Task

[<Fact>]
let ``ページ内のリソースは追加取得されない`` () : Task =
    task {
        // IsResourceLoadingEnabled = falseはAngleSharpの既定値の変化への防御なので、
        // 設定が効かなくなった時に検知できるようにテストで固定する。
        use server =
            serveHtml (
                renderDocument [ Elem.img [ Attr.src "/image.png" ]; Text.p "resource test" ]
            )

        let! fetched = fetchHtml [] (baseUri server)

        Assert.Contains("resource test", fetched)
        Assert.DoesNotContain("/image.png", requestedPaths server)
    }

[<Fact>]
let ``別スキームへのリダイレクトは追跡されずFetchErrorになる`` () : Task =
    task {
        // file:等へのリダイレクトを実際に弾いているのはLoaderOptionsのフィルタではなく、
        // DefaultHttpRequesterがhttpとhttpsしか扱わないこと。
        // requester構成の変更でこの担保が崩れた時に検知できるように固定する。
        use server =
            serve (
                Response.Create().WithStatusCode(302).WithHeader("Location", "file:///etc/passwd")
            )

        let url = baseUri server

        // 追跡されなかったリダイレクトは、リダイレクトの応答のステータスのまま失敗として届く。
        do! Expect.raisesAsync (Page.FetchError(url, 302)) (fun () -> fetchHtml [] url)
    }

[<Fact>]
let ``リダイレクトを追跡して最終ページを取得する`` () : Task =
    task {
        use server = WireMockServer.Start()

        server
            .Given(Request.Create().WithPath("/"))
            .RespondWith(Response.Create().WithStatusCode(302).WithHeader("Location", "/moved"))
        |> ignore

        server
            .Given(Request.Create().WithPath("/moved"))
            .RespondWith(textResponse "redirected body")
        |> ignore

        let! fetched = fetchHtml [] (baseUri server)

        Assert.Contains("redirected body", fetched)
    }

/// 読み込みキャッシュをdirectoryへ置く、やり直しをしない取得のしかた。
let private cachedIn (directory: TemporaryDirectory) : Page.Settings =
    { RetryDelays = []
      CacheDirectory = Some directory.Path }

[<Fact>]
let ``読み込みキャッシュがあれば2回目は取得しに行かず同じDOMになる`` () : Task =
    task {
        // 変換の作りを直す間に同じページを何度も取りに行かないためのキャッシュ。
        // キャッシュから作ったDOMでも、相対URLが取得元を基準に解決されて文字も化けないことを固定する。
        use directory = new TemporaryDirectory([])

        use server =
            serveHtml (renderDocument [ Elem.a [ Attr.href "./?other" ] [ Text.raw "日本語のリンク" ] ])

        let url = baseUri server

        let read (document: IDocument) : string * string =
            let anchor = document.QuerySelector "a" :?> IHtmlAnchorElement
            anchor.TextContent, anchor.Href

        let! first = Page.fetchWith (cachedIn directory) url read
        let! second = Page.fetchWith (cachedIn directory) url read

        Assert.Equal<string * string>(("日本語のリンク", Uri(url, "./?other").AbsoluteUri), first)
        Assert.Equal<string * string>(first, second)
        Assert.Equal(1, Seq.length server.LogEntries)
    }

[<Fact>]
let ``読み込みキャッシュを使っても取得の失敗は保存されない`` () : Task =
    task {
        // 失敗した応答を保存すると、以後はキャッシュから空のページを読み続けてしまう。
        use directory = new TemporaryDirectory([])
        use server = serve (statusResponse 404 "not found")
        let url = baseUri server

        do!
            Expect.raisesAsync (Page.FetchError(url, 404)) (fun () ->
                Page.fetchWith (cachedIn directory) url ignore)

        Assert.Empty(directory.Path.GetChildFiles())
    }
