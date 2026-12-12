/// 型の値と文字列の表記の対応。
/// 値ごとに正規の表記を1つだけ定めて、出力は必ずその表記にする。
/// 入力は正規の表記に加えて別の表記も受け付けるので、
/// 書き手や出どころによる表記の揺れは、読んだ時点で1つの値へ畳まれる。
/// 知らない表記は読めずに落ちるので、語彙を増やす時は型へケースを足すことになる。
module BluePrompt.Appearance.Vocabulary

open Microsoft.FSharp.Reflection

/// 値1つの表記。
type Names =
    {
        /// 正規の表記。出力に使う。
        Canonical: string
        /// 入力でだけ受け付ける別の表記。
        Aliases: string list
    }

/// 正規の表記と別の表記からNamesを作る。
let names (canonical: string) (aliases: string list) : Names =
    { Canonical = canonical
      Aliases = aliases }

/// 全ての表記の後ろへ同じ語を足す。
/// 色の語彙から`black_hair`のような髪色の語彙を作る時に使う。
let withSuffix (suffix: string) (value: Names) : Names =
    { Canonical = value.Canonical + suffix
      Aliases = value.Aliases |> List.map (fun alias -> alias + suffix) }

/// 型の値と表記を相互に変換する語彙。
type Vocabulary<'T> =
    {
        /// 値を正規の表記にする。
        Render: 'T -> string
        /// 表記を値として読む。知らない表記ならNone。
        TryParse: string -> 'T option
    }

/// 語彙の定義が壊れていた時の理由。
exception VocabularyError of reason: string

/// 語の区切り。
[<Literal>]
let separator = "_"

/// 表記を引き当てる時の鍵。
/// 大文字と小文字、前後の空白、語の区切りの`-`と空白と`_`の違いを同じものとして扱う。
/// `fur-trimmed`と`fur_trimmed`のような揺れを、別の表記として1つ1つ挙げずに済ませる。
let key (text: string) : string =
    text.Trim().ToLowerInvariant().Replace('-', '_').Replace(' ', '_')

/// 値を持たないケースだけの判別共用体から語彙を作る。
/// ケースの一覧は型から取るので、表記を定める関数がmatchで全てのケースを尽くしていれば、
/// ケースを足した時に表記を書き忘れることがコンパイルで分かる。
/// 2つのケースが同じ表記を持っていたら、どちらとして読むのか決まらないので止める。
let ofUnion<'T when 'T: equality> (naming: 'T -> Names) : Vocabulary<'T> =
    let cases =
        FSharpType.GetUnionCases typeof<'T>
        |> List.ofArray
        |> List.map (fun case ->
            if case.GetFields().Length <> 0 then
                raise (VocabularyError $"%s{typeof<'T>.Name}の%s{case.Name}が値を持っているので語彙にできません")

            unbox<'T> (FSharpValue.MakeUnion(case, [||])))

    let entries =
        cases
        |> List.collect (fun case ->
            let value = naming case
            value.Canonical :: value.Aliases |> List.map (fun name -> key name, case))

    match
        entries
        |> List.countBy fst
        |> List.choose (fun (name, count) -> if count > 1 then Some name else None)
    with
    | [] -> ()
    | duplicated ->
        raise (
            VocabularyError $"""%s{typeof<'T>.Name}の表記が重なっています: %s{String.concat ", " duplicated}"""
        )

    let table = Map.ofList entries

    { Render = fun value -> (naming value).Canonical
      TryParse = fun text -> Map.tryFind (key text) table }

/// 表記の先頭から、前置きの語彙で読める語を剥がす。
/// 剥がした値と残りの表記を返し、前置きとして読める語が無ければNone。
/// `light_brown`のように複数の語からなる前置きを取りこぼさないように、長い方から試す。
let splitPrefix (prefix: Vocabulary<'P>) (text: string) : ('P * string) option =
    let words = (key text).Split separator

    seq { words.Length - 1 .. -1 .. 1 }
    |> Seq.tryPick (fun length ->
        prefix.TryParse(String.concat separator (Array.take length words))
        |> Option.map (fun value -> value, String.concat separator (Array.skip length words)))

/// 表記の末尾から、後置きの語彙で読める語を剥がす。
/// 残りの表記と剥がした値を返し、後置きとして読める語が無ければNone。
/// `coat_on_shoulders`の`on_shoulders`のように、後ろへ付く語を読むのに使う。
let splitSuffix (suffix: Vocabulary<'S>) (text: string) : (string * 'S) option =
    let words = (key text).Split separator

    seq { words.Length - 1 .. -1 .. 1 }
    |> Seq.tryPick (fun length ->
        suffix.TryParse(String.concat separator (Array.skip (words.Length - length) words))
        |> Option.map (fun value ->
            String.concat separator (Array.take (words.Length - length) words), value))
