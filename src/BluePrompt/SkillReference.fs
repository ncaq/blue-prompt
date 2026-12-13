/// スキルの本文からリンクされた参照ファイルの解決。
/// 本文を別の形式へ写すターゲットが、参照ファイルを一緒に運ぶか、
/// 運べないなら止まるかを決めるための部品。
module BluePrompt.SkillReference

open System
open Singulink.IO
open XParsec
open XParsec.CharParsers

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
        // 内容はスキルディレクトリの外へ運ばれるため、スキルディレクトリの外は参照させない。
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
