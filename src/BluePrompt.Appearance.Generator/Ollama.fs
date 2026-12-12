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
[<Struct>]
type private Options =
    { Temperature: float
      Seed: int
      [<JsonPropertyName "num_ctx">]
      ContextLength: int }

/// チャットのAPIへ送るボディ。
type private ChatRequest =
    { Model: string
      Messages: Message list
      Stream: bool
      Options: Options }

/// 応答のメッセージ。思考の過程は別の欄に入るので、答えの本文だけを読む。
type private ResponseMessage = { Content: string }

/// チャットのAPIの応答。
type private ChatResponse = { Message: ResponseMessage }

/// 失敗の応答で返ってきた時の、URLとステータスコードと応答の本文。
/// モデルの名前の誤りなどの理由は本文に入っている。
exception RequestError of url: Uri * status: int * body: string with
    override this.Message =
        $"Ollamaへの要求が失敗しました: %d{this.status} %s{this.url.AbsoluteUri}\n%s{this.body}"

/// モデルが本文を何も返さなかった時の、モデルの名前。
exception EmptyResponse of model: string with
    override this.Message = $"%s{this.model}が本文を返しませんでした。"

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

/// 同じ入力からは同じ出力が得られるように、乱数の種を固定して温度を0にする。
/// 出力を見比べてプロンプトを直す時に、プロンプト以外の理由で出力が揺れないようにするため。
let private options: Options =
    { Temperature = 0.
      Seed = 0
      ContextLength = contextLength }

/// 画像を1枚見せて、文章を書かせる。
/// 指示と画像を、1件のメッセージとして渡す。
/// 思考の有無は指定せず、モデルの既定に任せる。
let describeImage
    (http: HttpClient)
    (baseUri: Uri)
    (model: string)
    (prompt: string)
    (image: byte array)
    : Task<string> =
    task {
        let url = Uri(baseUri, "/api/chat")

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

        let answer = (JsonCodec.deserialize<ChatResponse> text).Message.Content.Trim()

        if String.IsNullOrEmpty answer then
            raise (EmptyResponse model)

        return answer
    }
