module BluePrompt.Test.OpenWebuiSpec

open Xunit
open BluePrompt
open BluePrompt.OpenWebui
open BluePrompt.Test.TestPaths

/// knowledge:の行を持たないスキルのSKILL.md。
[<Literal>]
let private skillMd =
    "---\nname: yuuka\ndescription: Role-play as 早瀬ユウカ.\n---\n\nあなたは早瀬ユウカとして振る舞います。\n"

/// skillMdから組み立てたModelForm。option型のフィールドは全てNoneになる。
let private form: ModelForm =
    { Id = "yuuka"
      BaseModelId = None
      Name = "yuuka"
      Meta =
        { Description = "Role-play as 早瀬ユウカ."
          Knowledge = None }
      Params =
        { System = "あなたは早瀬ユウカとして振る舞います。\n"
          // 紐付けが無いのに方式を指定すると、
          // このリポジトリと関係のない理由で選ばれた設定を上書きしてしまう。
          FunctionCalling = None }
      IsActive = true }

/// 紐付けと、登録先で埋まった値を持つModelForm。option型のフィールドは全てSomeになる。
let private formWithKnowledge: ModelForm =
    { form with
        BaseModelId = Some "qwen3:32b"
        Meta =
            { form.Meta with
                Knowledge =
                    Some
                        [ { KnowledgeReference.Id = Some "collection-id"
                            Name = "costume-yuuka"
                            Type = collectionType } ] }
        Params =
            { form.Params with
                FunctionCalling = Some legacyFunctionCalling } }

/// ファイルを置いたスキルディレクトリからModelFormを組み立てる。
let private buildFrom (files: (string * string) list) : ModelForm =
    use directory = new TemporaryDirectory(files)
    buildModelForm directory.Path

[<Fact>]
let ``フロントマターと本文がModelFormへ対応付く`` () =
    Assert.Equal(form, buildFrom [ "SKILL.md", skillMd ])

[<Fact>]
let ``フロントマターのknowledgeがModelの紐付けと方式の指定になる`` () =
    let skill =
        "---\nname: yuuka\ndescription: desc\nknowledge: costume-yuuka, appellation\n---\n\n本文\n"

    let built = buildFrom [ "SKILL.md", skill ]

    // typeがcollectionの項目はファイルのアクセス権検証を通らずに紐付く。
    // idは登録先のインスタンスが採番するため、生成の時点では空にしておく。
    Assert.Equal<KnowledgeReference list option>(
        Some
            [ { Id = None
                Name = "costume-yuuka"
                Type = collectionType }
              { Id = None
                Name = "appellation"
                Type = collectionType } ],
        built.Meta.Knowledge
    )

    // 紐付けたKnowledgeを自動で参照させるにはツール呼び出しの方式の指定が要る。
    Assert.Equal(Some legacyFunctionCalling, built.Params.FunctionCalling)

[<Fact>]
let ``SKILL.mdが無いとSkillFormatErrorになる`` () =
    Assert.Throws<SkillFile.SkillFormatError>(fun () ->
        buildFrom [ "normal.md", "# 通常\n" ] |> ignore)

[<Fact>]
let ``参照ファイルへのリンクが本文に残っているとSkillFormatErrorになる`` () =
    // Open WebUIには会話の途中でファイルを開く手段が無いため、
    // リンクを書いても読み手には開けない参照が残るだけになる。
    let skill =
        "---\nname: yuuka\ndescription: desc\n---\n\n- [normal.md](./normal.md): 通常\n"

    Assert.Throws<SkillFile.SkillFormatError>(fun () ->
        buildFrom [ "SKILL.md", skill; "normal.md", "# 通常\n" ] |> ignore)

/// Modelの定義を読む時に出どころとして添えるパス。
let private modelPath = fakeFile "yuuka.json"

[<Fact>]
let ``ModelFormはsnake_caseのキーとnullのoptionでJSONへ書かれて読み戻せる`` () =
    // 書き出しはNoneをnullとして書くので、読み込みはnullもNoneとして読む必要がある。
    let json = toJson form

    Assert.Equal(
        """{
  "id": "yuuka",
  "base_model_id": null,
  "name": "yuuka",
  "meta": {
    "description": "Role-play as 早瀬ユウカ.",
    "knowledge": null
  },
  "params": {
    "system": "あなたは早瀬ユウカとして振る舞います。\n",
    "function_calling": null
  },
  "is_active": true
}
""",
        json
    )

    Assert.Equal(form, ofJson modelPath json)
    Assert.Equal(formWithKnowledge, ofJson modelPath (toJson formWithKnowledge))

[<Fact>]
let ``管理対象へ後から足したフィールドが無い応答も読み戻せる`` () =
    // function_callingを導入する前に登録したModelの応答を模す。
    // 実際にOpen WebUIへ登録済みのModelのparamsにはsystemしかない。
    //
    // 読み込みが無いフィールドをNoneとして読むことを確かめるため、
    // 管理対象のoption型のフィールドは1つも書かない。
    // nullで明示すると、書き出しと同じ設定で読んでもこのテストが通ってしまう。
    // ModelFormに無いフィールドは読み捨てる。
    let json =
        """{
  "id": "yuuka",
  "name": "yuuka",
  "meta": { "description": "Role-play as 早瀬ユウカ.", "profile_image_url": "/static/favicon.png" },
  "params": { "system": "あなたは早瀬ユウカとして振る舞います。\n" },
  "is_active": true
}"""

    Assert.Equal(form, ofJson modelPath json)

[<Fact>]
let ``nullだけのJSONはSkillFormatErrorになる`` () =
    Assert.Throws<SkillFile.SkillFormatError>(fun () -> ofJson modelPath "null" |> ignore)
