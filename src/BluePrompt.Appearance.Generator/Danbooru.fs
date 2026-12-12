/// danbooruのAPIの、このリポジトリが要る分だけのクライアント。
/// 検索クエリに一致する投稿で、一緒に付いていることの多いタグとその頻度を取る。
///
/// danbooruのAPIの決まりだけをここに閉じ込める。
/// どのキャラクターのどの衣装を引くのかや、取ったタグをどう読むのかは知らない。
///
/// https://danbooru.donmai.us/wiki_pages/help:api
module BluePrompt.Appearance.Generator.Danbooru

open System
open System.Net.Http
open System.Net.Http.Headers
open System.Text
open System.Text.Json
open System.Text.Json.Serialization
open System.Threading.Tasks
open BluePrompt

/// 認証に使うアカウントの情報。
/// 匿名では検索に使えるタグが2つまでで、衣装違いを2つ除外するクエリが通らないため、
/// 必ず認証して使う。
type Credential =
    {
        /// アカウントの名前。
        Login: string
        /// アカウントのID。プロフィールのURLの末尾の数。User-Agentへ添える。
        UserId: int
        /// アカウントの設定で発行したAPIキー。
        ApiKey: string
    }

/// アカウントの名前を持つ環境変数。
[<Literal>]
let loginVariable = "DANBOORU_LOGIN"

/// アカウントのIDを持つ環境変数。
[<Literal>]
let userIdVariable = "DANBOORU_USER_ID"

/// APIキーを持つ環境変数。
[<Literal>]
let apiKeyVariable = "DANBOORU_API_KEY"

/// 認証情報の環境変数が設定されていなかった時の、環境変数の名前。
exception CredentialNotFound of variable: string with
    override this.Message =
        $"環境変数%s{this.variable}が設定されていません。secrets/danbooru.yamlをdirenvが読み込んでいるか確かめてください。"

/// アカウントのIDの環境変数が整数として読めなかった時の、環境変数の名前。
/// 値そのものは認証情報と一緒に暗号化して持っているものなので、メッセージには出さない。
exception UserIdMalformed of variable: string with
    override this.Message = $"環境変数%s{this.variable}が整数ではありません。"

/// 認証情報を環境変数から読む。
let credentialFromEnvironment () : Credential =
    let read (variable: string) : string =
        match Environment.GetEnvironmentVariable variable with
        | Str.NullOrEmpty -> raise (CredentialNotFound variable)
        | Str.NonEmpty value -> value

    let userId =
        match Int32.TryParse(read userIdVariable) with
        | true, value -> value
        | false, _ -> raise (UserIdMalformed userIdVariable)

    { Login = read loginVariable
      UserId = userId
      ApiKey = read apiKeyVariable }

/// 接続先と、リクエストの間隔。
type Endpoint =
    {
        /// APIの基底のURL。末尾は`/`で終える。
        BaseUri: Uri
        /// リクエストを終えてから次のリクエストを送れるようになるまで待つ時間。
        Interval: TimeSpan
    }

/// danbooruの本番の接続先。
/// 読み取りの上限は毎秒10回だが、続けて取る時は毎秒1回程度に抑えるよう求められているので、
/// 1秒ずつ空ける。
let production: Endpoint =
    { BaseUri = Uri "https://danbooru.donmai.us/"
      Interval = TimeSpan.FromSeconds 1.0 }

/// リクエストが成功しなかった時の、URLと状態コード。
exception RequestError of url: Uri * status: int with
    override this.Message = $"%O{this.url} の取得に失敗しました(HTTP %d{this.status})"

/// タグ1つ。読む欄だけを持つ。
type Tag =
    {
        /// タグの名前。`long_hair`
        Name: string
        /// このタグが付いている投稿の総数。
        PostCount: int
    }

/// 検索クエリの投稿と一緒に付いているタグ1つ。読む欄だけを持つ。
type RelatedTag =
    {
        Tag: Tag
        /// 検索結果の投稿のうち、このタグも付いている投稿の割合。0から1。
        /// 検索結果が5000件以下なら全件から、超える時は決まった5000件の標本から計算される。
        Frequency: float
    }

/// 関連タグの問い合わせの結果。読む欄だけを持つ。
type RelatedTags =
    {
        /// danbooruが正規化した検索クエリ。
        Query: string
        /// 検索クエリに一致する投稿の総数。頻度の母集団の大きさになる。
        PostCount: int
        /// 頻度の高い順のタグ。
        RelatedTags: RelatedTag list
    }

/// danbooruのJSONを読み書きする設定。
/// 欄の名前はsnake_caseなので、レコードのフィールドの名前と機械的に対応させる。
/// レコードに無い欄は読み飛ばされる。
let private serializerOptions: JsonSerializerOptions =
    let options =
        JsonSerializerOptions(PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower)

    JsonFSharpOptions.Default().AddToJsonSerializerOptions options
    options

/// このクライアントの出どころ。User-Agentへ添えて、danbooruの側から連絡先を辿れるようにする。
[<Literal>]
let private projectUrl = "https://github.com/ncaq/blue-prompt"

/// User-Agent。
/// danbooruは他と区別できる名前と、誰が動かしているのかが分かるアカウントのIDを求めている。
/// HTTPライブラリの既定の値やブラウザを装った値は拒まれる。
///
/// 名前の後ろには`/`とバージョンを付ける。
/// 名前だけにして括弧を続けた`blue-prompt (user #1)`の形は、
/// danbooruの手前で403として弾かれることを実際に確かめている。
/// このプログラムは配布しないのでバージョンに意味は無く、Nixのパッケージと同じ0.0.0を書く。
let userAgent (userId: int) : string =
    $"blue-prompt/0.0.0 (user #%d{userId}; +%s{projectUrl})"

/// 認証情報とUser-Agentを持たせた接続。
/// 使い終わったら破棄する。
type Client internal (http: HttpClient, endpoint: Endpoint) =
    member internal _.Http: HttpClient = http
    member internal _.Endpoint: Endpoint = endpoint

    interface IDisposable with
        member _.Dispose() : unit = http.Dispose()

/// パスとクエリのパラメータからURLを組み立てる。
let private requestUri
    (endpoint: Endpoint)
    (path: string)
    (parameters: (string * string) list)
    : Uri =
    let query =
        parameters
        |> List.map (fun (key, value) ->
            $"%s{Uri.EscapeDataString key}=%s{Uri.EscapeDataString value}")
        |> String.concat "&"

    match query with
    | Str.NullOrEmpty -> Uri(endpoint.BaseUri, path)
    | Str.NonEmpty query -> Uri(endpoint.BaseUri, $"%s{path}?%s{query}")

/// JSONを取得してレコードとして読む。
/// 成功しなかった応答は、本文を読まずに状態コードだけを添えて失敗にする。
let private getJson<'T> (http: HttpClient) (uri: Uri) : Task<'T> =
    task {
        use! response = http.GetAsync uri

        if not response.IsSuccessStatusCode then
            raise (RequestError(uri, int<Net.HttpStatusCode> response.StatusCode))

        let! json = response.Content.ReadAsStringAsync()
        return JsonSerializer.Deserialize<'T>(json, serializerOptions)
    }

/// 認証情報とUser-Agentを持たせた接続を作る。
/// 認証はHTTPのBasic認証で、アカウントの名前とAPIキーを送る。
/// ここではリクエストを送らないので、認証情報が誤っていても、分かるのは最初に取得した時になる。
let connect (endpoint: Endpoint) (credential: Credential) : Client =
    let http = new HttpClient()

    let token =
        Convert.ToBase64String(Encoding.UTF8.GetBytes $"%s{credential.Login}:%s{credential.ApiKey}")

    http.DefaultRequestHeaders.Authorization <- AuthenticationHeaderValue("Basic", token)

    // 値には括弧や`#`が入るので、製品名とバージョンの並びとしての検証は通さない。
    http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", userAgent credential.UserId)
    |> ignore

    new Client(http, endpoint)

/// 絞り込むタグの種類。generalは見た目や状況を表す一般のタグで、
/// 作品名やキャラクター名や作者名のタグを含まない。
[<Literal>]
let private generalCategory = "general"

/// 検索クエリに一致する投稿で、一緒に付いていることの多い一般のタグを、頻度の高い順に取る。
/// 検索クエリは投稿の検索と同じ書き方で、`-`を前に付けたタグは除外になる。
/// 除外するタグも検索に使えるタグの数に数えられる。
/// 取るタグの数は1000まで。
/// 続けて呼んでもリクエストの間隔が空くように、応答を受け取った後に待ってから返す。
let relatedTags (client: Client) (query: string) (limit: int) : Task<RelatedTags> =
    task {
        let uri =
            requestUri
                client.Endpoint
                "related_tag.json"
                [ "search[query]", query
                  "search[category]", generalCategory
                  "limit", string<int> limit ]

        let! result = getJson<RelatedTags> client.Http uri
        do! Task.Delay client.Endpoint.Interval
        return result
    }
