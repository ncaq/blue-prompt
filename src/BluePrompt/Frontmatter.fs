/// SKILL.mdとcharacter.mdとsupplement.mdのYAMLフロントマターの読み取り。
/// スキルのファイルを読むモジュールが同じ解釈を共有するための部品。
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
      Knowledge: string
      Aliases: string }

/// フロントマターをFieldsへ読むYAMLのデシリアライザ。
/// `user-invocable`のようにこのリポジトリが読まない項目はRawとして写すだけなので、
/// 型に無い項目があっても失敗させない。
let private yamlDeserializer =
    DeserializerBuilder()
        .WithNamingConvention(HyphenatedNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build()

/// 区切り行に挟まれたフロントマターの、空ではない項目の値を引く関数と、
/// 区切り行の中の行の並びと、その後ろの本文。
type private Divided =
    { Field: (Fields -> string) -> string option
      Lines: string list
      Body: string }

/// ファイルの内容をフロントマターの項目と本文へ分ける。
/// 区切り行が欠けていたりYAMLとして読めなかったりすれば、failで止める。
let private divide (fail: string -> Divided) (content: string) : Divided =
    let normalized = normalizeNewlines content

    match Parse.tryPrefix block normalized with
    | None when Parse.startsWith delimiterLine normalized -> fail "フロントマターの閉じ---がありません"
    | None -> fail "フロントマターの開始---がありません"
    | Some struct (lines, body) ->
        let fields =
            try
                // 項目が1つも無いフロントマターは、空の文書としてnullに読まれる。
                match box (yamlDeserializer.Deserialize<Fields>(String.concat "\n" lines)) with
                | null -> Ok None
                | parsed -> Ok(Some(parsed :?> Fields))
            with :? YamlException as error ->
                Error $"フロントマターをYAMLとして読めません: %s{error.Message}"

        match fields with
        | Error message -> fail message
        | Ok fields ->
            { Field =
                fun select ->
                    fields
                    |> Option.bind (fun fields ->
                        match select fields with
                        | Str.NullOrEmpty -> None
                        | Str.NonEmpty value -> Some value)
              Lines = lines
              Body = body.Trim() }

/// カンマ区切りの値を、前後の空白を落とした空ではない要素の並びへ分ける。
/// 書かれていない値は空の並びになる。
let private commaSeparated (value: string option) : string list =
    value
    |> Option.toList
    |> List.collect (fun value -> List.ofArray (value.Split ','))
    |> List.choose (fun name ->
        match name.Trim() with
        | Str.NullOrEmpty -> None
        | Str.NonEmpty trimmed -> Some trimmed)

/// ファイルの内容からフロントマターの要素と、その後ろの本文を取り出す。
/// 必須の要素が欠けているなど形式が想定と異なる場合は、
/// 生成を黙って続けずSkillFormatErrorで止める。
/// 省略できる要素は、書かれていなければ空の値として扱う。
/// pathは内容を読んだファイルで、失敗した時の手掛かりになる。
let parse (path: IAbsoluteFilePath) (content: string) : Frontmatter =
    let fail message = raise (SkillFormatError(path, message))
    let divided = divide fail content

    let required key select =
        match divided.Field select with
        | Some value -> value
        | None -> fail $"フロントマターに%s{key}がありません"

    { Name = required "name" _.Name
      Description = required "description" _.Description
      // knowledge:は紐付けの無いスキルでは書かないため、
      // 欠けていることを失敗とせず空の一覧として扱う。
      Knowledge = commaSeparated (divided.Field _.Knowledge)
      Body = divided.Body
      Raw = String.concat "\n" (delimiter :: divided.Lines @ [ delimiter ]) }

/// 生徒個別スキルとプレイアブルではない登場人物のスキルへ、手で書き足す補足。
type Supplement =
    {
        /// wikiruのページ名とフルネームの他に、その人物を指す名前。
        /// スキルの説明へ並べて、別の名前で尋ねられた時にもスキルが引かれるようにする。
        Aliases: string list
        /// ナレッジの手前へ置く、使う時の注意の補足。空なら節を置かない。
        Body: string
    }

/// 補足のファイルの内容をフロントマターと本文へ読む。
/// 項目は全て省略できるが、区切り行が欠けていたりYAMLとして読めなかったりすればSkillFormatErrorで止める。
let parseSupplement (path: IAbsoluteFilePath) (content: string) : Supplement =
    let divided =
        divide (fun message -> raise (SkillFormatError(path, message))) content

    { Aliases = commaSeparated (divided.Field _.Aliases)
      Body = divided.Body }

/// ファイルの内容からフロントマターを落とした本文。
/// フロントマターが無い内容はそのまま返す。
/// フロントマターはClaude Codeがスキルを選ぶための情報で、
/// Knowledgeとしては本文だけが要る。
let strip (content: string) : string =
    let normalized = normalizeNewlines content

    match Parse.tryPrefix block normalized with
    | Some struct (_, body) -> body.Trim()
    | None -> normalized
