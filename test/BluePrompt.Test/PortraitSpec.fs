module BluePrompt.Test.PortraitSpec

open System
open System.IO
open System.Net.Http
open System.Threading.Tasks
open WireMock.ResponseBuilders
open Xunit
open BluePrompt
open BluePrompt.Article
open BluePrompt.Appearance.Generator
open BluePrompt.Test
open BluePrompt.Test.TestPaths

/// 立ち絵とちびキャラを持つ基本情報。
/// 立ち絵がNoneなら立ち絵の欄を持たず、ちびキャラがNoneならちびキャラの項目を持たない。
let private basicWith (portrait: Uri option) (chibi: Uri option) : Costume.BasicInformation =
    { Portrait = portrait |> Option.map (fun source -> [ Image("ユウカ（体操服）.png", source) ])
      Profile =
        { Key = [ Text "名前" ]
          Value = [ Text "ユウカ（体操服）" ] }
        :: (chibi
            |> Option.map (fun source ->
                ({ Key = [ Text "ちびキャラ" ]
                   Value = [ Image("ユウカ_SD.png", source) ] }
                : Costume.Entry))
            |> Option.toList)
      Introduction = []
      Appearances = []
      Acquisition = []
      Status = []
      Equipment = []
      Supplement = [] }

/// 基本情報の節だけを持ち、その中身がcontentの衣装。
let private costumeOf (content: Costume.Content) : Costume.Costume =
    { PageName = "ユウカ（体操服）"
      Source = Uri "https://example.com/yuuka"
      Preamble = []
      Sections =
        [ { Title = [ Text "基本情報" ]
            Content = content } ]
      Footnotes = [] }

/// 基本情報の節だけの衣装。
/// 立ち絵がNoneなら基本情報に立ち絵の欄を持たず、ちびキャラがNoneならちびキャラの項目を持たない。
let private costumeWith (portrait: Uri option) (chibi: Uri option) : Costume.Costume =
    costumeOf (Costume.Basic(basicWith portrait chibi))

/// ちびキャラのURL。取りに行かないテストで使う。
let private chibiSource = Uri "https://example.com/chibi.png"

/// 立ち絵とちびキャラを持つ衣装。立ち絵がNoneなら、基本情報に立ち絵の欄を持たない。
let private costume (portrait: Uri option) : Costume.Costume =
    costumeWith portrait (Some chibiSource)

[<Fact>]
let ``立ち絵のURLは基本情報の立ち絵の欄から取り、ちびキャラと取り違えない`` () =
    let source = Uri "https://example.com/portrait.png"
    Assert.Equal(Some source, Portrait.url None (costume (Some source)))

[<Fact>]
let ``ちびキャラのURLはプロフィールのちびキャラの項目から取り、無ければ取れない`` () =
    let source = Uri "https://example.com/portrait.png"
    Assert.Equal(Some chibiSource, Portrait.chibiUrl None (costume (Some source)))
    Assert.Equal(None, Portrait.chibiUrl None (costumeWith (Some source) None))

[<Fact>]
let ``立ち絵の欄が無い衣装からはURLを取れない`` () =
    Assert.Equal(None, Portrait.url None (costume None))

/// スタイルごとのタブに分かれた基本情報の衣装。スタイルごとに立ち絵とちびキャラが違う。
let private styled: Costume.Costume =
    /// 立ち絵は`<file>.png`、ちびキャラは`<file>_SD.png`に置いたスタイル。
    let style (name: string) (file: string) : Costume.Style =
        { Name = [ Text name ]
          Content =
            Costume.Basic(
                basicWith
                    (Some(Uri $"https://example.com/%s{file}.png"))
                    (Some(Uri $"https://example.com/%s{file}_SD.png"))
            ) }

    costumeOf (
        Costume.Styled(
            [ Paragraph [ Text "前置き" ] ],
            [ style "シュン（水着）" "first"; style "シュエリン（水着）" "second" ],
            []
        )
    )

[<Fact>]
let ``スタイルごとに分かれた基本情報からは、スタイルのラベルのタブの立ち絵とちびキャラを取る`` () =
    Assert.Equal(Some(Uri "https://example.com/second.png"), Portrait.url (Some "シュエリン（水着）") styled)

    Assert.Equal(
        Some(Uri "https://example.com/second_SD.png"),
        Portrait.chibiUrl (Some "シュエリン（水着）") styled
    )

    // スタイルで姿の変わらない衣装は、先頭のスタイルの姿の画像を取る。
    Assert.Equal(Some(Uri "https://example.com/first.png"), Portrait.url None styled)

[<Fact>]
let ``生徒の一覧のスタイルが基本情報のスタイルに無ければStyleNotFoundになる`` () =
    // wikiruのタブのラベルが変わると、別のスタイルの立ち絵を黙って取ってしまう。
    Expect.raises (Portrait.StyleNotFound("ユウカ（体操服）", "シュエリン")) (fun () ->
        Portrait.url (Some "シュエリン") styled)

    // 基本情報がスタイルに分かれていない時も、どのスタイルの立ち絵なのかを決められない。
    Expect.raises (Portrait.StyleNotFound("ユウカ（体操服）", "シュエリン")) (fun () ->
        Portrait.url (Some "シュエリン") (costume None))

    // 専用の型で読めずに汎用の木のまま持つ基本情報でも、タブが無ければ同じく決められない。
    // 黙って最初の立ち絵を取ると、全てのスタイルの姿が同じ立ち絵になる。
    let untabbed =
        costumeOf (
            Costume.Other(
                [ Items
                      [ { Title = None
                          Items =
                            [ [ Value(
                                    "画像",
                                    { Inlines =
                                        [ Image("立ち絵.png", Uri "https://example.com/a.png") ]
                                      Blocks = [] }
                                ) ] ] } ] ],
                Some "読めなかった理由"
            )
        )

    Expect.raises (Portrait.StyleNotFound("ユウカ（体操服）", "シュエリン")) (fun () ->
        Portrait.url (Some "シュエリン") untabbed)

[<Fact>]
let ``スタイルのタブを汎用の木のまま持つ基本情報からも、スタイルのラベルのタブの立ち絵を取る`` () =
    // 基本情報を専用の型で読めなかったページは、汎用の木のまま持つ。
    let first = Uri "https://example.com/first.png"
    let second = Uri "https://example.com/second.png"

    /// 立ち絵の行と、ちびキャラを含む行を持つ、姿1つ分のプロフィールの表。
    let profile (portrait: Uri) : Block =
        let cell (inlines: Inline list) : CellContent = { Inlines = inlines; Blocks = [] }

        Items
            [ { Title = None
                Items =
                  [ [ Value("画像", cell [ Image("立ち絵.png", portrait) ]) ]
                    [ Key(cell [ Text "ちびキャラ" ])
                      Value("値", cell [ Image("SD.png", Uri "https://example.com/sd.png") ]) ] ] } ]

    let tabbed =
        costumeOf (
            Costume.Other(
                [ Paragraph [ Text "前置き" ]
                  Tabs
                      [ [ Text "シュン（水着）" ], [ profile first ]
                        [ Text "シュエリン（水着）" ], [ profile second ] ] ],
                Some "読めなかった理由"
            )
        )

    Assert.Equal(Some first, Portrait.url None tabbed)
    Assert.Equal(Some second, Portrait.url (Some "シュエリン（水着）") tabbed)
    // ちびキャラも、行の見出しが「ちびキャラ」の行から取れる。
    Assert.Equal(Some(Uri "https://example.com/sd.png"), Portrait.chibiUrl None tabbed)

/// ファイルの名前をクエリに持つ、パスが拡張子で終わらない形の立ち絵のURL。
let private querySource =
    Uri "https://example.com/?plugin=ref&page=%E3%82%A8%E3%83%AA&src=CH0304_spr.png"

/// PNGのシグネチャから始まる、立ち絵の中身として返すバイト列。
let private imageBytes: byte array =
    [| 0x89uy
       0x50uy
       0x4Euy
       0x47uy
       0x0Duy
       0x0Auy
       0x1Auy
       0x0Auy
       1uy
       2uy
       3uy |]

[<Fact>]
let ``画像の形式は中身の先頭のシグネチャから決める`` () =
    let ascii (text: string) : byte array = Text.Encoding.ASCII.GetBytes text

    Assert.Equal(Some ".png", Portrait.extension imageBytes)
    Assert.Equal(Some ".jpg", Portrait.extension [| 0xFFuy; 0xD8uy; 0xFFuy; 0xE0uy |])
    Assert.Equal(Some ".gif", Portrait.extension (ascii "GIF89a...."))
    Assert.Equal(Some ".webp", Portrait.extension (ascii "RIFF\000\000\000\000WEBPVP8 "))
    // RIFFのコンテナでも、WebPではないものは画像として扱わない。
    Assert.Equal(None, Portrait.extension (ascii "RIFF\000\000\000\000WAVEfmt "))
    Assert.Equal(None, Portrait.extension (ascii "<!DOCTYPE html>"))
    Assert.Equal(None, Portrait.extension [||])

[<Fact>]
let ``保存するファイルの名前の拡張子は、URLの形にも申告されたメディアタイプにも依らない`` () =
    let name (kind: Portrait.Kind) : string =
        (Portrait.fileName kind querySource "text/plain" imageBytes).Name

    Assert.Equal("portrait.png", name Portrait.Standing)
    Assert.Equal("chibi.png", name Portrait.Chibi)

[<Fact>]
let ``画像ではない中身は、画像のメディアタイプを申告していてもPortraitFormatUnsupportedになる`` () =
    let html = Text.Encoding.ASCII.GetBytes "<!DOCTYPE html><title>error</title>"

    Expect.raises (Portrait.PortraitFormatUnsupported(querySource, "image/png")) (fun () ->
        Portrait.fileName Portrait.Standing querySource "image/png" html)

/// 対象の名前だけが違う、同じskill.jsonを指す、スタイルで姿の変わらない対象。
let private target (name: string) (skillJson: Singulink.IO.IAbsoluteFilePath) : Portrait.Target =
    { Name = name
      SkillJson = skillJson
      Style = None }

/// 進み具合を捨てて立ち絵とちびキャラを取る。
let private refresh
    (http: HttpClient)
    (directory: Singulink.IO.IAbsoluteDirectoryPath)
    (targets: Portrait.Target list)
    : Task<(Portrait.Target * Portrait.Outcomes) list> =
    Portrait.refresh http directory (fun _ _ -> ()) targets

/// 立ち絵とちびキャラの結果の組。
let private outcomes (portrait: Portrait.Outcome) (chibi: Portrait.Outcome) : Portrait.Outcomes =
    { Portrait = portrait; Chibi = chibi }

/// どのパスにも同じ画像を返すサーバ。
let private serveImage () : WireMock.Server.WireMockServer =
    MockServer.serve (Response.Create().WithHeader("Content-Type", "image/png").WithBody imageBytes)

[<Fact>]
let ``立ち絵とちびキャラを作業ディレクトリへ保存して、取得済みの対象は取りに行かない`` () : Task =
    task {
        use server = serveImage ()
        let source = Uri(MockServer.baseUri server, "/attach2/yuuka.png")
        let chibi = Uri(MockServer.baseUri server, "/attach2/yuuka_SD.png")

        use directory =
            new TemporaryDirectory(
                [ "skill.json", JsonCodec.serialize (costumeWith (Some source) (Some chibi)) ]
            )

        let work = directory.Directory "work"
        let targets = [ target "yuuka-track" (directory.File "skill.json") ]
        use http = new HttpClient()

        let! first = refresh http work targets

        Assert.Equal<Portrait.Outcomes list>(
            [ outcomes Portrait.Fetched Portrait.Fetched ],
            first |> List.map snd
        )

        let saved = work + Paths.parseRelativeFile "yuuka-track/portrait.png"
        Assert.Equal<byte array>(imageBytes, File.ReadAllBytes saved.PathExport)

        Assert.Equal(
            Some saved.PathExport,
            Portrait.existing Portrait.Standing work "yuuka-track"
            |> Option.map _.PathExport
        )

        // 書きかけのファイルを残さない。残ると、次の段階が画像として読んでしまう。
        Assert.Equal<string list>(
            [ "chibi.png"; "portrait.png" ],
            saved.ParentDirectory.GetChildFiles()
            |> Seq.map _.Name
            |> Seq.sort
            |> List.ofSeq
        )

        let! second = refresh http work targets

        Assert.Equal<Portrait.Outcomes list>(
            [ outcomes Portrait.Skipped Portrait.Skipped ],
            second |> List.map snd
        )

        Assert.Equal<string list>(
            [ "/attach2/yuuka.png"; "/attach2/yuuka_SD.png" ],
            MockServer.requestedPaths server
        )
    }

[<Fact>]
let ``ちびキャラを持たない対象は、立ち絵だけを取って、無かったことを結果に残す`` () : Task =
    task {
        use server = serveImage ()
        let source = Uri(MockServer.baseUri server, "/attach2/yuuka.png")

        use directory =
            new TemporaryDirectory(
                [ "skill.json", JsonCodec.serialize (costumeWith (Some source) None) ]
            )

        let work = directory.Directory "work"
        let targets = [ target "yuuka" (directory.File "skill.json") ]
        use http = new HttpClient()

        let! first = refresh http work targets

        Assert.Equal<Portrait.Outcomes list>(
            [ outcomes Portrait.Fetched Portrait.Absent ],
            first |> List.map snd
        )

        Assert.Equal(None, Portrait.existing Portrait.Chibi work "yuuka")

        // もう一度実行しても、取得済みの立ち絵は取りに行かない。
        let! second = refresh http work targets

        Assert.Equal<Portrait.Outcomes list>(
            [ outcomes Portrait.Skipped Portrait.Absent ],
            second |> List.map snd
        )

        Assert.Equal<string list>([ "/attach2/yuuka.png" ], MockServer.requestedPaths server)
    }

[<Fact>]
let ``立ち絵だけを取得済みの対象は、ちびキャラだけを取りに行く`` () : Task =
    task {
        use server = serveImage ()
        let source = Uri(MockServer.baseUri server, "/attach2/yuuka.png")
        let chibi = Uri(MockServer.baseUri server, "/attach2/yuuka_SD.png")

        use directory =
            new TemporaryDirectory(
                [ "skill.json", JsonCodec.serialize (costumeWith (Some source) (Some chibi))
                  "work/yuuka/portrait.png", "取得済み" ]
            )

        use http = new HttpClient()

        let! results =
            refresh
                http
                (directory.Directory "work")
                [ target "yuuka" (directory.File "skill.json") ]

        Assert.Equal<Portrait.Outcomes list>(
            [ outcomes Portrait.Skipped Portrait.Fetched ],
            results |> List.map snd
        )

        Assert.Equal<string list>([ "/attach2/yuuka_SD.png" ], MockServer.requestedPaths server)
    }

[<Fact>]
let ``skill.jsonが無い対象はSkillJsonNotFoundになる`` () : Task =
    task {
        use directory = new TemporaryDirectory([])
        let missing = directory.File "skill.json"
        use http = new HttpClient()

        do!
            Expect.raisesAsync (Portrait.SkillJsonNotFound missing) (fun () ->
                refresh http (directory.Directory "work") [ target "yuuka" missing ])
    }

[<Fact>]
let ``立ち絵の欄が無い対象はPortraitNotFoundになる`` () : Task =
    task {
        use directory =
            new TemporaryDirectory([ "skill.json", JsonCodec.serialize (costume None) ])

        use http = new HttpClient()

        do!
            Expect.raisesAsync (Portrait.PortraitNotFound "ユウカ（体操服）") (fun () ->
                refresh
                    http
                    (directory.Directory "work")
                    [ target "yuuka" (directory.File "skill.json") ])
    }

[<Fact>]
let ``取得に失敗した立ち絵はRequestErrorになり、取得済みとして残らない`` () : Task =
    task {
        use server = MockServer.serve (Response.Create().WithStatusCode 404)
        let source = Uri(MockServer.baseUri server, "/attach2/yuuka.png")

        use directory =
            new TemporaryDirectory(
                [ "skill.json", JsonCodec.serialize (costumeWith (Some source) None) ]
            )

        let work = directory.Directory "work"
        use http = new HttpClient()

        do!
            Expect.raisesAsync (Portrait.RequestError(source, 404)) (fun () ->
                refresh http work [ target "yuuka" (directory.File "skill.json") ])

        Assert.Equal(None, Portrait.existing Portrait.Standing work "yuuka")
    }

[<Fact>]
let ``対象は生徒の一覧の姿の順に、生徒個別スキルのskill.jsonを指す`` () =
    use directory = new TemporaryDirectory([])

    // スタイルで姿の変わる衣装は、スタイルごとの姿が同じskill.jsonを指す。
    let students: Roster.Student list =
        [ { Page = "シュン"
            Base = "shun"
            Costume = None
            Styles = [] }
          { Page = "シュン（水着）"
            Base = "shun"
            Costume = Some "swimsuit"
            Styles =
              [ { Tab = "シュン（水着）"
                  Name = "shun-swimsuit" }
                { Tab = "シュエリン（水着）"
                  Name = "shun-small-swimsuit" } ] } ]

    let skills = directory.Path + Roster.knowledgeSkillsDirectory

    let swimsuit =
        (skills + Paths.parseRelativeFile "costume-shun-swimsuit/skill.json").PathExport

    Assert.Equal<(string * string * string option) list>(
        [ "shun", (skills + Paths.parseRelativeFile "costume-shun/skill.json").PathExport, None
          "shun-swimsuit", swimsuit, Some "シュン（水着）"
          "shun-small-swimsuit", swimsuit, Some "シュエリン（水着）" ],
        Portrait.targets directory.Path students
        |> List.map (fun target -> target.Name, target.SkillJson.PathExport, target.Style)
    )
