/// Open WebUIのAPIを呼ぶ道具。
/// インスタンスの起動の待ち合わせとサインインと、JSONの読み書きと、一覧のページの辿り方を持つ。
/// 同期の前提が崩れて止める時の理由も、ここで定める。
module BluePrompt.OpenWebuiApi

open System
open System.Net.Http
open System.Net.Http.Json
open System.Threading
open System.Threading.Tasks
open Polly
open Polly.Retry
open Polly.Timeout

/// 同期の前提が崩れて止めた時の理由。
/// 生成物の欠けやidの重複、紐付け先の欠落、応答の空のid、
/// 起動待ちの打ち切り、Modelの存在確認の想定外のステータスがこれで届く。
/// HTTPの成功以外のステータスと読めない応答は、
/// これに包まずHttpRequestExceptionとJsonExceptionのまま届く。
exception SyncError of message: string

/// インスタンスの起動を待つ間の、1回の確認の結果をやり直すパイプライン。
/// 接続エラーと確認の打ち切りと成功以外のステータスを、2秒おきに最初の1回を含めて30回まで試す。
/// 接続が確立しない環境ではHttpClientの既定タイムアウト(100秒)まで1回の確認がブロックし得るため、
/// やり直しの内側で確認ごとに5秒で打ち切る。
let private healthPipeline: ResiliencePipeline<bool> =
    ResiliencePipelineBuilder<bool>()
        .AddRetry(
            RetryStrategyOptions<bool>(
                ShouldHandle =
                    (fun arguments ->
                        match arguments.Outcome.Exception with
                        | null -> ValueTask<bool>(not arguments.Outcome.Result)
                        | :? HttpRequestException
                        | :? TimeoutRejectedException -> ValueTask<bool> true
                        | _ -> ValueTask<bool> false),
                MaxRetryAttempts = 29,
                Delay = TimeSpan.FromSeconds 2.0,
                BackoffType = DelayBackoffType.Constant
            )
        )
        .AddTimeout(TimeSpan.FromSeconds 5.0)
        .Build()

/// socket activationで初回アクセス時に起動する構成でも同期できるように、
/// 接続エラーも含めてリトライしながらインスタンスの起動を待つ。
let waitForHealth (client: HttpClient) (url: string) : Task<unit> =
    task {
        let! healthy =
            task {
                try
                    return!
                        healthPipeline
                            .ExecuteAsync(fun (token: CancellationToken) ->
                                ValueTask<bool>(
                                    task {
                                        // 応答は読まずに捨てるため、接続をすぐプールへ返せるように破棄する。
                                        use! response = client.GetAsync($"%s{url}/health", token)
                                        return response.IsSuccessStatusCode
                                    }
                                ))
                            .AsTask()
                // やり直しが尽きた時は、最後の確認の失敗がそのまま届く。
                with
                | :? HttpRequestException
                | :? TimeoutRejectedException -> return false
            }

        if not healthy then
            raise (SyncError $"%s{url}の起動を待ちましたが応答がありません")
    }

/// サインインのボディ。
type private SignInForm = { Email: string; Password: string }

/// サインインの応答。使うのはBearerトークンだけ。
type private SignInResponse = { Token: string }

/// 一覧のAPIの応答の1ページ。
/// backend/open_webui/routers/knowledge.pyの一覧のAPIは、
/// コレクションの一覧もファイルの一覧も、itemsと総件数のtotalを持つオブジェクトを返す。
type private Page<'Item> = { Items: 'Item list; Total: int }

/// 認証を無効化したインスタンスがadminへ割り当てる資格情報。
/// backend/open_webui/routers/auths.pyのsigninが`WEBUI_AUTH`無効時に使う定数で、
/// 秘密ではなくOpen WebUIのソースに書かれているものをそのまま持ってきている。
let private noAuthCredentials =
    { Email = "admin@localhost"
      Password = "admin" }

/// 応答から読んだidを、空でないことを確かめてから返す。
/// キーが無ければ読み込みで失敗するが、`"id": ""`は通ってしまう。
/// 空のまま進むとURLの組み立てやPOSTのボディが壊れた形になり、
/// 原因から遠い場所で失敗するため、応答を読んだ時点で止める。
let requireId (url: string) (id: string) : string =
    match id with
    | Str.NullOrEmpty -> raise (SyncError $"%s{url}の応答のidが空です")
    | Str.NonEmpty id -> id

/// JSONを返すAPIをGETで呼んで、応答を読む。
/// 成功以外のステータスはHttpRequestExceptionに、読めない応答はJsonExceptionになる。
let getJson (client: HttpClient) (url: string) : Task<'Response> =
    client.GetFromJsonAsync<'Response>(url, OpenWebuiJson.readOptions)

/// JSONのボディをPOSTして、成功以外のステータスなら失敗させる。
let private post (client: HttpClient) (url: string) (body: 'Body) : Task<HttpResponseMessage> =
    task {
        let! response = client.PostAsJsonAsync(url, body, OpenWebuiJson.writeOptions)
        return response.EnsureSuccessStatusCode()
    }

/// JSONのボディをPOSTして、応答を読む。
let postJson (client: HttpClient) (url: string) (body: 'Body) : Task<'Response> =
    task {
        use! response = post client url body
        return! response.Content.ReadFromJsonAsync<'Response> OpenWebuiJson.readOptions
    }

/// JSONのボディをPOSTする。応答は読まない。
let postOnly (client: HttpClient) (url: string) (body: 'Body) : Task<unit> =
    task {
        use! _ = post client url body
        return ()
    }

/// 認証を無効化したインスタンスのadminとしてサインインし、Bearerトークンを得る。
/// `WEBUI_AUTH`を無効にしてもAPIはトークンを要求するため、
/// APIキーを渡さない運用ではUIが裏で行っているのと同じサインインを自分で行う。
/// 認証を有効にしたインスタンスではこの資格情報が通らず、HttpRequestExceptionになる。
let signIn (client: HttpClient) (url: string) : Task<string> =
    task {
        let! (signedIn: SignInResponse) =
            postJson client $"%s{url}/api/v1/auths/signin" noAuthCredentials

        return signedIn.Token
    }

/// 一覧APIを最後のページまで辿って全ての項目を集める。
/// Knowledgeのファイル一覧は既定では30件しか返らないため、
/// 1ページだけを見ると登録済みのファイルを未登録と取り違えて、
/// 同じ内容を登録し直そうとしてDuplicate contentで弾かれる。
let getAllItems (client: HttpClient) (url: string) : Task<'Item list> =
    // ページごとの一覧をそのまま積んで、最後に一度だけ繋ぐ。
    // 累積したリストへページを継ぎ足すとページ数の二乗のコピーになるため。
    let rec fromPage (page: int) (pages: 'Item list list) : Task<'Item list> =
        task {
            let! (response: Page<'Item>) = getJson client $"%s{url}?page=%d{page}"
            let accumulated = response.Items :: pages

            // 進まないページを延々と辿らないように、
            // 空のページが返った時点でも打ち切る。
            let finished =
                List.isEmpty response.Items
                || response.Total <= List.sumBy List.length accumulated

            if finished then
                return List.concat (List.rev accumulated)
            else
                return! fromPage (page + 1) accumulated
        }

    fromPage 1 []
