/// webページのスナップショットの取得と読み出し。
///
/// 生成はネットワークへ取りに行かず、ローカルに置いたスナップショットのHTMLだけを読む。
/// ページを取りに行くのは、スナップショットを更新する時だけにする。
/// 変換の作りを直している間にwikiが編集されても生成物の差分に混ざらず、
/// 差分が変換の違いなのか内容の違いなのかを見分けられる。
/// 同じページを何度も変換し直しても、wikiruへ余計な負担を掛けない。
///
/// 読み出したページはパース済みのDOMとして呼び出し側の関数へ渡す。
/// AngleSharpのローダーで取得するためJavaScriptは実行しない。
/// wikiruはJavaScriptを実行しなくても最終的なMarkdownが変わらないことを確かめてある。
/// 描画にJavaScriptが要るサイトを扱う時は、この取得の層を差し替える必要がある。
module BluePrompt.Page

open System
open System.IO
open System.Security.Cryptography
open System.Text
open System.Text.Json
open System.Threading
open System.Threading.Tasks
open AngleSharp
open AngleSharp.Dom
open AngleSharp.Io
open Polly
open Polly.Retry
open Singulink.IO

/// HTTPステータスが成功以外だった時のURLとステータスコード。
/// 接続拒否やDNS解決失敗などでレスポンス自体を得られなかった取得失敗は、
/// 空ドキュメントの検知で写像したstatus=0として現れる。
exception FetchError of url: Uri * status: int with
    override this.Message =
        match this.status with
        | 0 -> $"取得できませんでした: %s{this.url.AbsoluteUri}"
        | status -> $"HTTP %d{status}で取得できませんでした: %s{this.url.AbsoluteUri}"

/// スナップショットがまだ作られていない時のディレクトリ。
exception SnapshotNotFound of directory: IAbsoluteDirectoryPath with
    override this.Message =
        $"wikiruのスナップショットがありません: %s{this.directory.PathDisplay}"
        + "\nblue-prompt wikiru refreshで取得してください"

/// 取り直しで書き込もうとしたディレクトリが、空でもスナップショットでもない時のディレクトリ。
/// 環境変数で置き場所の親や作業ツリーを指した時に、その中身を消したり索引を混ぜたりしないように止める。
exception SnapshotDirectoryUnexpected of directory: IAbsoluteDirectoryPath with
    override this.Message =
        $"スナップショットではないディレクトリなので書き込みません: %s{this.directory.PathDisplay}"
        + "\n全てのページの取り直しはこのディレクトリを丸ごと入れ替えるので、スナップショットだけを置くディレクトリを指してください"

/// スナップショットの索引を読めない時のファイルと理由。
/// 索引の形が変わった後に、古い形のスナップショットを読むと起きる。
exception SnapshotIndexUnreadable of file: IAbsoluteFilePath * reason: string with
    override this.Message =
        $"wikiruのスナップショットの索引を読めません: %s{this.file.PathDisplay}: %s{this.reason}"
        + "\nblue-prompt wikiru refreshで取得し直してください"

/// スナップショットに読もうとしたページが無い時のURL。
/// 新しい生徒をマニフェストへ足した直後のように、まだ取得していないページを読むと起きる。
/// 無いページだけを取りに行くと、生成の途中で一部のページだけが新しくなるので、取りに行かずに止める。
exception SnapshotPageMissing of url: Uri with
    override this.Message =
        $"wikiruのスナップショットにページがありません: %s{this.url.AbsoluteUri}"
        + "\nblue-prompt wikiru refresh --page <ページ名>で取得してください"

/// スナップショットの索引とHTMLのファイルが食い違っている時のURLとファイル。
/// 手で消したなど、このプログラムが作らない状態なので、推し量って続けずに止める。
exception SnapshotBroken of url: Uri * file: IAbsoluteFilePath with
    override this.Message =
        $"wikiruのスナップショットが壊れています: %s{this.url.AbsoluteUri}のファイル%s{this.file.PathDisplay}がありません"
        + "\nblue-prompt wikiru refreshで取得し直してください"

/// リトライで解決しうる一時的な失敗かどうか。
/// status=0はレスポンス自体を得られなかった接続失敗で、
/// 一瞬のネットワーク断やDNSの不調なら時間を置くと成功しうる。
/// 408と429と5xxもサーバ側の一時的な状態なので同様。
/// それ以外の4xxはリクエスト自体の問題なので、やり直しても結果は変わらない。
let private isTransientStatus (status: int) : bool =
    status = 0 || status = 408 || status = 429 || 500 <= status

/// 一時的な取得失敗を、delaysを前から順に待ちながらやり直すパイプライン。
/// delaysの長さがやり直し回数の上限で、尽きた後の失敗はそのまま呼び出し元へ届く。
/// Pollyのやり直しは1回以上を求めるため、delaysが空ならやり直さないパイプラインにする。
let private retryPipeline (delays: TimeSpan list) : ResiliencePipeline =
    match Array.ofList delays with
    | [||] -> ResiliencePipeline.Empty
    | delays ->
        ResiliencePipelineBuilder()
            .AddRetry(
                RetryStrategyOptions(
                    ShouldHandle =
                        (fun arguments ->
                            match arguments.Outcome.Exception with
                            | FetchError(_, status) -> ValueTask<bool>(isTransientStatus status)
                            | _ -> ValueTask<bool> false),
                    MaxRetryAttempts = delays.Length,
                    DelayGenerator =
                        fun arguments ->
                            ValueTask<Nullable<TimeSpan>>(Nullable delays[arguments.AttemptNumber])
                )
            )
            .Build()

/// 一時的な取得失敗をやり直すまでの待ち時間の既定値。
/// 前から順に使う指数バックオフで、長さの3回が既定のやり直し回数の上限。
/// wikiruのたまの不調をやり過ごせて、
/// 本当の障害では待ち合わせの合計が数秒台で諦める長さにしている。
let defaultRetryDelays: TimeSpan list =
    [ TimeSpan.FromSeconds 1.0; TimeSpan.FromSeconds 2.0; TimeSpan.FromSeconds 4.0 ]

/// スナップショットを更新する時に、同時に取りに行くページの数。
/// wikiru側の負荷は1台のPCから送る量では誤差だが、
/// 無駄に並べても利益が無いため、常識的な数に収める。
[<Literal>]
let downloadParallelism: int = 16

/// 取得と読み出しのしかた。
type Settings =
    {
        /// 一時的な取得失敗をやり直すまでの待ち時間。
        /// 前から順に使い、長さがやり直し回数の上限になる。
        RetryDelays: TimeSpan list
        /// スナップショットを置くディレクトリ。
        Snapshot: IAbsoluteDirectoryPath
    }

/// スナップショットを置くディレクトリを上書きする環境変数の名前。
[<Literal>]
let snapshotDirectoryVariable = "BLUE_PROMPT_WIKIRU_SNAPSHOT"

/// スナップショットを置くディレクトリ。
/// 環境変数で指していればそこを、無ければXDG Base Directoryのキャッシュの下を使う。
/// スナップショットはwikiruのHTMLの原文なので、リポジトリへは置かない。
/// 公開リポジトリでwikiの原文を配ることになり、事実だけを扱う方針とぶつかるため。
/// 相対パスはコマンドライン引数と同じくカレントディレクトリを基準にする。
let private snapshotDirectory () : IAbsoluteDirectoryPath =
    match Environment.GetEnvironmentVariable snapshotDirectoryVariable with
    | Str.NonEmpty directory -> Paths.resolveDirectory directory
    | Str.NullOrEmpty ->
        let cacheHome =
            match Environment.GetEnvironmentVariable "XDG_CACHE_HOME" with
            | Str.NonEmpty directory -> Paths.resolveDirectory directory
            | Str.NullOrEmpty ->
                Paths.resolveDirectory (
                    Environment.GetFolderPath Environment.SpecialFolder.UserProfile
                )
                + Paths.parseRelativeDirectory ".cache"

        cacheHome + Paths.parseRelativeDirectory "blue-prompt/wikiru"

/// 既定の取得と読み出しのしかた。
/// 環境変数を読むのはここだけにして、
/// テストがプロセス全体の環境を書き換えずにスナップショットの置き場所を選べるようにする。
let defaultSettings () : Settings =
    { RetryDelays = defaultRetryDelays
      Snapshot = snapshotDirectory () }

/// 取得に使う共有の設定。
/// スキーム制限は二段で成り立っている。
/// 初回リクエストはdownloadの明示的なガードが検査し、
/// ローダーが自動追跡するリダイレクトの先は、
/// DefaultHttpRequesterがhttpとhttpsしか扱わないことで担保される。
/// LoaderOptions.Filterは初回リクエストにしか適用されず、
/// 明示的なガードと重複して全リクエストを検査しているような誤解を招くだけなので使わない。
/// FileRequesterなどのrequesterを追加するとリダイレクト先の担保が崩れる点に注意。
/// 制限しているのはスキームだけで宛先ホストは制限していないため、
/// リダイレクトで内部ホストへ誘導される余地は残るが、
/// 取得先をユーザ自身が指定するローカルCLIの脅威モデルでは許容する。
/// img/iframe/cssなどのリソースの追加取得をしないことは、
/// AngleSharpの既定値が将来変わっても影響を受けないように明示する。
/// リクエスタごと共有することで、呼び出しごとの生成コストと接続の作り直しを避ける。
let private configuration =
    Configuration.Default.WithDefaultLoader(LoaderOptions(IsResourceLoadingEnabled = false))

/// 取得した文書がエラー応答でも空でもないことを確かめる。
/// HTTPステータスが成功以外の場合と、応答を得られなかった場合にFetchErrorを送出する。
let private ensureFetched (url: Uri) (document: IDocument) : unit =
    // ステータス検査を空ドキュメントの検知より先に行うことで、
    // ボディ無しの404のような本文が空のエラー応答を本来のステータスで報告する。
    let status = int document.StatusCode

    if status < 200 || 300 <= status then
        raise (FetchError(url = url, status = status))

    // AngleSharpのローダーは接続拒否やDNS解決失敗でも例外を投げず、
    // status=200の空ドキュメントを返すため、ステータス検査を素通りする。
    // 素通りすると空のHTMLが正常な取得として流れてしまうので、
    // ソースが空のドキュメントを取得失敗としてstatus=0のFetchErrorへ写像する。
    // 成功ステータスで本文が完全に空の応答も同じ姿になるが、
    // 読めるものが無い点は取得失敗と変わらない。
    // Source.Textはページ全体の文字列を毎回新規生成するため、O(1)のLengthで判定する。
    if document.Source.Length = 0 then
        raise (FetchError(url = url, status = 0))

/// URLのHTMLの原文を取得する。
/// 文字コードの判定とリダイレクトの追跡はローダーがHTML仕様に沿って行う。
/// 一時的な取得失敗はdelaysの間隔でリトライしてから諦める。
/// HTTPステータスが成功以外の場合と取得自体の失敗(status=0)はFetchErrorを、
/// http/https以外のスキームにはArgumentExceptionを送出する。
/// file:等によるローカル読み出しを防ぐため、スキームはhttpとhttpsに限定する。
/// スキームの検査はやり直しても結果が変わらないため、リトライの外で1回だけ行う。
/// ブラウジングコンテキストは開いているドキュメントを持つ状態機械なので、
/// 共有せず呼び出しごとに作って破棄する。
/// 原文と一緒に、リダイレクトを追った後の文書のURLを返す。
let private download (delays: TimeSpan list) (url: Uri) : Task<Uri * string> =
    task {
        if url.Scheme <> Uri.UriSchemeHttp && url.Scheme <> Uri.UriSchemeHttps then
            raise (ArgumentException($"http/https以外のスキームは扱えません: %O{url}", nameof url))

        return!
            (retryPipeline delays)
                .ExecuteAsync(fun (_: CancellationToken) ->
                    ValueTask<Uri * string>(
                        task {
                            use context = BrowsingContext.New configuration
                            use! document = context.OpenAsync url.AbsoluteUri
                            ensureFetched url document
                            return Uri document.Url, document.Source.Text
                        }
                    ))
                .AsTask()
    }

/// 取得した1ページ。スナップショットへ書く前の、メモリの上の形。
type private Downloaded =
    {
        /// 要求したURL。スナップショットはこのURLで引く。
        Url: Uri
        /// リダイレクトを追った後の文書のURL。
        Address: Uri
        FetchedAt: DateTimeOffset
        Html: string
    }

/// スナップショットに含まれる1ページ。
type SnapshotPage =
    {
        /// 要求したURL。スナップショットはこのURLで引く。
        Url: string
        /// リダイレクトを追った後の文書のURL。
        /// 読み出す時はこれを文書のアドレスにして、相対リンクを取得した時と同じ基準で解決する。
        Address: string
        /// 取得した時刻。
        FetchedAt: DateTimeOffset
    }

/// スナップショットの索引。どのURLをいつ取得したかを持つ。
/// HTMLのファイル名はURLのハッシュで、名前からはどのページなのか分からないため、
/// いつ時点の内容なのかを表示したり、壊れていないかを確かめたりするのにこれを使う。
type SnapshotIndex = { Pages: SnapshotPage list }

/// スナップショットの索引のファイル。
let private indexFile (directory: IAbsoluteDirectoryPath) : IAbsoluteFilePath =
    directory + Paths.parseRelativeFile "index.json"

/// URLのHTMLを置くファイル。
/// ページ名をパーセントエンコードしたURLはファイル名の長さの上限を超えうるため、
/// URLのハッシュを名前にする。
let private htmlFile (directory: IAbsoluteDirectoryPath) (url: Uri) : IAbsoluteFilePath =
    let hash =
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes url.AbsoluteUri))

    directory + Paths.parseRelativeFile (hash + ".html")

/// 書きかけのファイルを読み手に見せないように、別名で書き終えてから置き換える。
let private writeAtomically (path: IAbsoluteFilePath) (content: string) : Task<unit> =
    task {
        let temporary =
            path.ParentDirectory + Paths.parseRelativeFile (Path.GetRandomFileName())

        do! File.WriteAllTextAsync(temporary.PathExport, content)
        temporary.MoveTo(path, true)
    }

/// スナップショットの索引を読む。索引が無ければスナップショットが無いものとしてSnapshotNotFoundで止める。
let private readIndex (directory: IAbsoluteDirectoryPath) : Task<SnapshotIndex> =
    task {
        let path = indexFile directory

        if not path.Exists then
            raise (SnapshotNotFound directory)

        let! json = File.ReadAllTextAsync path.PathExport

        // 索引の形を変えた後に古い形の索引を読むと、ここで読めなくなる。
        // 推し量って読み替えずに、取り直しを促して止める。
        try
            return JsonCodec.deserialize<SnapshotIndex> json
        with :? JsonException as error ->
            return raise (SnapshotIndexUnreadable(path, error.Message))
    }

/// 取得したページを、索引の並びが安定するようにURLの順へ並べて索引を書く。
let private writeIndex (directory: IAbsoluteDirectoryPath) (pages: SnapshotPage list) : Task<unit> =
    writeAtomically
        (indexFile directory)
        (JsonCodec.serialize { Pages = pages |> List.sortBy _.Url })

/// URLの並びを同時実行数を絞って取得し、入力の並びで返す。
/// 失敗したページがあれば新しい取得を始めず、そのページの失敗をそのまま送出する。
let private downloadAll (settings: Settings) (urls: Uri list) : Task<Downloaded list> =
    task {
        let urls = urls |> List.distinctBy _.AbsoluteUri |> Array.ofList
        let results = Array.zeroCreate urls.Length

        do!
            Parallel.ForEachAsync(
                seq { 0 .. urls.Length - 1 },
                ParallelOptions(MaxDegreeOfParallelism = downloadParallelism),
                fun index _ ->
                    ValueTask(
                        task {
                            let url = urls[index]
                            let! address, html = download settings.RetryDelays url

                            results[index] <-
                                { Url = url
                                  Address = address
                                  FetchedAt = DateTimeOffset.Now
                                  Html = html }
                        }
                    )
            )

        return List.ofArray results
    }

/// 取得したページをdirectoryへHTMLとして書き、索引の要素を返す。
let private store
    (directory: IAbsoluteDirectoryPath)
    (pages: Downloaded list)
    : Task<SnapshotPage list> =
    task {
        directory.Create()

        for page in pages do
            do! writeAtomically (htmlFile directory page.Url) page.Html

        return
            pages
            |> List.map (fun page ->
                { Url = page.Url.AbsoluteUri
                  Address = page.Address.AbsoluteUri
                  FetchedAt = page.FetchedAt })
    }

/// 取り直しで書き込むディレクトリが、まだ無いか、空か、索引を持つスナップショットであることを確かめる。
/// そうでなければSnapshotDirectoryUnexpectedで止める。
/// 丸ごとの取り直しだけでなくページだけの取り直しにも掛ける。
/// ページだけの取り直しが無関係なディレクトリへ索引を置くと、
/// 次の丸ごとの取り直しがそこをスナップショットと見なして中身ごと消すためである。
let private ensureSnapshotDirectory (snapshot: IAbsoluteDirectoryPath) : unit =
    if
        snapshot.Exists
        && not (indexFile snapshot).Exists
        && not (Seq.isEmpty (snapshot.GetChildEntries()))
    then
        raise (SnapshotDirectoryUnexpected snapshot)

/// 既存のスナップショットをpreviousへ退けて、stagingを入れ替わりに置き、previousを消す。
/// 退けた後の置き換えに失敗すると、スナップショットが無い状態で終わるので、
/// previousを元の名前へ戻してから失敗を伝える。
/// 置き換えた後は更新が済んでいるので、previousを消せなくても警告に留める。
/// 失敗として報告すると、取り直しをやり直す必要があるように見えてしまう。
let private swapIn
    (snapshot: IAbsoluteDirectoryPath)
    (staging: IAbsoluteDirectoryPath)
    (previous: IAbsoluteDirectoryPath)
    : unit =
    Directory.Move(snapshot.PathExport, previous.PathExport)

    try
        Directory.Move(staging.PathExport, snapshot.PathExport)
    with _ ->
        Directory.Move(previous.PathExport, snapshot.PathExport)
        reraise ()

    try
        previous.Delete(recursive = true)
    with error ->
        eprintfn $"前のスナップショットを消せませんでした: %s{previous.PathDisplay}: %s{error.Message}"

/// スナップショットを、urlsのページだけを持つものへ丸ごと取り直す。
/// 全てのページを一時ディレクトリへ取り終えてから入れ替えるので、
/// 取得や入れ替えに失敗しても古いスナップショットがそのまま残り、古いページと新しいページが混ざらない。
/// 入れ替えた後に古いスナップショットを消せなかった時は、警告を出して成功にする。
/// urlsに無いページは、入れ替えでスナップショットから消える。
/// 入れ替えるディレクトリが空でもスナップショットでもなければ、
/// 取りに行く前にSnapshotDirectoryUnexpectedで止める。
let refreshAll (settings: Settings) (urls: Uri list) : Task<unit> =
    task {
        let snapshot = settings.Snapshot
        ensureSnapshotDirectory snapshot
        snapshot.ParentDirectory.Create()

        let sibling (suffix: string) =
            snapshot.ParentDirectory
            + Paths.parseRelativeDirectory
                $"%s{snapshot.Name}.%s{suffix}-%s{Path.GetRandomFileName()}"

        let staging = sibling "staging"

        try
            let! pages = downloadAll settings urls
            let! index = store staging pages
            do! writeIndex staging index

            if snapshot.Exists then
                swapIn snapshot staging (sibling "previous")
            else
                Directory.Move(staging.PathExport, snapshot.PathExport)
        finally
            if staging.Exists then
                staging.Delete(recursive = true)
    }

/// スナップショットのうちurlsのページだけを取り直す。他のページはそのまま残す。
/// 新しい生徒をマニフェストへ足した時のように、一部のページだけを足したり更新したりするために使う。
/// 全てのページを取り終えてから書き込むので、取得に失敗すればスナップショットは変わらない。
/// スナップショットがまだ無ければ、urlsのページだけを持つものとして作る。
/// 書き込むディレクトリが空でもスナップショットでもなければ、
/// 取りに行く前にSnapshotDirectoryUnexpectedで止める。
let refreshPages (settings: Settings) (urls: Uri list) : Task<unit> =
    task {
        let snapshot = settings.Snapshot
        ensureSnapshotDirectory snapshot

        let! previous =
            if (indexFile snapshot).Exists then
                readIndex snapshot
            else
                Task.FromResult { Pages = [] }

        let! pages = downloadAll settings urls
        let! updated = store snapshot pages
        let updatedUrls = updated |> List.map _.Url |> Set.ofList

        let kept =
            previous.Pages
            |> List.filter (fun page -> not (Set.contains page.Url updatedUrls))

        do! writeIndex snapshot (kept @ updated)
    }

/// スナップショットを読んでいることを知らせ済みかどうか。0が未通知。
let mutable private snapshotAnnounced = 0

/// スナップショットを読んでいることと、いつ時点の内容なのかを、プロセスで1回だけ標準エラーへ知らせる。
/// 生成物はwikiの今の内容ではなくスナップショットの時点の内容なので、
/// 更新を取り込んだつもりで古い内容をコミットしないようにする。
let private announceSnapshot (directory: IAbsoluteDirectoryPath) (index: SnapshotIndex) : unit =
    if Interlocked.Exchange(&snapshotAnnounced, 1) = 0 then
        let span =
            match index.Pages |> List.map _.FetchedAt with
            | [] -> "ページ無し"
            | times ->
                let format (time: DateTimeOffset) = time.ToString "yyyy-MM-dd HH:mm"
                $"取得: %s{format (List.min times)}から%s{format (List.max times)}"

        eprintfn $"wikiruのスナップショットを読みます: %s{directory.PathDisplay} (%s{span})"

/// スナップショットからURLのページを読み、パース済みDOMをactionへ渡してその結果を返す。
/// ネットワークへは取りに行かない。
/// スナップショットが無ければSnapshotNotFoundを、ページが無ければSnapshotPageMissingを、
/// 索引にあるのにファイルが無ければSnapshotBrokenを送出する。
/// DOMは読むたびに作って破棄するので、actionの外へ持ち出さず、要る値だけを取り出して返す。
let readWith (settings: Settings) (url: Uri) (action: IDocument -> 'T) : Task<'T> =
    task {
        let snapshot = settings.Snapshot
        let! index = readIndex snapshot
        announceSnapshot snapshot index

        let page =
            match index.Pages |> List.tryFind (fun page -> page.Url = url.AbsoluteUri) with
            | Some page -> page
            | None -> raise (SnapshotPageMissing url)

        let path = htmlFile snapshot url

        if not path.Exists then
            raise (SnapshotBroken(url, path))

        let! html = File.ReadAllTextAsync path.PathExport
        use context = BrowsingContext.New configuration

        // 文字列で渡した本文には応答ヘッダの文字コードが無いため、
        // ページのmetaに頼らずに済むように明示する。
        // リダイレクトを追った後のURLを文書のアドレスにして、相対リンクを取得した時と同じく解決する。
        use! document =
            context.OpenAsync(fun (response: VirtualResponse) ->
                response
                    .Content(html)
                    .Address(Uri page.Address)
                    .Header("Content-Type", "text/html; charset=utf-8")
                |> ignore)

        return action document
    }

/// readWithを既定の読み出しのしかたで呼ぶ。
let read (url: Uri) (action: IDocument -> 'T) : Task<'T> =
    readWith (defaultSettings ()) url action
