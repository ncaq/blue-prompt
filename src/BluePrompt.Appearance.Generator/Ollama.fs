/// Ollamaで動くローカルのモデルに、画像を見せて文章を書かせる。
/// 使うのはチャットのAPIの、画像を1枚添えた1往復だけ。
///
/// リクエストとレスポンスは、使う欄だけを持つレコードで読み書きする。
module BluePrompt.Appearance.Generator.Ollama

open System
open System.Net.Http
open System.Text
open System.Text.Json.Serialization
open System.Threading.Tasks
open BluePrompt

/// 接続先の既定値。このマシンで動いているOllama。
let defaultBaseUri: Uri = Uri "http://localhost:11434"

/// チャットの1件のメッセージ。画像はbase64にした中身を並べる。
type private Message =
    { Role: string
      Content: string
      Images: string list }

/// モデルへ渡すオプション。
/// 出力を作った時の記録にも、そのまま残す。欄の名前はOllamaのオプションの名前に合わせる。
[<Struct>]
type Options =
    { Temperature: float
      Seed: int
      [<JsonPropertyName "num_ctx">]
      ContextLength: int
      [<JsonPropertyName "num_predict">]
      OutputLimit: int }

/// チャットのAPIへ送るボディ。
type private ChatRequest =
    { Model: string
      Messages: Message list
      Stream: bool
      Options: Options }

/// 応答のメッセージ。思考の過程は別の欄に入るので、答えの本文だけを読む。
type private ResponseMessage = { Content: string }

/// チャットのAPIの応答。
type private ChatResponse =
    {
        Message: ResponseMessage
        /// 生成を終えた理由。出力の上限で切れた時は`length`になる。
        /// 欄が無い応答も読めるように、無いことを表せる型で受ける。
        [<JsonPropertyName "done_reason">]
        DoneReason: Skippable<string>
    }

/// 失敗の応答で返ってきた時の、URLとステータスコードと応答の本文。
/// モデルの名前の誤りなどの理由は本文に入っている。
exception RequestError of url: Uri * status: int * body: string with
    override this.Message =
        $"Ollamaへの要求が失敗しました: %d{this.status} %s{this.url.AbsoluteUri}\n%s{this.body}"

/// モデルが本文を何も返さなかった時の、モデルの名前。
exception EmptyResponse of model: string with
    override this.Message = $"%s{this.model}が本文を返しませんでした。"

/// モデルの出力が上限で切れた時の、モデルの名前。
/// 同じ語を繰り返して止まらなくなった時に、こうなる。
exception TruncatedResponse of model: string with
    override this.Message = $"%s{this.model}の出力が上限で切れました。同じ語の繰り返しに陥った可能性があります。"

/// 1枚の画像について、モデルの読み込みと生成を待つ時間。
/// 生成は1件あたり10秒ほどで、モデルを入れ替える時の数十GiBの読み込みを足しても1分に収まる。
/// 応答が返らなくなった時に長く待ち続けないように、その数倍で打ち切る。
let private timeout = TimeSpan.FromMinutes 5.

/// Ollamaへ要求を送るクライアントを作る。呼び出し側が`use`で受けて閉じる。
let connect () : HttpClient = new HttpClient(Timeout = timeout)

/// コンテキストの長さ。
/// 渡すのは短い指示と画像1枚だけなので、モデルの既定よりずっと短くて足りる。
///
/// 既定の長さのままだと、KVキャッシュがVRAMをほぼ使い切っていて、
/// 画像を符号化する分のメモリを確保できずに、CUDAのメモリ不足で落ちることがあった。
/// 短く指定して、その分のVRAMを空ける。
/// 長さが変わるとOllamaはモデルを読み込み直すので、他の用途と交互に使うと読み込みが挟まる。
[<Literal>]
let private contextLength = 16384

/// 1回の出力のトークン数の上限。思考の過程も含む。
///
/// 立ち絵1枚の記述は長くても数千トークンに収まる。
/// 上限を付けないと、モデルが同じ語を繰り返して止まらなくなった時に、
/// 数万字の出力が正常な記述として返ってきた。
/// 上限で切れた出力は失敗として扱い、温度を上げてやり直す。
[<Literal>]
let private outputLimit = 8192

/// 出力が上限で切れた時に、応答の生成を終えた理由として返る値。
[<Literal>]
let private lengthReason = "length"

/// 試す順に並べた、温度と乱数の種の組。
///
/// 最初は温度を0にして、同じ入力からは同じ出力が得られるようにする。
/// 出力を見比べてプロンプトを直す時に、プロンプト以外の理由で出力が揺れないようにするため。
///
/// 温度が0のままでは、モデルが同じ語の繰り返しに陥る画像や、
/// 本文を返さない画像は、やり直しても同じ結果になる。
/// その時だけ、温度を上げて別の出力を引く。
let private attempts: Options list =
    [ 0., 0; 0.5, 1; 0.8, 2 ]
    |> List.map (fun (temperature, seed) ->
        { Temperature = temperature
          Seed = seed
          ContextLength = contextLength
          OutputLimit = outputLimit })

/// ベースURLから、文章を書かせる要求の先のURLを作る。
/// リバースプロキシの配下に置いたOllamaのように、ベースURLがパスを持つことがある。
/// `/`から始まる相対参照はそのパスを捨て、末尾が`/`ではないベースURLは最後の区切りを置き換えられるので、
/// 末尾へ`/`を補ってから、`/`で始まらない相対参照を繋ぐ。
let chatUri (baseUri: Uri) : Uri =
    let builder = UriBuilder baseUri

    if not (builder.Path.EndsWith '/') then
        builder.Path <- builder.Path + "/"

    Uri(builder.Uri, "api/chat")

/// 画像を1枚見せて、文章を1回書かせる。
let private chat
    (http: HttpClient)
    (baseUri: Uri)
    (model: string)
    (prompt: string)
    (image: byte array)
    (options: Options)
    : Task<string> =
    task {
        let url = chatUri baseUri

        let body: ChatRequest =
            { Model = model
              Messages =
                [ { Role = "user"
                    Content = prompt
                    Images = [ Convert.ToBase64String image ] } ]
              Stream = false
              Options = options }

        use content =
            new StringContent(JsonCodec.serialize body, Encoding.UTF8, "application/json")

        use! response = http.PostAsync(url, content)
        let! text = response.Content.ReadAsStringAsync()

        if not response.IsSuccessStatusCode then
            raise (RequestError(url, int response.StatusCode, text))

        let result = JsonCodec.deserialize<ChatResponse> text

        if result.DoneReason = Include lengthReason then
            raise (TruncatedResponse model)

        let answer = result.Message.Content.Trim()

        if String.IsNullOrEmpty answer then
            raise (EmptyResponse model)

        return answer
    }

/// やり直せば別の結果になり得る失敗かどうか。
/// モデルの側の失敗(繰り返しでの打ち切りなど)はサーバのエラーとして返り、本文が空のこともある。
/// モデルの名前の誤りのような要求の側の誤りは、やり直しても変わらないので含めない。
let private isRetryable (error: exn) : bool =
    match error with
    | RequestError(_, status, _) -> 500 <= status
    | EmptyResponse _
    | TruncatedResponse _ -> true
    | _ -> false

/// 画像を1枚見せて、文章を書かせる。
/// 指示と画像を、1件のメッセージとして渡す。
/// 思考の有無は指定せず、モデルの既定に任せる。
///
/// モデルの側で失敗した時は、温度を上げてやり直す。
/// 全て失敗した時は、最後の失敗をそのまま伝える。
///
/// 書けた文章と、その時のオプションを返す。
/// やり直しで書けた文章は温度が0ではないので、どの条件の出力なのかを後から確かめられるようにする。
let describeImage
    (http: HttpClient)
    (baseUri: Uri)
    (model: string)
    (prompt: string)
    (image: byte array)
    : Task<string * Options> =
    /// オプションを1つ決めて書かせて、書けた文章へそのオプションを添える。
    let write (options: Options) : Task<string * Options> =
        task {
            let! answer = chat http baseUri model prompt image options
            return answer, options
        }

    let rec attempt (remaining: Options list) : Task<string * Options> =
        task {
            match remaining with
            | [] -> return raise (EmptyResponse model)
            | [ last ] -> return! write last
            | options :: rest ->
                try
                    return! write options
                with error when isRetryable error ->
                    return! attempt rest
        }

    attempt attempts
