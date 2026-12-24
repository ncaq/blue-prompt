module BluePrompt.Test.SkillFileSpec

open System.Threading.Tasks
open Singulink.IO
open Xunit
open BluePrompt
open BluePrompt.Test.TestPaths

[<Fact>]
let ``スキルのディレクトリからinput/の同じ階層のディレクトリを導く`` () =
    // 補足は引数で渡させずにこの対応で見付けるので、個別のコマンドで付け忘れて黙って落ちることが無い。
    let root = DirectoryPath.GetTemp()

    Assert.Equal(
        Some(
            root
            + Paths.parseRelativeDirectory "input/jp-wikiru-bluearchive/skills/costume-akira"
        ),
        SkillFile.inputSkillDirectory (
            root
            + Paths.parseRelativeDirectory "plugins/jp-wikiru-bluearchive/skills/costume-akira"
        )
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
let ``スキルのディレクトリからinput/に置いた補足を読む`` () : Task =
    // writeStudentSkillとwriteUnplayableSkillが補足を見付ける経路。
    // 渡すディレクトリを取り違えると、補足が黙って落ちてdescriptionから別名が消える。
    task {
        use root =
            new TemporaryDirectory(
                [ "input/jp-wikiru-bluearchive/skills/costume-akira/supplement.md",
                  "---\naliases: ミリア, 慈愛の怪盗\n---\n\n本文\n" ]
            )

        let! supplement =
            CostumeSkill.readSupplement (
                root.Directory "plugins/jp-wikiru-bluearchive/skills/costume-akira"
            )

        Assert.Equal<string list>(
            [ "ミリア"; "慈愛の怪盗" ],
            supplement |> Option.map _.Aliases |> Option.defaultValue []
        )
    }

[<Fact>]
let ``補足を置いていないスキルは補足無しになる`` () : Task =
    task {
        use root =
            new TemporaryDirectory(
                [ "input/jp-wikiru-bluearchive/skills/costume-akira/supplement.md",
                  "---\naliases: ミリア\n---\n\n本文\n" ]
            )

        let! supplement =
            CostumeSkill.readSupplement (
                root.Directory "plugins/jp-wikiru-bluearchive/skills/costume-yume"
            )

        Assert.Equal(None, supplement)
    }
