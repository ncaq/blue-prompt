module BluePrompt.Test.MuseSpec

open System.IO
open Xunit
open BluePrompt
open BluePrompt.Muse
open BluePrompt.Test.TestPaths

/// 失敗の報告に添えるだけのSKILL.mdのパス。
let private skillPath = fakeFile "SKILL.md"

/// 行を改行で繋ぎ、末尾にも改行を付ける。
let private lines (items: string list) : string = String.concat "\n" items + "\n"

[<Fact>]
let ``スキルの名前はプラグイン名を前置したsnake_caseになる`` () =
    Assert.Equal("blue_prompt_role_play_hare", skillName "role-play" "hare")

    Assert.Equal(
        "blue_prompt_jp_wikiru_bluearchive_costume_hare_camp",
        skillName "jp-wikiru-bluearchive" "costume-hare-camp"
    )

/// スキルの名前とdescriptionと、そこから決まるtitle。
let private titles: (string * string * string) list =
    [ "hare", "Role-play as 小鈎ハレ of Blue Archive.", "小鈎ハレ"
      // ナレッジにはrole-playと見分ける印が付く。
      "costume-hare-camp", "Facts about Blue Archive student 小鈎ハレ(キャンプ).", "資料: 小鈎ハレ(キャンプ)"
      "costume-rin", "Facts about Blue Archive character 七神リン.", "資料: 七神リン"
      // 別名はtitleへ含めない。
      "costume-akira",
      "Facts about Blue Archive character 清澄アキラ, also known as ミリア, 慈愛の怪盗.",
      "資料: 清澄アキラ"
      // descriptionが英語の説明文のハブは、日本語の機能語を入れた手書きのtitleになる。
      "appellation", "Lookup.", "キャラ呼称表(一人称・呼び方・あだ名)" ]

[<Fact>]
let ``titleはdescriptionのキャラの名前か手書きの表から決まる`` () =
    Assert.Equal<(string * string * string) list>(
        titles,
        titles
        |> List.map (fun (name, description, _) ->
            name, description, titleOf skillPath name description)
    )

[<Fact>]
let ``名前を読めないdescriptionはSkillFormatErrorになる`` () =
    Assert.Throws<SkillFile.SkillFormatError>(fun () ->
        titleOf skillPath "other" "Something else." |> ignore)
    |> ignore

[<Fact>]
let ``ナレッジの名前を名前の途中を拾わずに書き換える`` () =
    // 書き換えない`hare_(blue_archive)`は、見た目の節のdanbooruのタグを模している。
    let body =
        lines
            [ "- costume-hare"
              "- costume-hare-camp"
              ""
              "ハレをどう呼ぶかはappellationのナレッジで確認できます。"
              "hare_(blue_archive)" ]

    Assert.Equal(
        lines
            [ "- C:costume-hare"
              "- C:costume-hare-camp"
              ""
              "ハレをどう呼ぶかはC:appellationのナレッジで確認できます。"
              "hare_(blue_archive)" ],
        renameKnowledge
            skillPath
            (fun name -> "C:" + name)
            [ "costume-hare"; "costume-hare-camp"; "appellation" ]
            body
    )

[<Fact>]
let ``本文に参照の無いナレッジはSkillFormatErrorになる`` () =
    Assert.Throws<SkillFile.SkillFormatError>(fun () ->
        renameKnowledge skillPath id [ "costume-hare-camp" ] "- costume-hare\n"
        |> ignore)
    |> ignore

/// role-playのhareのSKILL.md。knowledge:は渡された通りに書く。
let private hareSkill (knowledge: string) (body: string list) : string =
    lines (
        [ "---"
          "name: hare"
          "description: Role-play as 小鈎ハレ of Blue Archive."
          $"knowledge: %s{knowledge}"
          "---"
          "" ]
        @ body
    )

/// ナレッジのスキルのSKILL.md。
let private knowledgeSkill (name: string) (description: string) (body: string) : string =
    lines
        [ "---"
          $"name: %s{name}"
          $"description: %s{description}"
          "user-invocable: false"
          "---"
          ""
          body ]

/// role-playのスキルと、その参照先のナレッジのスキルを並べたplugins/。
let private plugins: (string * string) list =
    [ "role-play/skills/hare/SKILL.md",
      hareSkill "costume-hare, appellation" [ "- costume-hare"; ""; "appellationのナレッジ" ]
      "jp-wikiru-bluearchive/skills/costume-hare/SKILL.md",
      knowledgeSkill "costume-hare" "Facts about Blue Archive student 小鈎ハレ." "事実"
      "jp-wikiru-bluearchive/skills/costume-hare/skill.json", "{}\n"
      "jp-wikiru-bluearchive/skills/appellation/SKILL.md",
      knowledgeSkill "appellation" "Lookup." "[reference.md](./reference.md)"
      "jp-wikiru-bluearchive/skills/appellation/reference.md", "# 呼称\n" ]

[<Fact>]
let ``スキルを書き出し先へ同期する`` () =
    use input = new TemporaryDirectory(plugins)

    use output =
        new TemporaryDirectory(
            [ "claude_second_opinion/SKILL.md", "他のスキル\n"
              "blue_prompt_role_play_old/SKILL.md", "改名で消えたスキル\n"
              "blue_prompt_role_play_hare/stale.md", "前回の残り\n" ]
        )

    (write input.Path output.Path).GetAwaiter().GetResult()

    let read name =
        File.ReadAllText (output.File name).PathExport

    let exists name = (output.File name).Exists

    // フロントマターを落とし、ナレッジの参照をMuseの名前へ書き換える。
    Assert.Equal(
        lines
            [ "- blue_prompt_jp_wikiru_bluearchive_costume_hare"
              ""
              "blue_prompt_jp_wikiru_bluearchive_appellationのナレッジ" ],
        read "blue_prompt_role_play_hare/SKILL.md"
    )

    Assert.Equal(
        lines
            [ "name: blue_prompt_role_play_hare"
              "title: 小鈎ハレ"
              "description: Role-play as 小鈎ハレ of Blue Archive."
              "category: blue-prompt"
              "include_in_prompt: false" ],
        read "blue_prompt_role_play_hare/skill.yaml"
    )

    // ハブは毎回の会話の一覧へ載せる。
    Assert.Contains(
        "include_in_prompt: true",
        read "blue_prompt_jp_wikiru_bluearchive_appellation/skill.yaml"
    )

    // リンクされた参照ファイルだけを運び、生成の中間物のskill.jsonは運ばない。
    Assert.Equal("# 呼称\n", read "blue_prompt_jp_wikiru_bluearchive_appellation/reference.md")
    Assert.False(exists "blue_prompt_jp_wikiru_bluearchive_costume_hare/skill.json")

    // 接頭辞を持たない他のスキルは残し、古いスキルとスキルの中の古いファイルは消す。
    Assert.True(exists "claude_second_opinion/SKILL.md")
    Assert.False(exists "blue_prompt_role_play_old/SKILL.md")
    Assert.False(exists "blue_prompt_role_play_hare/stale.md")

[<Fact>]
let ``変換に失敗したら書き出し先に触れない`` () =
    // 参照先のcostume-hareが無いので、変換の途中で止まる。
    use input =
        new TemporaryDirectory(
            [ "role-play/skills/hare/SKILL.md", hareSkill "costume-hare" [ "- costume-hare" ] ]
        )

    use output =
        new TemporaryDirectory([ "blue_prompt_role_play_old/SKILL.md", "古いスキル\n" ])

    Assert.Throws<SkillFile.SkillFormatError>(fun () ->
        (write input.Path output.Path).GetAwaiter().GetResult())
    |> ignore

    Assert.True((output.File "blue_prompt_role_play_old/SKILL.md").Exists)
