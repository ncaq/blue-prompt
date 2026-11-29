/// テストが使うファイルシステムのパス。
module BluePrompt.Test.TestPaths

open System
open System.IO
open Singulink.IO
open BluePrompt

/// テストの間だけ存在する一時ディレクトリ。
/// 相対パスと中身の組を受け取って、その通りのファイルを置いた状態で作る。
/// `use`で受けると、スコープを抜ける時に中身ごと消える。
type TemporaryDirectory(files: (string * string) list) =
    let path =
        DirectoryPath.GetTemp()
        + Paths.parseRelativeDirectory (Path.GetRandomFileName())

    do
        path.Create()

        for name, content in files do
            let file = path + Paths.parseRelativeFile name
            file.ParentDirectory.Create()
            File.WriteAllText(file.PathExport, content)

    /// 一時ディレクトリのパス。
    member _.Path: IAbsoluteDirectoryPath = path

    /// 一時ディレクトリの下のファイルのパス。
    member _.File(name: string) : IAbsoluteFilePath = path + Paths.parseRelativeFile name

    /// 一時ディレクトリの下のディレクトリのパス。
    member _.Directory(name: string) : IAbsoluteDirectoryPath =
        path + Paths.parseRelativeDirectory name

    interface IDisposable with
        member _.Dispose() = path.Delete(recursive = true)

/// 読み書きはせず、失敗の報告にどのファイルなのかを添えるためだけに渡すパス。
/// 文字列を読むだけの関数のテストが、実在しないファイルの名前を出どころとして渡すのに使う。
let fakeFile (name: string) : IAbsoluteFilePath =
    DirectoryPath.GetTemp() + Paths.parseRelativeFile name
