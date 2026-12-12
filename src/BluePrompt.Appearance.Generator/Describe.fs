/// 立ち絵を見せて、モデルに見た目を文章で書かせる。
/// モデルを1つ決めて、全ての見た目を順に回す。
///
/// モデルへ渡すのは、指示と立ち絵だけにする。
/// 対象の名前もdanbooruのタグも渡さない。
/// この段階では先入観を持たせずに立ち絵を見させて、見えたものをなるべく多く書かせる。
/// タグとの突き合わせと、要らない記述の削ぎ落としは、複数のモデルの出力を統合する段階が担う。
///
/// モデルを外側、見た目を内側のループにするのは、
/// ローカルのモデルはVRAMに1つしか載らず、入れ替えに時間がかかるため。
/// 見た目ごとにモデルを切り替えると、入れ替えの時間が見た目の数だけ掛かる。
///
/// 出力は、見た目ごとの作業ディレクトリへ、モデルごとに別のファイルとして置く。
/// 出力は作り直せるものなので、立ち絵と同じくリポジトリへは置かない。
module BluePrompt.Appearance.Generator.Describe

open System
open System.IO
open System.Security.Cryptography
open System.Text
open System.Text.Json.Serialization
open System.Threading.Tasks
open Singulink.IO
open BluePrompt

/// 出力と一緒に置く、その出力を作った時の記録。
type Record =
    {
        /// 書かせたモデルの名前。
        Model: string
        /// 入力の要約。モデルと指示と立ち絵のどれかが変わると、値が変わる。
        Digest: string
        /// 書かせた時刻。
        DescribedAt: DateTimeOffset
        /// 書かせた時に、モデルへ渡したオプション。
        /// モデルの側の失敗でやり直した出力は、温度が0ではない。
        /// この欄を足す前に書いた記録も読めるように、無いことを表せる型で持つ。
        Options: Skippable<Ollama.Options>
    }

/// 立ち絵がまだ取得されていなかった時の、対象の名前。
exception PortraitMissing of name: string with
    override this.Message =
        $"%s{this.name}の立ち絵がありません。\n"
        + $"`blue-prompt-appearance portrait --root . --name %s{this.name}`で取得してください。"

/// モデルの名前を、ファイルの名前として使える形にする。
/// モデルの名前は`gemma4-31b-mtp:q4_k_m`のように、ファイルの名前に使えない文字を含む。
let fileStem (model: string) : string =
    model
    |> String.map (fun c ->
        if Char.IsAsciiLetterOrDigit c || c = '.' || c = '_' || c = '-' then
            c
        else
            '-')

/// モデルが書いた文章を置くファイル。nameは対象の名前(Roster.slug)。
let outputFile
    (directory: IAbsoluteDirectoryPath)
    (name: string)
    (model: string)
    : IAbsoluteFilePath =
    Portrait.workDirectory directory name
    + Paths.parseRelativeFile $"%s{fileStem model}.md"

/// 出力を作った時の記録を置くファイル。
let recordFile
    (directory: IAbsoluteDirectoryPath)
    (name: string)
    (model: string)
    : IAbsoluteFilePath =
    Portrait.workDirectory directory name
    + Paths.parseRelativeFile $"%s{fileStem model}.json"

/// 入力の要約。モデルと指示と立ち絵のどれかが変わると、値が変わる。
/// 出力が今の入力から作ったものかどうかを、作り直す前に見分けるために使う。
let digest (model: string) (prompt: string) (image: byte array) : string =
    use hash = IncrementalHash.CreateHash HashAlgorithmName.SHA256

    // 部分の切れ目が変わっても同じ値にならないように、長さを挟んでから中身を足す。
    for part in [ Encoding.UTF8.GetBytes model; Encoding.UTF8.GetBytes prompt; image ] do
        hash.AppendData(BitConverter.GetBytes part.LongLength)
        hash.AppendData part

    Convert.ToHexStringLower(hash.GetHashAndReset())

/// 対象1つの結果。
[<Struct>]
type Outcome =
    /// モデルに書かせて保存した。
    | Described
    /// 今の入力から作った出力が既にあったので、書かせなかった。
    | Skipped
    /// モデルが書けなかった。理由を持つ。出力は置いていない。
    | Failed of reason: string

/// 今の入力から作った出力が既にあるかどうか。
/// 文章と記録の両方があり、記録の要約が今の入力と同じ時だけ、あるとみなす。
let private upToDate
    (output: IAbsoluteFilePath)
    (record: IAbsoluteFilePath)
    (current: string)
    : Task<bool> =
    task {
        if output.Exists && record.Exists then
            let! json = File.ReadAllTextAsync record.PathExport
            return (JsonCodec.deserialize<Record> json).Digest = current
        else
            return false
    }

/// 立ち絵を読む。取得されていなければ、取得のコマンドを伝えて止まる。
let private readPortrait (directory: IAbsoluteDirectoryPath) (name: string) : Task<byte array> =
    match Portrait.existing Portrait.Standing directory name with
    | Some file -> File.ReadAllBytesAsync file.PathExport
    | None -> raise (PortraitMissing name)

/// 見た目を先頭から順に、モデルに文章で書かせて保存する。
/// writeは、指示と立ち絵を受け取って、モデルが書いた文章と、その時にモデルへ渡したオプションを返す。
/// modelは出力のファイルの名前と記録に使う、そのモデルの名前。
/// promptは全ての見た目で共通の指示。
/// namesは対象の名前(Roster.slug)。
///
/// 今の入力から作った出力が既にある見た目は書かせない。
/// 途中で止まっても続きから再開できて、指示を直した時は全ての見た目が作り直される。
///
/// モデルが書けなかった見た目があっても、そこで止めずに次の見た目へ進む。
/// 数百件を1時間ほど掛けて回すので、1件の失敗で残りが全て止まると、やり直しの手間が大きいため。
/// 書けなかった見た目は結果に理由を持たせて返す。出力は置かないので、次の実行でもう一度試される。
/// progressは1件終わるたびに呼ばれる。
let describe
    (write: string -> byte array -> Task<string * Ollama.Options>)
    (model: string)
    (prompt: string)
    (directory: IAbsoluteDirectoryPath)
    (progress: string -> Outcome -> unit)
    (names: string list)
    : Task<(string * Outcome) list> =
    task {
        let results = ResizeArray()

        for name in names do
            let output = outputFile directory name model
            let record = recordFile directory name model
            let! image = readPortrait directory name
            let current = digest model prompt image
            let! skip = upToDate output record current

            let! outcome =
                task {
                    if skip then
                        return Skipped
                    else
                        let! written =
                            task {
                                try
                                    let! answer = write prompt image
                                    return Ok answer
                                with error ->
                                    return Error error.Message
                            }

                        match written with
                        | Error reason -> return Failed reason
                        | Ok(text, options) ->
                            // 記録を後から書く。途中で止まった時に、古い文章へ新しい記録が付かないようにする。
                            do! File.WriteAllTextAsync(output.PathExport, text + "\n")

                            do!
                                File.WriteAllTextAsync(
                                    record.PathExport,
                                    JsonCodec.serialize
                                        { Model = model
                                          Digest = current
                                          DescribedAt = DateTimeOffset.Now
                                          Options = Include options }
                                )

                            return Described
                }

            progress name outcome
            results.Add(name, outcome)

        return List.ofSeq results
    }
