/// danbooruから取った関連タグのスナップショット。
/// 取りに行くのはrefreshだけで、見た目の生成はここに保存したものだけを読む。
/// 閾値や語彙を直して生成し直す間に、danbooru側の投稿の増減が差分へ混ざらないようにするため。
///
/// 何を引くのかは名前と検索クエリの組として受け取るだけで、
/// それがどの生徒のどの衣装なのかは知らない。
module BluePrompt.Appearance.Generator.DanbooruSnapshot

open System
open System.IO
open System.Threading.Tasks
open Singulink.IO
open BluePrompt

/// 引く対象1つ。
type Target =
    {
        /// 保存するファイルの名前になる、対象を見分ける名前。`yuuka-track`
        Name: string
        /// danbooruの検索クエリ。
        Query: string
    }

/// 保存する1件。
type Snapshot =
    {
        /// 取得した時刻。いつ時点の頻度なのかを後から確かめられるように持つ。
        FetchedAt: DateTimeOffset
        /// danbooruが返した関連タグ。
        Result: Danbooru.RelatedTags
    }

/// スナップショットを置くディレクトリを上書きする環境変数の名前。
[<Literal>]
let directoryVariable = "BLUE_PROMPT_DANBOORU_SNAPSHOT"

/// スナップショットを置くディレクトリ。
/// 環境変数で指していればそこを、無ければXDG Base Directoryのキャッシュの下を使う。
/// 取り直せば得られるものなので、wikiruのスナップショットと同じくリポジトリへは置かない。
let defaultDirectory () : IAbsoluteDirectoryPath =
    match Environment.GetEnvironmentVariable directoryVariable with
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

        cacheHome + Paths.parseRelativeDirectory "blue-prompt/danbooru"

/// 対象の名前からスナップショットのファイルのパスを決める。
let path (directory: IAbsoluteDirectoryPath) (name: string) : IAbsoluteFilePath =
    directory + Paths.parseRelativeFile $"%s{name}.json"

/// スナップショットを書き出す。
let write (directory: IAbsoluteDirectoryPath) (name: string) (snapshot: Snapshot) : Task<unit> =
    task {
        directory.Create()
        do! File.WriteAllTextAsync((path directory name).PathExport, JsonCodec.serialize snapshot)
    }

/// スナップショットが無かった時の、探したファイル。
exception SnapshotNotFound of file: IAbsoluteFilePath with
    override this.Message =
        $"danbooruのスナップショットがありません: %s{this.file.PathDisplay}\n"
        + "`blue-prompt-appearance refresh`で取得してください。"

/// スナップショットを読む。無ければ取りに行かずに止まる。
let read (directory: IAbsoluteDirectoryPath) (name: string) : Task<Snapshot> =
    task {
        let file = path directory name

        if not file.Exists then
            raise (SnapshotNotFound file)

        let! json = File.ReadAllTextAsync file.PathExport
        return JsonCodec.deserialize<Snapshot> json
    }

/// 1つの対象で取る関連タグの数。danbooruが返せる上限。
/// 頻度の低いタグをどこで切るかは読む側が決めるので、取れるだけ取っておく。
[<Literal>]
let private limit = 1000

/// 対象を上から順に引いて、1件ずつスナップショットへ書き出す。
/// リクエストの間隔はクライアントが空けるので、並べずに1件ずつ進める。
/// 引いた結果を返す。対象が多いと数分かかるので、1件ごとに進み具合をprogressへ伝える。
/// 途中で失敗した時は、そこまでに書いた分は残る。
let refresh
    (client: Danbooru.Client)
    (directory: IAbsoluteDirectoryPath)
    (progress: Target -> Snapshot -> unit)
    (targets: Target list)
    : Task<(Target * Snapshot) list> =
    task {
        let results = ResizeArray<Target * Snapshot>()

        for target in targets do
            let! result = Danbooru.relatedTags client target.Query limit

            let snapshot =
                { FetchedAt = DateTimeOffset.Now
                  Result = result }

            do! write directory target.Name snapshot
            progress target snapshot
            results.Add(target, snapshot)

        return List.ofSeq results
    }
