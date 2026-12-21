/// スキルをMetaのMuseのカスタムスキルの形式へ変換する。
///
/// Museのカスタムスキルはプラグインの単位を持たないので、
/// 書き出し先の1つのディレクトリへ全てのスキルをフラットに並べる。
/// Museは`~/workspace/custom-skills/`の下を1段深い配置まで拾うことを実測しているので、
/// 書き出し先はその直下でも、home-managerモジュールが接続する`blue-prompt/`のような1段下でも構わない。
/// スキルごとのディレクトリには、フロントマターを持たないSKILL.mdと、
/// name・title・description・category・include_in_promptを書いたskill.yamlを置く。
/// スキルの名前はsnake_caseでディレクトリの名前と一致し、全てのスキルで一意である必要がある。
///
/// 入力はコミット済みの`plugins/`の生成物にする。
/// MuseのVMにはwikiruやdanbooruのスナップショットが無く、
/// role-playスキルを入力から組み立て直すことはできないため。
///
/// 設計の経緯は https://github.com/ncaq/blue-prompt/issues/263 にある。
module BluePrompt.Muse

open System
open System.IO
open System.Threading.Tasks
open Singulink.IO
open XParsec
open XParsec.CharParsers
open XParsec.Parsers
open YamlDotNet.Serialization
open YamlDotNet.Serialization.NamingConventions

/// このリポジトリが書き出すスキルの名前の接頭辞。
/// 書き出し先には他のカスタムスキルも並ぶので、
/// 同期で消してよいのはこの接頭辞を持つディレクトリだけになる。
[<Literal>]
let namePrefix = "blue_prompt_"

/// 全てのスキルのcategory。
/// Museの既存のカテゴリではないが、新しい値でもスキル検索に載ることを確かめてある。
[<Literal>]
let category = "blue-prompt"

/// 変換したスキルの名前がプラグインを跨いで重なった。
/// Museは名前でスキルを区別するので、片方が黙って上書きされる前に止める。
exception NameCollision of names: string list

/// skill.yamlの中身。
/// キーはsnake_caseで、項目の並びがそのままファイルの並びになる。
type SkillYaml =
    { Name: string
      Title: string
      Description: string
      Category: string
      IncludeInPrompt: bool }

/// skill.yamlのファイル名。
let private skillYaml: IRelativeFilePath = Paths.parseRelativeFile "skill.yaml"

/// ケバブケースの名前をsnake_caseにする。
let private snakeCase (name: string) : string = name.Replace('-', '_')

/// Museのスキルの名前。
/// プラグインごとに有無を決めず全てのスキルへプラグイン名を前置して、
/// Museのシステムスキルや他のカスタムスキルとも、プラグインを跨いでも衝突しないようにする。
let skillName (pluginName: string) (name: string) : string =
    $"%s{namePrefix}%s{snakeCase pluginName}_%s{snakeCase name}"

/// Museのスキルの名前として使える、小文字の英字と数字とアンダースコアだけの並び。
let private validName: Parse.TextParser<unit> =
    skipMany1Satisfies (fun c -> Char.IsAsciiLetterLower c || Char.IsAsciiDigit c || c = '_')
    >>. eof

/// ハブになるスキルのtitle。
///
/// この2つはdescriptionが英語の説明文で日本語の名前を持たないため、
/// 日本語の問いかけでスキル検索に届かなかった。
/// descriptionはClaude向けの文面のまま変えず、Muse向けのtitleへ日本語の機能語を入れて届くようにする。
/// どのスキルからも参照されないcharacter-index-by-groupへ辿り着けるように、
/// 2つともinclude_in_promptで毎回の会話の一覧へ載せる。
let private hubTitles: Map<string, string> =
    Map
        [ "appellation", "キャラ呼称表(一人称・呼び方・あだ名)"
          "character-index-by-group", "学校別キャラクター一覧(所属・部活)" ]

/// ナレッジのスキルのtitleへ付ける印。
/// role-playとナレッジは同じキャラの名前を持つので、
/// スキル検索の結果で見分けられるように、従のナレッジの側へ印を付ける。
[<Literal>]
let knowledgeTitlePrefix = "資料: "

/// role-playスキルのdescriptionから演じるキャラの名前を読む。
let private rolePlayName: Parse.TextParser<string> =
    pstring "Role-play as "
    >>. manyCharsTill anyChar (pstring " of Blue Archive." >>. eof)
    |>> fst

/// ナレッジのスキルのdescriptionから事実を引けるキャラの名前を読む。
/// 別名を添えたdescriptionでは、別名の手前までを名前とする。
let private knowledgeName: Parse.TextParser<string> =
    pstring "Facts about Blue Archive "
    >>. (pstring "student " <|> pstring "character ")
    >>. manyCharsTill anyChar ((pstring "." >>. eof) <|> (pstring ", also known as " >>% ()))
    |>> fst

/// スキルのtitleを決める。
/// descriptionの形から名前を読めないスキルは、推測で名前を作らずSkillFormatErrorで止める。
/// descriptionの形を変えた時に、titleが黙って崩れないようにするため。
let titleOf (path: IAbsoluteFilePath) (name: string) (description: string) : string =
    match Map.tryFind name hubTitles with
    | Some title -> title
    | None ->
        match Parse.tryPrefix rolePlayName description with
        | Some character -> character
        | None ->
            match Parse.tryPrefix knowledgeName description with
            | Some character -> knowledgeTitlePrefix + character
            | None ->
                raise (
                    SkillFile.SkillFormatError(
                        path,
                        $"descriptionからMuseのtitleを導けません: %s{description}"
                    )
                )

/// スキルの名前を構成する文字。
let private isNameChar (c: char) : bool =
    Char.IsAsciiLetterOrDigit c || c = '-' || c = '_'

/// 名前を構成する文字の、途中から始まらない最長の並び。
/// `costume-hare-camp`の中の`costume-hare`や、
/// 書き換えた後の名前に含まれる`appellation`を拾わないようにする。
let private nameToken: Parse.TextParser<string> =
    fun reader ->
        let inName =
            reader.Index > 0
            && (match reader.Input.TryItem(reader.Index - 1) with
                | ValueSome c -> isNameChar c
                | ValueNone -> false)

        if inName then
            fail (Message "名前の途中です") reader
        else
            many1Chars (satisfy isNameChar) reader

/// 本文が参照するナレッジのスキルの名前を、Museの名前へ書き換える。
///
/// role-playの本文は、フロントマターの`knowledge:`に並べたスキルを、
/// 箇条書きや「appellationのナレッジ」のような素の名前で参照している。
/// Museではスキルの名前が変わるので、同じ名前の箇所を全て書き換える。
/// 書き換える対象を`knowledge:`の名前に限るのは、
/// role-playのスキルの名前の`hare`のような短い名前が、
/// 見た目の節のdanbooruのタグのような関係の無い箇所にも現れるため。
///
/// `knowledge:`の名前が本文に1つも無ければSkillFormatErrorで止める。
/// テンプレートの書き方を変えた時に、参照が黙って切れないようにするため。
let renameKnowledge
    (path: IAbsoluteFilePath)
    (rename: string -> string)
    (knowledge: string list)
    (body: string)
    : string =
    let names = Set.ofList knowledge

    let referenced = Parse.findAll nameToken body |> List.map _.Value |> Set.ofList

    match knowledge |> List.filter (fun name -> not (Set.contains name referenced)) with
    | [] -> ()
    | missing ->
        let joined = String.concat ", " missing
        raise (SkillFile.SkillFormatError(path, $"本文に参照の無いナレッジがあります: %s{joined}"))

    Parse.replace
        (nameToken
         >>= fun token ->
             if Set.contains token names then
                 preturn (rename token)
             else
                 pzero)
        body

/// 変換したスキル1つ。
type Skill =
    {
        Yaml: SkillYaml
        /// フロントマターを落として参照を書き換えた本文。
        Body: string
        /// 本文からリンクされた参照ファイル。スキルのディレクトリへ一緒に置く。
        References: (IRelativeFilePath * IAbsoluteFilePath) list
    }

/// 読んだだけでまだ変換していないスキル1つ。
type private Source =
    { PluginName: string
      Directory: IAbsoluteDirectoryPath
      Path: IAbsoluteFilePath
      Frontmatter: Frontmatter.Frontmatter }

/// プラグインのディレクトリを並べたディレクトリから、全てのスキルを読む。
let private readSources (pluginsDirectory: IAbsoluteDirectoryPath) : Source list =
    pluginsDirectory.GetChildDirectories()
    |> Files.sortedByName
    |> List.collect (fun plugin ->
        let skills = plugin + SkillFile.skillsDirectory

        if not skills.Exists then
            []
        else
            skills.GetChildDirectories()
            |> Files.sortedByName
            |> List.map (fun directory ->
                let path = directory + SkillFile.skill

                if not path.Exists then
                    raise (SkillFile.SkillFormatError(path, "SKILL.mdが存在しません"))

                { PluginName = plugin.Name
                  Directory = directory
                  Path = path
                  Frontmatter = Frontmatter.parse path (File.ReadAllText path.PathExport) }))

/// プラグインのディレクトリを並べたディレクトリから、全てのスキルをMuseの形式へ変換する。
/// 書き出しを始める前に全てを変換して確かめるので、
/// 途中のスキルの誤りで書き出し先が半端な状態になることは無い。
let convert (pluginsDirectory: IAbsoluteDirectoryPath) : Skill list =
    let sources = readSources pluginsDirectory

    let museName (source: Source) =
        skillName source.PluginName source.Frontmatter.Name

    match
        sources
        |> List.countBy museName
        |> List.choose (fun (name, count) -> if count > 1 then Some name else None)
    with
    | [] -> ()
    | names -> raise (NameCollision names)

    // ナレッジは`costume-yuuka`のようにプラグインを付けない名前で参照されるので、素の名前で引く。
    let byName = sources |> List.groupBy _.Frontmatter.Name |> Map.ofList

    sources
    |> List.map (fun source ->
        let frontmatter = source.Frontmatter

        let rename name =
            match Map.tryFind name byName with
            | Some [ target ] -> museName target
            | Some _ ->
                raise (SkillFile.SkillFormatError(source.Path, $"ナレッジ%s{name}が複数のプラグインにあります"))
            | None -> raise (SkillFile.SkillFormatError(source.Path, $"ナレッジ%s{name}が存在しません"))

        let name = museName source

        if not (Parse.startsWith validName name) then
            raise (SkillFile.SkillFormatError(source.Path, $"%s{name}はMuseのスキルの名前に使えません"))

        { Yaml =
            { Name = name
              Title = titleOf source.Path frontmatter.Name frontmatter.Description
              Description = frontmatter.Description
              Category = category
              IncludeInPrompt = Map.containsKey frontmatter.Name hubTitles }
          Body = renameKnowledge source.Path rename frontmatter.Knowledge frontmatter.Body
          References =
            SkillReference.resolveReferences source.Directory source.Path frontmatter.Body })

/// skill.yamlを書き出すシリアライザ。
let private yamlSerializer =
    SerializerBuilder().WithNamingConvention(UnderscoredNamingConvention.Instance).Build()

/// skill.yamlの中身をYAMLの文字列にする。
let toYaml (yaml: SkillYaml) : string = yamlSerializer.Serialize yaml

/// 変換した全てのスキルを書き出し先へ同期する。
///
/// スキルのディレクトリは中身ごと作り直し、
/// 書き出さなかった`blue_prompt_`で始まるディレクトリは消す。
/// スキルの改名や削除で残った古いスキルが、検索に載り続けないようにするため。
/// 接頭辞を持たない他のカスタムスキルには触れない。
/// 空のディレクトリへ書き出せば、ただの書き出しになる。
let write
    (pluginsDirectory: IAbsoluteDirectoryPath)
    (outputDirectory: IAbsoluteDirectoryPath)
    : Task<unit> =
    task {
        let skills = convert pluginsDirectory
        let names = skills |> List.map _.Yaml.Name |> Set.ofList
        outputDirectory.Create()

        for directory in outputDirectory.GetChildDirectories() do
            if
                directory.Name.StartsWith(namePrefix, StringComparison.Ordinal)
                && not (Set.contains directory.Name names)
            then
                directory.Delete(recursive = true)

        for skill in skills do
            let directory = outputDirectory + Paths.parseRelativeDirectory skill.Yaml.Name

            if directory.Exists then
                directory.Delete(recursive = true)

            do! Files.writeText (directory + SkillFile.skill) (skill.Body + "\n")
            do! Files.writeText (directory + skillYaml) (toYaml skill.Yaml)

            for relative, source in skill.References do
                let target = directory + relative
                target.ParentDirectory.Create()
                File.Copy(source.PathExport, target.PathExport)
    }
