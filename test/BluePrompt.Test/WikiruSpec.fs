module BluePrompt.Test.WikiruSpec

open System
open Xunit
open BluePrompt

[<Fact>]
let ``pageUriはページ名をパーセントエンコードしたURLを組み立てる`` () =
    Assert.Equal(
        "https://bluearchive.wikiru.jp/?%E3%82%AD%E3%83%A3%E3%83%A9%E5%91%BC%E7%A7%B0%E8%A1%A8",
        (Wikiru.pageUri "キャラ呼称表").AbsoluteUri
    )

/// 出典のURLと、そこから組み立てる出典の表記。
let private sourceHeaders: (string * string) list =
    [ // リンクにはURLをそのまま使い、表示するページ名はデコードで復元する。
      "https://bluearchive.wikiru.jp/?%E3%83%A6%E3%82%A6%E3%82%AB",
      "出典: [ユウカ - ブルーアーカイブ(ブルアカ)攻略有志Wiki]"
      + "(https://bluearchive.wikiru.jp/?%E3%83%A6%E3%82%A6%E3%82%AB)\n\n"
      // ページ名を復元できないURLでも、表示名が空欄にならないようにURL全体を使う。
      "https://bluearchive.wikiru.jp/",
      "出典: [https://bluearchive.wikiru.jp/ - ブルーアーカイブ(ブルアカ)攻略有志Wiki]"
      + "(https://bluearchive.wikiru.jp/)\n\n" ]

[<Fact>]
let ``sourceHeaderは出典のリンクを組み立てる`` () =
    Assert.Equal<string list>(
        sourceHeaders |> List.map snd,
        sourceHeaders |> List.map (fun (url, _) -> Wikiru.sourceHeader (Uri url))
    )
