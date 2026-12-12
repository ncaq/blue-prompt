module BluePrompt.Test.DanbooruSpec

open System
open System.Threading.Tasks
open WireMock.ResponseBuilders
open WireMock.Server
open Xunit
open BluePrompt.Appearance.Generator.Danbooru
open BluePrompt.Test

/// テストで使う認証情報。
let private credential: Credential =
    { Login = "sensei"
      UserId = 42
      ApiKey = "key" }

/// テストのサーバを向いた、待ち時間の無い接続先。
let private endpoint (server: WireMockServer) : Endpoint =
    { BaseUri = MockServer.baseUri server
      Interval = TimeSpan.Zero }

/// 関連タグの応答。danbooruが返す形から、読む欄と読まない欄を抜き出したもの。
[<Literal>]
let private relatedTagsJson =
    """
{
  "query": "yuuka_(track)_(blue_archive)",
  "post_count": 1234,
  "tag": null,
  "related_tags": [
    {
      "tag": {"id": 1, "name": "ponytail", "post_count": 900000, "category": 0},
      "frequency": 0.75,
      "cosine_similarity": 0.01
    },
    {
      "tag": {"id": 2, "name": "buruma", "post_count": 60000, "category": 0},
      "frequency": 0.5,
      "cosine_similarity": 0.02
    }
  ],
  "wiki_page_tags": []
}
"""

/// どのリクエストにも関連タグの応答を返すサーバを立てる。
let private serve () : WireMockServer =
    MockServer.serve (
        Response.Create().WithHeader("Content-Type", "application/json").WithBody relatedTagsJson
    )

/// サーバが最初に受け取ったリクエストのヘッダの値。
let private headerOf (server: WireMockServer) (name: string) : string =
    let entry = server.LogEntries |> Seq.head
    entry.RequestMessage.Headers[name] |> Seq.head

[<Fact>]
let ``関連タグを頻度の付いたレコードとして読む`` () : Task<unit> =
    task {
        use server = serve ()
        use client = connect (endpoint server) credential
        let! result = relatedTags client "yuuka_(track)_(blue_archive)" 100

        Assert.Equal(
            { Query = "yuuka_(track)_(blue_archive)"
              PostCount = 1234
              RelatedTags =
                [ { Tag =
                      { Name = "ponytail"
                        PostCount = 900000 }
                    Frequency = 0.75 }
                  { Tag = { Name = "buruma"; PostCount = 60000 }
                    Frequency = 0.5 } ] },
            result
        )
    }

[<Fact>]
let ``検索クエリと一般のタグへの絞り込みと件数を送る`` () : Task<unit> =
    task {
        use server = serve ()
        use client = connect (endpoint server) credential
        // 除外を含む検索クエリも、そのまま1つのパラメータとして送る。
        let query = "yuuka_(blue_archive) -yuuka_(track)_(blue_archive)"
        let! _ = relatedTags client query 300
        let request = server.LogEntries |> Seq.head
        Assert.Equal("/related_tag.json", request.RequestMessage.Path)

        // WireMockは角括弧の入ったパラメータの名前を辞書へ分けて持たないので、
        // クエリの全体をパーセントエンコードを解いた文字列で見比べる。
        Assert.Equal(
            $"?search[query]=%s{query}&search[category]=general&limit=300",
            Uri.UnescapeDataString (Uri request.RequestMessage.Url).Query
        )
    }

[<Fact>]
let ``認証情報と、アカウントのIDを添えたUser-Agentを送る`` () : Task<unit> =
    task {
        use server = serve ()
        use client = connect (endpoint server) credential
        let! _ = relatedTags client "yuuka_(blue_archive)" 100

        // Basic認証の値は「sensei:key」をBase64にしたもの。
        Assert.Equal("Basic c2Vuc2VpOmtleQ==", headerOf server "Authorization")

        Assert.Equal(
            "blue-prompt/0.0.0 (user #42; +https://github.com/ncaq/blue-prompt)",
            headerOf server "User-Agent"
        )
    }

[<Fact>]
let ``成功しなかった応答は状態コードを添えて止まる`` () : Task<unit> =
    task {
        use server = MockServer.serve (Response.Create().WithStatusCode 401)
        use client = connect (endpoint server) credential

        let uri =
            Uri(
                MockServer.baseUri server,
                "related_tag.json?search%5Bquery%5D=halo&search%5Bcategory%5D=general&limit=1"
            )

        do! Expect.raisesAsync (RequestError(uri, 401)) (fun () -> relatedTags client "halo" 1)
    }
