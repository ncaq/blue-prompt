/// 文字列からファイルシステムのパスへの読み込み。
///
/// パスはSingulink.IO.FileSystemの型で持ち、
/// 絶対か相対か、ファイルかディレクトリかを型で区別する。
/// 結合は`IAbsoluteDirectoryPath + IRelativeFilePath`のように型の合う組だけが書けるため、
/// ファイルへパスを足すことや、
/// 右辺へ絶対パスを渡して左辺が黙って捨てられる`Path.Combine`の落とし穴はコンパイルで止まる。
///
/// 文字列からの読み込みはここの関数だけを通す。
/// プログラムの中で組み立てる相対パスは`.`と`..`を持てないので、
/// ディレクトリへ相対パスを足した結果は必ずそのディレクトリの下に収まる。
/// 利用者がコマンドラインや環境変数で渡すパスは`..`を含めてよく、
/// 受け取った所でカレントディレクトリを基準に絶対パスへ解決する。
/// プログラムの中を流れるのはその絶対パスと、ここで読んだ相対パスだけになる。
module BluePrompt.Paths

open System.IO
open System.Threading.Tasks
open Singulink.IO

/// 相対パスの読み込みのオプション。Singulinkの既定の検査に、`.`と`..`の拒否を足す。
/// 既定のままでは`..`が字句的に畳まれて、足した先のディレクトリの外を指せてしまう。
let private relativeOptions: PathOptions =
    PathOptions.NoUnfriendlyNames ||| PathOptions.NoNavigation

/// 相対のファイルパスを読む。
/// 絶対パスや`.`と`..`を含むもの、ディレクトリの形のものはArgumentExceptionになる。
let parseRelativeFile (path: string) : IRelativeFilePath =
    FilePath.ParseRelative(path, relativeOptions)

/// 相対のディレクトリパスを読む。失敗の条件はparseRelativeFileと同じ。
let parseRelativeDirectory (path: string) : IRelativeDirectoryPath =
    DirectoryPath.ParseRelative(path, relativeOptions)

/// 利用者が渡したファイルのパスを絶対パスにする。
/// 相対パスはカレントディレクトリを基準に解決する。
/// `..`は許すが、ファイルシステムを見ずに字句的に畳む。
let resolveFile (path: string) : IAbsoluteFilePath =
    match FilePath.Parse path with
    | :? IAbsoluteFilePath as absolute -> absolute
    | :? IRelativeFilePath as relative -> DirectoryPath.GetCurrent() + relative
    | parsed -> invalidArg (nameof path) $"絶対パスとも相対パスとも読めません: %s{parsed.PathDisplay}"

/// 親ディレクトリを作ってから、ファイルへ文字列を書き出す。
let writeText (path: IAbsoluteFilePath) (content: string) : Task<unit> =
    task {
        path.ParentDirectory.Create()
        do! File.WriteAllTextAsync(path.PathExport, content)
    }

/// 利用者が渡したディレクトリのパスを絶対パスにする。解決のしかたはresolveFileと同じ。
let resolveDirectory (path: string) : IAbsoluteDirectoryPath =
    match DirectoryPath.Parse path with
    | :? IAbsoluteDirectoryPath as absolute -> absolute
    | :? IRelativeDirectoryPath as relative -> DirectoryPath.GetCurrent() + relative
    | parsed -> invalidArg (nameof path) $"絶対パスとも相対パスとも読めません: %s{parsed.PathDisplay}"

/// 1つのディレクトリにある項目を、名前の順の一覧にする。
/// ファイルシステムが返す順は決まっていないため、処理の順序と出力が実行ごとにぶれないように並べる。
let sortedByName (paths: 'Path seq when 'Path :> IPath) : 'Path list =
    paths
    |> Seq.sortWith (fun x y -> System.String.CompareOrdinal(x.Name, y.Name))
    |> List.ofSeq

/// ディレクトリの直下のMarkdownを、名前の順にパスと中身の組で読む。
/// 手で書く生成の入力は、まだ書いていない生徒もいるので、ディレクトリが無ければ0件にする。
let readMarkdownFiles
    (directory: IAbsoluteDirectoryPath)
    : Task<(IAbsoluteFilePath * string) list> =
    task {
        if not directory.Exists then
            return []
        else
            let paths = directory.GetChildFiles "*.md" |> sortedByName

            let! contents =
                paths
                |> List.map (fun path -> File.ReadAllTextAsync path.PathExport)
                |> Task.WhenAll

            return List.zip paths (List.ofArray contents)
    }
