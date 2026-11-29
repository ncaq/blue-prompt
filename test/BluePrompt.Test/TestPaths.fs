/// テストが使うファイルシステムのパス。
module BluePrompt.Test.TestPaths

open System.IO
open Singulink.IO
open BluePrompt

/// テストごとに別の、まだ作られていない一時ディレクトリのパス。
let temporaryDirectory () : IAbsoluteDirectoryPath =
    DirectoryPath.GetTemp()
    + Paths.parseRelativeDirectory (Path.GetRandomFileName())

/// テストごとに別の、まだ作られていない一時ファイルのパス。
let temporaryFile () : IAbsoluteFilePath =
    DirectoryPath.GetTemp() + Paths.parseRelativeFile (Path.GetRandomFileName())

/// 読み書きはせず、失敗の報告にどのファイルなのかを添えるためだけに渡すパス。
/// 文字列を読むだけの関数のテストが、実在しないファイルの名前を出どころとして渡すのに使う。
let fakeFile (name: string) : IAbsoluteFilePath =
    DirectoryPath.GetTemp() + Paths.parseRelativeFile name
