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

/// 立ち絵とちびキャラを持つ、基本情報の節だけの衣装。
/// 立ち絵がNoneなら、基本情報に立ち絵の欄を持たない。
let private costume (portrait: Uri option) : Costume.Costume =
    { PageName = "ユウカ（体操服）"
      Source = Uri "https://example.com/yuuka"
      Preamble = []
      Sections =
        [ { Title = [ Text "基本情報" ]
            Content =
              Costume.Basic
                  { Portrait =
                      portrait |> Option.map (fun source -> [ Image("ユウカ（体操服）.png", source) ])
                    Profile =
                      [ { Key = [ Text "ちびキャラ" ]
                          Value = [ Image("ユウカ_SD.png", Uri "https://example.com/chibi.png") ] } ]
                    Introduction = []
                    Appearances = []
                    Acquisition = []
                    Status = []
                    Equipment = []
                    Supplement = [] } } ]
      Footnotes = [] }

[<Fact>]
let ``立ち絵のURLは基本情報の立ち絵の欄から取り、ちびキャラと取り違えない`` () =
    let source = Uri "https://example.com/portrait.png"
    Assert.Equal(Some source, Portrait.url (costume (Some source)))

[<Fact>]
let ``立ち絵の欄が無い衣装からはURLを取れない`` () =
    Assert.Equal(None, Portrait.url (costume None))

[<Fact>]
let ``保存するファイルの名前はURLの拡張子を保つ`` () =
    Assert.Equal(
        "portrait.png",
        (Portrait.fileName (Uri "https://example.com/attach2/E383A6.PNG")).Name
    )

[<Fact>]
let ``画像と分からない拡張子のURLはPortraitFormatUnsupportedになる`` () =
    let source = Uri "https://example.com/attach2/portrait"

    Expect.raises (Portrait.PortraitFormatUnsupported source) (fun () -> Portrait.fileName source)

/// 立ち絵の中身として返すバイト列。画像として読まれることは無いので、見分けられれば足りる。
let private imageBytes: byte array = [| 1uy; 2uy; 3uy |]

/// 対象の名前だけが違う、同じskill.jsonを指す対象。
let private target (name: string) (skillJson: Singulink.IO.IAbsoluteFilePath) : Portrait.Target =
    { Name = name; SkillJson = skillJson }

/// 進み具合を捨てて立ち絵を取る。
let private refresh
    (http: HttpClient)
    (directory: Singulink.IO.IAbsoluteDirectoryPath)
    (targets: Portrait.Target list)
    : Task<(Portrait.Target * Portrait.Outcome) list> =
    Portrait.refresh http directory (fun _ _ -> ()) targets

[<Fact>]
let ``立ち絵を作業ディレクトリへ保存して、取得済みの対象は取りに行かない`` () : Task =
    task {
        use server = MockServer.serve (Response.Create().WithBody imageBytes)
        let source = Uri(MockServer.baseUri server, "/attach2/yuuka.png")

        use directory =
            new TemporaryDirectory([ "skill.json", JsonCodec.serialize (costume (Some source)) ])

        let work = directory.Directory "work"
        let targets = [ target "yuuka-track" (directory.File "skill.json") ]
        use http = new HttpClient()

        let! first = refresh http work targets
        Assert.Equal<Portrait.Outcome list>([ Portrait.Fetched ], first |> List.map snd)

        let saved = work + Paths.parseRelativeFile "yuuka-track/portrait.png"
        Assert.Equal<byte array>(imageBytes, File.ReadAllBytes saved.PathExport)

        Assert.Equal(
            Some saved.PathExport,
            Portrait.existing work "yuuka-track" |> Option.map _.PathExport
        )

        // 書きかけのファイルを残さない。残ると、次の段階が立ち絵として読んでしまう。
        Assert.Equal<string list>(
            [ "portrait.png" ],
            saved.ParentDirectory.GetChildFiles() |> Seq.map _.Name |> List.ofSeq
        )

        let! second = refresh http work targets
        Assert.Equal<Portrait.Outcome list>([ Portrait.Skipped ], second |> List.map snd)
        Assert.Equal<string list>([ "/attach2/yuuka.png" ], MockServer.requestedPaths server)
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
            new TemporaryDirectory([ "skill.json", JsonCodec.serialize (costume (Some source)) ])

        let work = directory.Directory "work"
        use http = new HttpClient()

        do!
            Expect.raisesAsync (Portrait.RequestError(source, 404)) (fun () ->
                refresh http work [ target "yuuka" (directory.File "skill.json") ])

        Assert.Equal(None, Portrait.existing work "yuuka")
    }

[<Fact>]
let ``対象は生徒の一覧の順に、生徒個別スキルのskill.jsonを指す`` () =
    use directory = new TemporaryDirectory([])

    let students: Roster.Student list =
        [ { Page = "ユウカ"
            Base = "yuuka"
            Costume = None }
          { Page = "ユウカ（体操服）"
            Base = "yuuka"
            Costume = Some "track" } ]

    let skills = directory.Path + Roster.knowledgeSkillsDirectory

    Assert.Equal<(string * string) list>(
        [ "yuuka", (skills + Paths.parseRelativeFile "costume-yuuka/skill.json").PathExport
          "yuuka-track",
          (skills + Paths.parseRelativeFile "costume-yuuka-track/skill.json").PathExport ],
        Portrait.targets directory.Path students
        |> List.map (fun target -> target.Name, target.SkillJson.PathExport)
    )
