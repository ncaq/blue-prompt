module BluePrompt.Test.ManifestSpec

open System
open System.Collections.Concurrent
open System.Threading
open System.Threading.Tasks
open Singulink.IO
open Xunit
open BluePrompt
open BluePrompt.Test

// 直列化する方向へ退行するとdegreeに到達せず永久に待つため、時間を区切ってハングではなく失敗にする。
[<Fact(Timeout = 30000)>]
let ``runBoundedは同時に進める数をdegreeに収める`` () : Task =
    task {
        let degree = 2
        // 同時に動いている数は複数の処理が同時に書き換えるので、ここだけは可変の状態で数える。
        let inFlight = ref 0
        let observed = ConcurrentQueue<int>()
        // 全ての処理をここで止めておくことで、
        // 同時に動き始めたものは全て動いたままになり、最大の同時実行数をそのまま観測できる。
        let release = TaskCompletionSource()
        let reachedDegree = TaskCompletionSource()

        let work (index: int) () =
            task {
                let current = Interlocked.Increment inFlight
                observed.Enqueue current

                if current = degree then
                    reachedDegree.TrySetResult() |> ignore

                do! release.Task
                Interlocked.Decrement inFlight |> ignore
                return index
            }

        let running =
            Manifest.runBounded degree (List.init 5 (fun index -> $"work%d{index}", work index))

        try
            // 時間切れになるとxUnitがこのトークンを取り消すので、待ちもそこで打ち切られる。
            do! reachedDegree.Task.WaitAsync TestContext.Current.CancellationToken
        finally
            // 到達していなくても止めていた処理を解放して、後続の待ちを残さない。
            release.SetResult()

        let! results = running

        Assert.Equal(degree, Seq.max observed)
        // 結果は終わった順ではなく入力の並びで返る。
        Assert.Equal<int list>(List.init 5 id, results)
    }

[<Fact>]
let ``runBoundedは失敗した処理の名前を添えてGenerationFailedを送出する`` () : Task =
    let error = InvalidOperationException "失敗"

    Expect.raisesAsync (Manifest.GenerationFailed("failed", error)) (fun () ->
        Manifest.runBounded
            16
            [ "ok", (fun () -> Task.FromResult 1)
              "failed", (fun () -> Task.FromException<int> error) ])

[<Fact>]
let ``マニフェストの出力先は重複しない`` () =
    let outputs =
        Manifest.wikiruTargets
        |> List.collect (fun target ->
            match target with
            | Target.Appellation(_, markdownOutput, jsonOutput)
            | Target.School(_, markdownOutput, jsonOutput) -> [ markdownOutput; jsonOutput ]
            | Target.Knowledge(_, output)
            | Target.StudentSkill(output = output)
            | Target.UnplayableSkill(output = output) -> [ output ])

    Assert.Equal<IRelativeFilePath list>(List.distinct outputs, outputs)

[<Fact>]
let ``スナップショットはマニフェストの漏れの確認が読む2つの一覧のページを含む`` () =
    // 生成の対象が読むページはTarget.wikiruPagesから導出するが、
    // 漏れの確認が読む一覧は生成の対象ではないので、別に足し忘れていないことを確かめる。
    // 取り忘れると、取り直した直後のcheck-manifestがSnapshotPageMissingで止まる。
    let pages = Set.ofList Manifest.snapshotPages
    Assert.Contains("学校別", pages)
    Assert.Contains("キャラクター一覧", pages)

[<Fact>]
let ``プレイアブルではない登場人物は生徒と同じページを持たない`` () =
    // 実装されてstudentsへ移した時にunplayablesから外し忘れると、同じ人物のスキルが2つ並ぶ。
    Assert.Empty(
        Set.intersect
            (Roster.students |> List.map _.Page |> Set.ofList)
            (Manifest.unplayables |> List.map _.Page |> Set.ofList)
    )

[<Fact>]
let ``role-playスキルの衣装は素の衣装を先頭に衣装のスラッグの順で並ぶ`` () =
    // マニフェストの衣装違いはページ名の順で、スラッグの順とは食い違う。
    let yuuka = Manifest.rolePlaySkills |> List.find (fun skill -> skill.Caller = "ユウカ")

    Assert.Equal<string list>(
        [ "plugins/jp-wikiru-bluearchive/skills/costume-yuuka/skill.json"
          "plugins/jp-wikiru-bluearchive/skills/costume-yuuka-pajama/skill.json"
          "plugins/jp-wikiru-bluearchive/skills/costume-yuuka-track/skill.json" ],
        yuuka.Costumes |> List.map _.PathDisplay
    )

[<Fact>]
let ``生成の入力は配布するplugins/ではなくinput/から読む`` () =
    // Claudeのプロジェクトへplugins/を読み込ませた時に、手で書く入力が混ざらないようにするため。
    let yuuka = Manifest.rolePlaySkills |> List.find (fun skill -> skill.Caller = "ユウカ")
    Assert.Equal("input/role-play/", yuuka.Template.PathDisplay)
    Assert.Equal("input/role-play/skills/yuuka/", yuuka.Input.PathDisplay)
    Assert.Equal("plugins/role-play/skills/yuuka/", yuuka.Output.PathDisplay)

[<Fact>]
let ``role-playスキルの入力は出力先からinput/へ写した場所と一致する`` () =
    // 補足はSkillFile.inputSkillDirectoryで出力先から導き、role-playの入力はマニフェストが組み立てる。
    // 片方だけ写し方を変えると、補足だけが黙って古い場所を探すので、ここで食い違いを止める。
    let root = DirectoryPath.GetTemp()

    for skill in Manifest.rolePlaySkills do
        Assert.Equal(Some(root + skill.Input), SkillFile.inputSkillDirectory (root + skill.Output))

[<Fact>]
let ``スキルのディレクトリからinput/の同じ階層のディレクトリを導く`` () =
    // 補足は引数で渡させずにこの対応で見付けるので、個別のコマンドで付け忘れて黙って落ちることが無い。
    let root = DirectoryPath.GetTemp()

    let inputDirectory =
        SkillFile.inputSkillDirectory (
            root
            + Paths.parseRelativeDirectory "plugins/jp-wikiru-bluearchive/skills/costume-akira"
        )

    Assert.Equal(
        Some(
            root
            + Paths.parseRelativeDirectory "input/jp-wikiru-bluearchive/skills/costume-akira"
        ),
        inputDirectory
    )

[<Fact>]
let ``plugins/の階層の形ではないディレクトリからはinput/を導かない`` () =
    let root = DirectoryPath.GetTemp()

    Assert.Equal(
        None,
        SkillFile.inputSkillDirectory (
            root + Paths.parseRelativeDirectory "other/role-play/skills/yuuka"
        )
    )

    Assert.Equal(
        None,
        SkillFile.inputSkillDirectory (
            root + Paths.parseRelativeDirectory "plugins/role-play/yuuka"
        )
    )

[<Fact>]
let ``生徒個別スキルとプレイアブルではない登場人物のスキルの名前は出力先のディレクトリの名前`` () =
    let names =
        Manifest.costumeSkillNames
            [ Target.StudentSkill(
                  "ユウカ",
                  Paths.parseRelativeFile "plugins/skills/costume-yuuka/SKILL.md"
              )
              Target.UnplayableSkill(
                  "ユメ",
                  Paths.parseRelativeFile "plugins/skills/costume-yume/SKILL.md"
              )
              Target.Knowledge("ページ", Paths.parseRelativeFile "plugins/skills/other/reference.md") ]

    Assert.Equal<Set<string>>(Set.ofList [ "costume-yuuka"; "costume-yume" ], names)

[<Fact>]
let ``実在しないナレッジの名前はcharacter.mdごとに集まる`` () =
    let kotori = TestPaths.fakeFile "kotori/character.md"
    let yuuka = TestPaths.fakeFile "yuuka/character.md"
    let noa = TestPaths.fakeFile "noa/character.md"

    // 綴りの間違いも、生徒個別スキルの生成対象の足し忘れも、この形で現れる。
    // 呼称表は生徒個別ではないので、実在しない名前として数えない。
    // 全て実在するcharacter.mdは結果に現れない。
    Assert.Equal<(IAbsoluteFilePath * string list) list>(
        [ kotori, [ "costume-kotori-cheer-squid" ]; yuuka, [ "costume-yuuka" ] ],
        Manifest.missingKnowledgeSkills
            (Set.ofList [ "costume-kotori"; "costume-noa" ])
            [ kotori, [ "costume-kotori"; "costume-kotori-cheer-squid" ]
              yuuka, [ "costume-yuuka" ]
              noa, [ "costume-noa"; "appellation" ] ]
    )

/// 学校別キャラクター一覧の1件。突き合わせが見るのはレアリティと名前とページ名だけ。
let private schoolEntry (rarity: string) (name: string) (page: string option) : School.Entry =
    { School = "学校"
      Club = None
      Rarity = rarity
      Name = name
      Page = page }

/// 食い違いが1つも無い突き合わせの結果。テストが確かめる欄だけを上書きして使う。
let private covered: Manifest.Coverage =
    { MissingStudents = []
      MissingUnplayables = []
      UnknownStudents = []
      UnknownUnplayables = []
      Upcoming = [] }

[<Fact>]
let ``一覧とマニフェストが揃っていれば食い違いは無い`` () =
    let coverage =
        Manifest.coverageOf
            [ "アズサ"; "アズサ（水着）" ]
            [ "ユメ" ]
            [ "アズサ"; "アズサ（水着）" ]
            [ schoolEntry "★3" "アズサ" None; schoolEntry "NPC" "ユメ" None ]

    Assert.Equal(covered, coverage)
    Assert.False(Manifest.hasGap coverage)

[<Fact>]
let ``キャラクター一覧にだけある衣装違いは生徒の漏れになる`` () =
    // 衣装違いは学校別キャラクター一覧に現れないため、キャラクター一覧からしか見つけられない。
    let coverage =
        Manifest.coverageOf [ "アズサ" ] [] [ "アズサ"; "アズサ（レーシング）" ] [ schoolEntry "★3" "アズサ" None ]

    Assert.Equal(
        { covered with
            MissingStudents = [ "アズサ（レーシング）" ] },
        coverage
    )

    Assert.True(Manifest.hasGap coverage)

[<Fact>]
let ``実装された登場人物は生徒の漏れとunplayablesの外し忘れの両方に現れる`` () =
    // キャラクター一覧に載っているので、実装前としては数えない。
    Assert.Equal(
        { covered with
            MissingStudents = [ "ラナ" ]
            UnknownUnplayables = [ "ラナ" ] },
        Manifest.coverageOf [] [ "ラナ" ] [ "ラナ" ] [ schoolEntry "★1" "ラナ" None ]
    )

[<Fact>]
let ``名前と食い違うページ名を持つ登場人物はページ名で突き合わせる`` () =
    // カイテンジャーの5人は同じページを指すので、1つのページとして数える。
    Assert.Equal(
        { covered with
            MissingUnplayables = [ "カイテンジャー" ] },
        Manifest.coverageOf
            []
            []
            []
            [ schoolEntry "NPC" "カイテンレッド" (Some "カイテンジャー")
              schoolEntry "NPC" "カイテンブラック" (Some "カイテンジャー") ]
    )

[<Fact>]
let ``一覧に無いマニフェストのページは食い違いになる`` () =
    Assert.Equal(
        { covered with
            UnknownStudents = [ "アズザ" ]
            UnknownUnplayables = [ "ユヌ" ] },
        Manifest.coverageOf
            [ "アズサ"; "アズザ" ]
            [ "ユメ"; "ユヌ" ]
            [ "アズサ" ]
            [ schoolEntry "NPC" "ユメ" None ]
    )

[<Fact>]
let ``学校別キャラクター一覧にだけある生徒は実装前として扱い漏れにしない`` () =
    let coverage =
        Manifest.coverageOf
            [ "エリ" ]
            []
            [ "エリ" ]
            [ schoolEntry "★3" "エリ" None; schoolEntry "★3" "マナミ" None ]

    Assert.Equal({ covered with Upcoming = [ "マナミ" ] }, coverage)
    Assert.False(Manifest.hasGap coverage)
