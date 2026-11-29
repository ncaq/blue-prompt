/// SKILL.mdとcharacter.mdのYAMLフロントマターの読み取り。
/// Modelを組み立てるOpenWebuiと、Knowledgeを組み立てるOpenWebuiKnowledgeと、
/// 本文を生成するRolePlayが同じ解釈を必要とするため、それらより前に置く。
module BluePrompt.Frontmatter

open Singulink.IO
open XParsec
open YamlDotNet.Core
open YamlDotNet.Serialization
open YamlDotNet.Serialization.NamingConventions
open BluePrompt.SkillFile

/// フロントマターと、その後ろの本文。
///
/// Knowledgeは省略可能なknowledge:行で、
/// そのスキルがOpen WebUIで参照するKnowledgeコレクションの名前を並べる。
/// Claude Codeではスキルを会話の途中で読み込めるが、
/// Open WebUIのModelは会話の入口を選ぶだけで他のModelを読み込めないため、
/// 参照させたいナレッジをModelへ紐付ける必要がある。
type Frontmatter =
    {
        Name: string
        Description: string
        Knowledge: string list
        Body: string
        /// 区切り行を含むフロントマターの生テキスト。
        /// 解釈した要素から組み直すと、
        /// このリポジトリが読まない項目を書き足した時に黙って落ちるため、
        /// 生成物へそのまま写したい呼び出し元のために持つ。
        Raw: string
    }

/// フロントマターの区切り行。
[<Literal>]
let private delimiter = "---"

/// フロントマターの区切りだけの行。
let private delimiterLine: Parse.TextParser<unit> =
    Parse.lineChoose (fun line -> if line = delimiter then Some() else None)

/// 区切り行に挟まれたフロントマターの行の並びと、その後ろの本文。
/// 閉じの区切り行が無ければ読めない。
let private block: Parse.TextParser<struct (string list * string)> =
    let fieldLines: Parse.TextParser<string list> =
        many (Parse.lineChoose (fun line -> if line = delimiter then None else Some line))
        |>> List.ofSeq

    delimiterLine >>. fieldLines .>> delimiterLine .>>. Parse.restOfInput

/// 改行コードを`\n`へ揃える。区切り行を行として読むための前処理。
let private normalizeNewlines (content: string) : string = content.Replace("\r\n", "\n")

/// フロントマターのうち、このリポジトリが読む項目。
/// 書かれていない項目はnullとして読まれる。
/// YamlDotNetが引数無しで作ってから値を書き込むため、CLIMutableにする。
/// privateにするとYamlDotNetが型を作れずに読み込みが失敗する。
[<CLIMutable>]
type Fields =
    { Name: string
      Description: string
      Knowledge: string }

/// フロントマターをFieldsへ読むYAMLのデシリアライザ。
/// `user-invocable`のようにこのリポジトリが読まない項目はRawとして写すだけなので、
/// 型に無い項目があっても失敗させない。
let private yamlDeserializer =
    DeserializerBuilder()
        .WithNamingConvention(HyphenatedNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build()

/// ファイルの内容からフロントマターの要素と、その後ろの本文を取り出す。
/// 必須の要素が欠けているなど形式が想定と異なる場合は、
/// 生成を黙って続けずSkillFormatErrorで止める。
/// 省略できる要素は、書かれていなければ空の値として扱う。
/// pathは内容を読んだファイルで、失敗した時の手掛かりになる。
let parse (path: IAbsoluteFilePath) (content: string) : Frontmatter =
    let fail message = raise (SkillFormatError(path, message))

    let normalized = normalizeNewlines content

    match Parse.tryPrefix block normalized with
    | None when Parse.startsWith delimiterLine normalized -> fail "フロントマターの閉じ---がありません"
    | None -> fail "フロントマターの開始---がありません"
    | Some struct (lines, body) ->
        let fields =
            try
                // 項目が1つも無いフロントマターは、空の文書としてnullに読まれる。
                match box (yamlDeserializer.Deserialize<Fields>(String.concat "\n" lines)) with
                | null -> None
                | parsed -> Some(parsed :?> Fields)
            with :? YamlException as error ->
                fail $"フロントマターをYAMLとして読めません: %s{error.Message}"

        let field (select: Fields -> string) : string option =
            fields
            |> Option.bind (fun fields ->
                match select fields with
                | Str.NullOrEmpty -> None
                | Str.NonEmpty value -> Some value)

        let required key select =
            match field select with
            | Some value -> value
            | None -> fail $"フロントマターに%s{key}がありません"

        // knowledge:は紐付けの無いスキルでは書かないため、
        // 欠けていることを失敗とせず空の一覧として扱う。
        let knowledge =
            field _.Knowledge
            |> Option.toList
            |> List.collect (fun value -> List.ofArray (value.Split ','))
            |> List.choose (fun name ->
                match name.Trim() with
                | Str.NullOrEmpty -> None
                | Str.NonEmpty trimmed -> Some trimmed)

        { Name = required "name" _.Name
          Description = required "description" _.Description
          Knowledge = knowledge
          Body = body.Trim()
          Raw = String.concat "\n" (delimiter :: lines @ [ delimiter ]) }

/// ファイルの内容からフロントマターを落とした本文。
/// フロントマターが無い内容はそのまま返す。
/// フロントマターはClaude Codeがスキルを選ぶための情報で、
/// Knowledgeとしては本文だけが要る。
let strip (content: string) : string =
    let normalized = normalizeNewlines content

    match Parse.tryPrefix block normalized with
    | Some struct (_, body) -> body.Trim()
    | None -> normalized
