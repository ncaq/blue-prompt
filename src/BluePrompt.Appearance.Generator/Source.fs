/// 見た目の値を、その値を作るF#のソースとして書き出す。
/// 1つの姿につき1つのファイルにして、生成物のプロジェクト(BluePrompt.Appearance.Generated)へ置く。
/// 対象の名前から見た目を引く索引も、同じプロジェクトへ書き出す。
/// 本体(BluePrompt)は索引を通して見た目を読み、role-playスキルの本文へ載せる。
///
/// 書き出す形は、人が見た目を手で書く時と同じにする。
/// `empty`から値のある枠だけを`{ empty with ... }`で埋め、
/// 身に着けるものは`wear`へ`withColor`などをパイプで繋ぐ。
/// 生成したソースを人が読んで立ち絵と見比べる時に、
/// テストや手書きの見た目と同じ書き方のまま読めるようにするため。
///
/// 生成したソースは手で直さない。生成し直すたびに全てのファイルを上書きするので、手で直した値は消える。
/// 値が誤っている時は、語彙や読み取りの規則や検索クエリの側を直して、生成し直す。
///
/// 型ごとの書き方を持たず、リフレクションで値の形を辿る。
/// 枠や語彙を足しても、ここを直さずに書き出せる。
///
/// 行の長さや折り返しは気にせずに書き出して、生成のコマンドが最後に`nix fmt`で整形する。
/// 他の生成物と同じく、コミットする形を整形の結果に揃えるため。
module BluePrompt.Appearance.Generator.Source

open System
open System.Collections
open System.IO
open System.Threading.Tasks
open Microsoft.FSharp.Reflection
open Singulink.IO
open BluePrompt
open BluePrompt.Appearance.Type

/// 型が、型引数を1つ取る決まった型かどうか。
let private isGeneric (definition: Type) (ty: Type) : bool =
    ty.IsGenericType && ty.GetGenericTypeDefinition() = definition

/// 値を持たない判別共用体の値を、ケースの名前にする。
/// 見た目の型のケースの名前はモジュールの中で重ならないので、型の名前で修飾しない。
/// 重なっていないことはテストで確かめている。
let private caseName (ty: Type) (value: obj) : string =
    match FSharpValue.GetUnionFields(value, ty) with
    | case, [||] -> case.Name
    | case, _ -> invalidOp $"値を持つケースは書き出せません: %s{ty.Name}.%s{case.Name}"

/// オプションの値を取り出す。Noneは実行時にはnullで表される。
let private optionValue (ty: Type) (value: obj) : obj option =
    if isNull value then
        None
    else
        Some((FSharpValue.GetUnionFields(value, ty) |> snd)[0])

/// リストの要素を取り出す。
let private listItems (value: obj) : obj list =
    (value :?> IEnumerable) |> Seq.cast<obj> |> List.ofSeq

/// 判別共用体の値のリストを、`[ Open; OffShoulder ]`の形にする。
let private caseList (ty: Type) (value: obj) : string =
    let element = ty.GetGenericArguments()[0]
    let cases = listItems value |> List.map (caseName element) |> String.concat "; "
    $"[ %s{cases} ]"

/// 枠の値1つを、1行の式にする。
let private item (ty: Type) (value: obj) : string =
    if isGeneric typedefof<Colored<_>> ty then
        // 色を持てるもの。フィールドは種類、色の順。
        let fields = FSharpType.GetRecordFields ty
        let kind = caseName fields[0].PropertyType (fields[0].GetValue value)

        match optionValue fields[1].PropertyType (fields[1].GetValue value) with
        | Some color -> $"tinted %s{caseName typeof<Color> color} %s{kind}"
        | None -> $"untinted %s{kind}"
    elif isGeneric typedefof<Garment<_>> ty then
        // 身に着けるもの。フィールドは種類、色、細部、着方の順。
        let fields = FSharpType.GetRecordFields ty
        let kind = caseName fields[0].PropertyType (fields[0].GetValue value)

        let color =
            optionValue fields[1].PropertyType (fields[1].GetValue value)
            |> Option.map (fun color -> $"withColor %s{caseName typeof<Color> color}")

        /// 空でないリストのフィールドを、組み立て関数の呼び出しにする。
        let listCall (name: string) (index: int) : string option =
            let items = fields[index].GetValue value

            if List.isEmpty (listItems items) then
                None
            else
                Some $"%s{name} %s{caseList fields[index].PropertyType items}"

        [ Some $"wear %s{kind}"
          color
          listCall "withDetails" 2
          listCall "withWearing" 3 ]
        |> List.choose id
        |> String.concat " |> "
    elif FSharpType.IsUnion ty then
        caseName ty value
    else
        invalidOp $"書き出し方の分からない型です: %s{ty.Name}"

/// 行を字下げする。
let private pad (width: int) (line: string) : string = String(' ', width) + line

/// 最後の行の後ろへ文字列を足す。
let private appendToLast (suffix: string) (lines: string list) : string list =
    match List.rev lines with
    | last :: rest -> List.rev ((last + suffix) :: rest)
    | [] -> []

/// 見た目の部位のような、枠を並べたレコードかどうか。
/// 色を持てるものと身に着けるものもレコードだが、枠の値なので除く。
let private isSlotRecord (ty: Type) : bool =
    FSharpType.IsRecord ty && not ty.IsGenericType

/// レコードを、空の値から変わった枠だけを書くレコード式の行にする。
/// pathは空の値を指す式(`empty.Head`)。
/// 全ての枠が変わっている時は、`with`を使わずに新しいレコードとして書く。
/// 全てのフィールドを書き換える`with`は、リントが新しいレコードにするよう求めるため。
let rec private recordLines (path: string) (ty: Type) (empty: obj) (value: obj) : string list =
    let fields = FSharpType.GetRecordFields ty |> List.ofArray

    let changed =
        fields
        |> List.filter (fun field -> not (obj.Equals(field.GetValue empty, field.GetValue value)))

    let body =
        changed
        |> List.collect (fun field ->
            fieldLines
                $"%s{path}.%s{field.Name}"
                field.Name
                field.PropertyType
                (field.GetValue empty)
                (field.GetValue value))

    let lines =
        match changed.Length = fields.Length, body with
        | true, first :: rest -> $"{{ %s{first}" :: (rest |> List.map (pad 2))
        | _ -> $"{{ %s{path} with" :: (body |> List.map (pad 4))

    appendToLast " }" lines

/// 枠1つを、`名前 = 値`の行にする。
and private fieldLines
    (path: string)
    (name: string)
    (ty: Type)
    (empty: obj)
    (value: obj)
    : string list =
    if isSlotRecord ty then
        $"%s{name} =" :: (recordLines path ty empty value |> List.map (pad 4))
    elif isGeneric typedefof<_ list> ty then
        let element = ty.GetGenericArguments()[0]
        let items = listItems value |> List.map (item element) |> String.concat "; "
        [ $"%s{name} = [ %s{items} ]" ]
    elif isGeneric typedefof<_ option> ty then
        match optionValue ty value with
        | Some inner -> [ $"%s{name} = Some %s{item (ty.GetGenericArguments()[0]) inner}" ]
        | None -> [ $"%s{name} = None" ]
    else
        invalidOp $"書き出し方の分からない枠です: %s{name}"

/// 対象の名前から、モジュールとファイルの名前を導く。
/// 対象の名前は語を`-`で繋いでいるので、語の頭を大文字にして繋ぐ(yuuka-track → YuukaTrack)。
let moduleName (name: string) : string =
    name.Split '-'
    |> Array.map (fun word -> $"%c{Char.ToUpperInvariant word[0]}%s{word.Substring 1}")
    |> String.concat ""

/// 見た目を、その値を作るF#のソースにする。整形する前の形で、長い行は折り返していない。
/// nameは対象の名前で、queryはその見た目のタグを集めた検索クエリ。
let render (name: string) (query: string) (appearance: Appearance) : string =
    let value =
        if appearance = empty then
            [ "let appearance: Appearance = empty" ]
        else
            "let appearance: Appearance ="
            :: (recordLines "empty" typeof<Appearance> (box empty) (box appearance)
                |> List.map (pad 4))

    [ "/// danbooruで一緒に付いていることの多いタグから生成した見た目。"
      "/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。"
      "/// タグを集めた検索クエリ:"
      "///"
      $"///     %s{query}"
      $"module BluePrompt.Appearance.Generated.%s{moduleName name}"
      ""
      "open BluePrompt.Appearance.Type"
      "" ]
    @ value
    @ [ "" ]
    |> String.concat "\n"

/// 索引のモジュールとファイルの名前。
[<Literal>]
let indexModuleName = "Index"

/// 対象の名前から見た目を引く索引を、F#のソースにする。整形する前の形。
/// 見た目のモジュールは同じ名前空間にあるので、モジュールの名前だけで指す。
/// 索引は全ての見た目のモジュールを参照するので、生成物のプロジェクトでは最後にコンパイルする。
let renderIndex (names: string list) : string =
    let value =
        match names with
        | [] -> [ "let all: Map<string, Appearance> = Map.empty" ]
        | names ->
            /// 索引の1件。リストの括弧の分だけ、先頭の項目とそれ以降で字下げが変わる。
            let entry (index: int) (name: string) : string =
                let opening = if index = 0 then "[ " else "  "
                pad 8 $"""%s{opening}"%s{name}", %s{moduleName name}.appearance"""

            [ "let all: Map<string, Appearance> ="; "    Map" ]
            @ appendToLast " ]" (List.mapi entry names)

    [ "/// 対象の名前から、生成した見た目を引く索引。"
      "/// 名前は、生徒のスラッグか、衣装のスラッグを`-`で繋いだもの(yuuka、yuuka-track)。"
      "/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。"
      $"module BluePrompt.Appearance.Generated.%s{indexModuleName}"
      ""
      "open BluePrompt.Appearance.Type"
      "" ]
    @ value
    @ [ "" ]
    |> String.concat "\n"

/// 見た目のソースを書き出した結果。
type Written =
    {
        /// 書き出したファイル。見た目のソースの後に、索引が続く。
        Files: IAbsoluteFilePath list
        /// 対象に無くなったので消した、以前の生成物。
        Removed: IAbsoluteFilePath list
    }

/// 同じファイルへ書き出すことになる対象の名前。
exception ModuleNameConflict of moduleName: string * names: string list with
    override this.Message =
        let names = String.concat ", " this.names
        $"複数の対象が同じモジュールの名前%s{this.moduleName}になります: %s{names}"

/// 見た目のソースを、対象ごとに1つのファイルとしてディレクトリへ書き出す。
/// 対象の名前から見た目を引く索引も書き出す。
/// 整形はしない。書き出したファイルを呼び出し側が`nix fmt`へ渡す。
/// 整形をここで呼ぶと、flakeの無い一時ディレクトリでは実行できず、書き出しと削除をテストできないため。
///
/// ディレクトリにあるF#のソースのうち、今回書き出さなかったものは消す。
/// 対象の名前が変わったり対象が無くなったりした時に、古い見た目がコンパイルされ続けないようにするため。
/// ディレクトリは生成物だけを置く場所で、手で書いたソースを置かない。
let writeAll
    (directory: IAbsoluteDirectoryPath)
    (appearances: (DanbooruSnapshot.Target * Appearance) list)
    : Task<Written> =
    // 名前の衝突はタスクの外で確かめる。
    // タスクの中でmatchの片方だけが例外を投げる形にすると、
    // コンパイラが実行できないILを出して、実行時にInvalidProgramExceptionになった。
    // 索引も同じディレクトリのモジュールなので、索引と同じ名前になる対象も衝突として止める。
    (indexModuleName, "(索引)")
    :: (appearances |> List.map (fun (target, _) -> moduleName target.Name, target.Name))
    |> List.groupBy fst
    |> List.tryFind (fun (_, group) -> group.Length > 1)
    |> Option.iter (fun (conflict, group) ->
        raise (ModuleNameConflict(conflict, group |> List.map snd)))

    let files =
        appearances
        |> List.map (fun (target, appearance) ->
            directory + Paths.parseRelativeFile $"%s{moduleName target.Name}.fs",
            render target.Name target.Query appearance)
        |> fun sources ->
            sources
            @ [ directory + Paths.parseRelativeFile $"%s{indexModuleName}.fs",
                renderIndex (appearances |> List.map (fun (target, _) -> target.Name)) ]

    task {
        directory.Create()

        for file, source in files do
            do! File.WriteAllTextAsync(file.PathExport, source)

        let written = files |> List.map (fun (file, _) -> file.PathExport) |> Set.ofList

        let stale =
            directory.GetChildFiles "*.fs"
            |> List.ofSeq
            |> List.filter (fun file -> not (written.Contains file.PathExport))

        for file in stale do
            file.Delete()

        return
            { Files = files |> List.map fst
              Removed = stale }
    }
