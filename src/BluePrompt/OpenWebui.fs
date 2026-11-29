/// スキルをOpen WebUIのワークスペースModel定義へ変換する。
/// Open WebUIにはClaude Codeのスキルのような、
/// 指示書を会話の途中で読み込む仕組みが無いため、
/// SKILL.mdの本文をシステムプロンプトへ焼き込んだ、
/// カスタムモデル(ModelForm)のJSONを生成する。
/// 読ませたい参照データは本文が節として持っている前提で、
/// ここでは参照ファイルを解決しない。
/// 生成したJSONはPOST /api/v1/models/createへそのまま渡して登録できる。
module BluePrompt.OpenWebui

open System
open System.IO
open System.Text.Json
open System.Threading.Tasks
open Singulink.IO
open XParsec
open XParsec.CharParsers

/// Open WebUIのModelのmeta.knowledgeへ入れるKnowledgeコレクションの参照。
/// ModelMetaのknowledgeはlist[Any]で内容を検証しないが、
/// 実質の形式はフロントエンドのtoModelKnowledgeReferenceが決めていて、
/// id・name・typeなどのキーだけを持つオブジェクトの配列になる。
/// typeが`collection`の項目はファイルのアクセス権検証の対象外なので、
/// この3つだけを送れば紐付けとして成立する。
///
/// idはコレクションを作った先のインスタンスが採番するため生成時には決まらない。
/// 生成物ではNoneのままにして、
/// open-webui syncが名前でコレクションを引き当てて埋める。
type KnowledgeReference =
    { Id: string option
      Name: string
      Type: string }

/// KnowledgeReferenceのtypeへ入れる、コレクション全体を指す種別。
/// 単体ファイルを指す`file`と区別される。
[<Literal>]
let collectionType = "collection"

/// meta.knowledgeを毎リクエスト自動でRAG検索させるツール呼び出しの方式。
/// UIの表記では「Default」で、内部の値はこの`legacy`。
[<Literal>]
let legacyFunctionCalling = "legacy"

/// Open WebUIのModelFormのmetaフィールド。
/// backend/open_webui/models/models.pyのModelMetaに対応する。
/// descriptionはUIの一覧でモデルの説明として表示される。
/// knowledgeは参照させるKnowledgeコレクションで、紐付けが無いスキルではNone。
type Meta =
    { Description: string
      Knowledge: KnowledgeReference list option }

/// Open WebUIのModelFormのparamsフィールド。
/// ModelParamsはextra=allowの自由形式で、systemがシステムプロンプトになる。
///
/// functionCallingはツール呼び出しの方式で、UIの表記では`legacy`が「Default」。
/// backend/open_webui/utils/middleware.pyは、
/// この値が`legacy`の時だけmeta.knowledgeを自動でRAG検索してコンテキストへ入れる。
/// v0.10.0以降の既定は`native`で、その場合はモデルがビルトインツールを呼ばない限り、
/// 紐付けたKnowledgeが一切参照されないため、紐付けがあるModelでは明示的に指定する。
type Params =
    { System: string
      FunctionCalling: string option }

/// Open WebUIのワークスペースModelの作成フォーム。
/// backend/open_webui/models/models.pyのModelFormに対応する。
/// baseModelIdは実際に推論へ使う上流モデルで、
/// 登録先のインスタンスに依存するため生成時はnullにして登録後にUIで選ぶ。
type ModelForm =
    { Id: string
      BaseModelId: string option
      Name: string
      Meta: Meta
      Params: Params
      IsActive: bool }

/// URLのスキーム。`https:`のような形で参照ファイルのパスと区別する。
let private scheme: Parse.TextParser<char> =
    asciiLetter
    >>. skipManySatisfies (fun c -> isAsciiLetter c || isDigit c || c = '+' || c = '.' || c = '-')
    >>. pchar ':'

/// 本文中で明示的にリンクされている参照ファイルの相対パスを、
/// 登場順の重複なしで列挙する。
/// スキーム付きのURLとページ内アンカーは参照ファイルではないので除外し、
/// それ以外のリンクは黙って無視せず全て参照ファイルとして扱う。
/// 表記ゆれの`./`は落として`./`有りと無しが同じファイルへまとまるようにする。
let localLinkTargets (body: string) : string list =
    Markdown.linkUrls body
    |> Seq.choose (fun target ->
        if target.StartsWith '#' || Parse.startsWith scheme target then
            None
        elif target.StartsWith("./", StringComparison.Ordinal) then
            Some(target.Substring 2)
        else
            Some target)
    |> Seq.distinct
    |> Seq.toList

/// 本文からリンクされた参照ファイルを、スキルディレクトリ内の実在するパスへ解決する。
/// 参照が壊れている場合は生成を黙って続けずSkillFormatErrorで止める。
/// 戻り値は本文に書かれた相対パスと実際のパスの組。
let resolveReferences
    (skillDirectory: IAbsoluteDirectoryPath)
    (skillPath: IAbsoluteFilePath)
    (body: string)
    : (IRelativeFilePath * IAbsoluteFilePath) list =
    localLinkTargets body
    |> List.map (fun target ->
        // 内容はKnowledgeとして外部へ送られるため、スキルディレクトリの外は参照させない。
        // `.`と`..`を持たない相対パスとして読めたものだけを受け付けると、
        // スキルディレクトリへ足した結果は必ずその下に収まる。
        // `/etc/passwd`のような絶対パスも、`../outside.md`のように遡るリンクも、ここで読めずに止まる。
        // `sub/../data.md`のように畳めば中へ戻る書き方も受け付けないが、
        // 素直に`data.md`と書けば済むので、外へ出ないことを形で言える方を取る。
        let relative =
            try
                Paths.parseRelativeFile target
            with :? ArgumentException as error ->
                raise (
                    SkillFile.SkillFormatError(
                        skillPath,
                        $"%s{target}はスキルディレクトリの下のファイルを指す相対パスではありません: %s{error.Message}"
                    )
                )

        let filePath = skillDirectory + relative

        if not filePath.Exists then
            raise (SkillFile.SkillFormatError(skillPath, $"リンクされた%s{target}が存在しません"))

        relative, filePath)

/// 本文が参照ファイルへのリンクを持っていないことを確かめる。
/// Modelのシステムプロンプトは1つの文字列で、
/// 会話の途中でファイルを開く手段がOpen WebUIには無いため、
/// リンクを書いても読み手には開けない参照が残るだけになる。
/// 読ませたい参照データは本文そのものへ節として書く。
let private checkNoLocalLinks (skillPath: IAbsoluteFilePath) (body: string) : unit =
    match localLinkTargets body with
    | [] -> ()
    | targets ->
        let joined = String.concat ", " targets

        raise (SkillFile.SkillFormatError(skillPath, $"Open WebUIでは開けないリンクが本文にあります: %s{joined}"))

/// スキルディレクトリからModelFormを組み立てる。
/// idとnameにはフロントマターのnameを使い、ここでは一意性を保証しない。
/// 同じ一覧の中のidの重複は、open-webui syncが同期の前に検出して止める。
let buildModelForm (skillDirectory: IAbsoluteDirectoryPath) : ModelForm =
    let skillPath = skillDirectory + SkillFile.skill

    if not skillPath.Exists then
        raise (SkillFile.SkillFormatError(skillPath, "SKILL.mdが存在しません"))

    let frontmatter =
        Frontmatter.parse skillPath (File.ReadAllText skillPath.PathExport)

    // 本文はそのままシステムプロンプトになるので、自足していることをここで確かめる。
    checkNoLocalLinks skillPath frontmatter.Body

    // idとnameはModelFormにも同じ名前のフィールドがあり、
    // レコードの型は後から定義された方が優先されるため、明示して取り違えを防ぐ。
    let knowledge: KnowledgeReference list =
        frontmatter.Knowledge
        |> List.map (fun name ->
            { KnowledgeReference.Id = None
              Name = name
              Type = collectionType })

    { Id = frontmatter.Name
      BaseModelId = None
      Name = frontmatter.Name
      Meta =
        { Description = frontmatter.Description
          // 紐付けが無いスキルでキーごと省くのではなくnullを書くのは、
          // base_model_idと同じくOpen WebUIが未設定として受け取れるため。
          Knowledge = if List.isEmpty knowledge then None else Some knowledge }
      Params =
        { System = frontmatter.Body + "\n"
          // 紐付けが無いのに方式を指定すると、
          // このリポジトリと関係のない理由で選ばれた設定を上書きしてしまうため、
          // 自動RAGが必要なModelだけへ設定する。
          FunctionCalling =
            if List.isEmpty knowledge then
                None
            else
                Some legacyFunctionCalling }
      IsActive = true }

/// ModelFormをOpen WebUIのAPIへ渡せるJSON文字列へ直列化する。
let toJson (form: ModelForm) : string = OpenWebuiJson.serialize form

/// toJsonの逆変換として、ファイルから読んだJSONをModelFormへ読み戻す。
/// ModelFormに無いフィールドは無視される。
/// JSONにoption型のフィールドが無ければNoneとして読む。
///
/// pathはこのJSONを読んだファイルで、失敗した時の手掛かりになる。
let ofJson (path: IAbsoluteFilePath) (json: string) : ModelForm =
    try
        OpenWebuiJson.deserialize<ModelForm> json
    with :? JsonException as error ->
        raise (SkillFile.SkillFormatError(path, $"Modelの定義として解釈できません: %s{error.Message}"))

/// スキルディレクトリからModelFormのJSONを書き出す。
/// 出力はNixのビルド成果物でリポジトリへはコミットしないため、nix fmtは掛けない。
let writeModel
    (skillDirectory: IAbsoluteDirectoryPath)
    (outputPath: IAbsoluteFilePath)
    : Task<unit> =
    task {
        outputPath.ParentDirectory.Create()
        do! File.WriteAllTextAsync(outputPath.PathExport, toJson (buildModelForm skillDirectory))
    }
