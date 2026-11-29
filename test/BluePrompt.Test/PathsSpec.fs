module BluePrompt.Test.PathsSpec

open Singulink.IO
open Xunit
open BluePrompt

[<Fact>]
let ``利用者が渡したディレクトリの遡る相対パスはカレントディレクトリを基準に解決される`` () =
    // `--root ..`のように利用者が渡すパスは、プログラムの中の相対パスと違って`..`を許す。
    Assert.Equal(
        DirectoryPath.GetCurrent().ParentDirectory + Paths.parseRelativeDirectory "x",
        Paths.resolveDirectory "../x"
    )

[<Fact>]
let ``利用者が渡したファイルの遡る相対パスはカレントディレクトリを基準に解決される`` () =
    Assert.Equal(
        DirectoryPath.GetCurrent().ParentDirectory + Paths.parseRelativeFile "x.md",
        Paths.resolveFile "../x.md"
    )
