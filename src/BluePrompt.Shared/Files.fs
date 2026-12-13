/// ファイルの中身の読み書きと、ディレクトリの中の列挙。
/// パスの読み込みはPathsが持ち、ここは型の付いたパスを受け取るだけにする。
module BluePrompt.Files

open System
open System.IO
open System.Threading.Tasks
open Singulink.IO

/// 親ディレクトリを作ってから、ファイルへ文字列を書き出す。
let writeText (path: IAbsoluteFilePath) (content: string) : Task<unit> =
    task {
        path.ParentDirectory.Create()
        do! File.WriteAllTextAsync(path.PathExport, content)
    }

/// 1つのディレクトリにある項目を、名前の順の一覧にする。
/// ファイルシステムが返す順は決まっていないため、処理の順序と出力が実行ごとにぶれないように並べる。
let sortedByName (paths: 'Path seq when 'Path :> IPath) : 'Path list =
    paths
    |> Seq.sortWith (fun x y -> String.CompareOrdinal(x.Name, y.Name))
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
