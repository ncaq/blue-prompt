/// 生成器がリポジトリの外へ置くデータの場所。
/// 取り直せば得られるものは、wikiruのスナップショットと同じくリポジトリへは置かず、
/// XDG Base Directoryのキャッシュの下に置く。
module BluePrompt.Appearance.Generator.Cache

open System
open Singulink.IO
open BluePrompt

/// データを置くディレクトリ。
/// variableの環境変数で指していればそこを、無ければキャッシュの下の`blue-prompt/<name>`を使う。
let directory (variable: string) (name: string) : IAbsoluteDirectoryPath =
    match Environment.GetEnvironmentVariable variable with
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

        cacheHome + Paths.parseRelativeDirectory $"blue-prompt/%s{name}"
