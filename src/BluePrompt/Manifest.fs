/// リポジトリの生成物の一覧と、その一括更新。
/// 一覧は外部の設定ファイルではなくここにF#の値として書く。
/// コンパイラが型を検査し、コメントも書け、パーサも要らない。
/// 生成コマンドは元々コンパイルしてから走るので、足す手間も変わらない。
/// 生徒の一覧だけは、見た目の生成器も読むので、共有のライブラリのRosterに置いている。
/// 新しい生徒は個別コマンドで生成してから、以後の一括更新に含めるためRosterへ足す。
module BluePrompt.Manifest

open System.IO
open System.Threading.Tasks
open Singulink.IO
open BluePrompt.Roster

/// 一括更新で失敗した対象の表示名と原因。
/// 原因の例外だけではどの対象で落ちたのか分からないことがあるため、表示名を添える。
exception GenerationFailed of name: string * error: exn

/// ナレッジのスキルのディレクトリ。パスはリポジトリのルートからの相対。
let private knowledgeSkillDirectory (name: string) : IRelativeDirectoryPath =
    knowledgeSkillsDirectory + Paths.parseRelativeDirectory name

/// role-playスキルを書き出すプラグインのディレクトリ。パスはリポジトリのルートからの相対。
let private rolePlayDirectory: IRelativeDirectoryPath =
    Paths.parseRelativeDirectory "plugins/role-play"

/// 手で書く生成の入力を置くディレクトリ。パスはリポジトリのルートからの相対。
/// Claudeのプロジェクトへplugins/をそのまま読み込ませても入力が混ざらないように、
/// 配布するplugins/とは分けて、プラグインとスキルの階層をそのまま写して置く。
let private inputDirectory: IRelativeDirectoryPath =
    Paths.parseRelativeDirectory "input"

/// role-playスキルのテンプレートと、生徒ごとの入力を置くディレクトリ。
let private rolePlayInputDirectory: IRelativeDirectoryPath =
    inputDirectory + Paths.parseRelativeDirectory "role-play"

/// ナレッジのスキルへ手で書き足す補足のパス。置かれていないスキルが大半で、無ければ補足無しになる。
let private knowledgeSupplement (skillName: string) : IRelativeFilePath =
    inputDirectory
    + Paths.parseRelativeDirectory "jp-wikiru-bluearchive/skills"
    + Paths.parseRelativeDirectory skillName
    + SkillFile.supplement

/// キャラ呼称表の生成物。role-playスキルの生成も読むため、パスを共有する。
let private appellationJson: IRelativeFilePath =
    knowledgeSkillDirectory "appellation" + Paths.parseRelativeFile "reference.json"


/// プレイアブルではない登場人物。
/// 未実装の生徒と、アロナのように生徒ではない人物の両方を含む。
/// ロールプレイの対象にせず、生徒の会話で話題に上った時に設定を引くためのナレッジだけを持つ。
/// wikiruはNPCと呼ぶが、未実装の生徒も生徒なので、生成物でもコードでもその呼び方はしない。
/// 生徒ではない人物も含むため、スキルの説明ではcharacter、本文では登場人物と呼ぶ。
type Unplayable =
    {
        /// wikiruのページ名。
        Page: string
        /// グローバル版の英語表記から作ったスラッグ。ナレッジのスキル名の元になる。
        /// 生徒と違って作中で呼び名が定まっていない人物もいるため、
        /// 日本語の読みではなくbluearchive.wikiのNPCのカテゴリのページ名に揃える。
        Slug: string
    }

/// プレイアブルではない登場人物のナレッジのスキル名。
/// ページが1つだけの人物として、生徒と同じくcostume-<slug>にする。
let unplayableSkillName (unplayable: Unplayable) : string = $"costume-%s{unplayable.Slug}"

/// wikiruの学校別キャラクター一覧でレアリティがNPCとされている全員。
/// 並びはページ名の五十音順。
/// 実装されて生徒になったら、ここから外してRoster.studentsへ移し、
/// costume-<slug>のディレクトリを生徒の命名で生成し直す。
let unplayables: Unplayable list =
    [ { Page = "アオイ"; Slug = "aoi" }
      { Page = "アキラ"; Slug = "akira" }
      { Page = "アケミ"; Slug = "akemi" }
      { Page = "アザミ"; Slug = "azami" }
      { Page = "アスカ"; Slug = "asuka" }
      { Page = "アミ"; Slug = "ami" }
      { Page = "アヤメ"; Slug = "ayame" }
      { Page = "アユム"; Slug = "ayumu" }
      { Page = "アラタ"; Slug = "arata" }
      { Page = "アロナ"; Slug = "arona" }
      { Page = "カイ"; Slug = "kai" }
      // 5人で1ページなので、個人ではなく戦隊の名前で1つにする。
      { Page = "カイテンジャー"; Slug = "kaitenger" }
      { Page = "カグヤ"; Slug = "kaguya" }
      { Page = "カナエ"; Slug = "kanae" }
      { Page = "カノン"; Slug = "kanon" }
      { Page = "カヤ"; Slug = "kaya" }
      { Page = "カレン"; Slug = "karen" }
      { Page = "クズノハ"; Slug = "kuzunoha" }
      { Page = "コクリコ"; Slug = "kokuriko" }
      { Page = "サナエ"; Slug = "sanae" }
      { Page = "サヨ"; Slug = "sayo" }
      { Page = "サユリ"; Slug = "sayuri" }
      { Page = "シノン"; Slug = "shinon" }
      { Page = "シュロ"; Slug = "shuro" }
      { Page = "ショウコ"; Slug = "shouko" }
      { Page = "スイコ"; Slug = "suiko" }
      { Page = "スオウ"; Slug = "suou" }
      { Page = "スミカ"; Slug = "sumika" }
      { Page = "スモモ"; Slug = "sumomo" }
      { Page = "ソラ"; Slug = "sora" }
      { Page = "ツバサ"; Slug = "tsubasa" }
      { Page = "ナゴミ"; Slug = "nagomi" }
      { Page = "ナツキ"; Slug = "natsuki" }
      { Page = "ナナミ"; Slug = "nanami" }
      { Page = "ニヤニヤ教授"
        Slug = "professor-smug" }
      { Page = "ハイネ"; Slug = "haine" }
      { Page = "ヒロミ"; Slug = "hiromi" }
      { Page = "プラナ"; Slug = "plana" }
      { Page = "マイ"; Slug = "mai" }
      { Page = "マイア"; Slug = "maia" }
      { Page = "マキナ"; Slug = "makina" }
      { Page = "マユミ"; Slug = "mayumi" }
      { Page = "ミスズ"; Slug = "misuzu" }
      { Page = "ミツキ"; Slug = "mitsuki" }
      { Page = "ミナト"; Slug = "minato" }
      { Page = "ミライ"; Slug = "mirai" }
      { Page = "モモカ"; Slug = "momoka" }
      { Page = "ユキノ"; Slug = "yukino" }
      { Page = "ユメ"; Slug = "yume" }
      { Page = "ヨウコ"; Slug = "youko" }
      { Page = "リン"; Slug = "rin" }
      { Page = "連邦生徒会長"
        Slug = "student-council-president" }
      // 会長を自称する別人。bluearchive.wikiには個別のページが無く、
      // 連邦生徒会長のページの立ち絵に添えられた(False)の表記に揃える。
      { Page = "連邦生徒会長（金髪）"
        Slug = "student-council-president-false" } ]

/// 学校別キャラクター一覧のページ名。
/// 生成の対象であり、プレイアブルではない登場人物の漏れを調べる出典でもあるため共有する。
[<Literal>]
let private schoolPage = "学校別"

/// キャラクター一覧のページ名。生徒の漏れを調べる出典。
[<Literal>]
let private characterListPage = "キャラクター一覧"

/// wikiruから取り込む対象。パスはリポジトリのルートからの相対。
let wikiruTargets: Target.WikiruTarget<IRelativeFilePath> list =
    let schoolDirectory = knowledgeSkillDirectory "character-index-by-group"

    [ Target.Appellation(
          "キャラ呼称表",
          knowledgeSkillDirectory "appellation" + Paths.parseRelativeFile "reference.md",
          appellationJson
      )
      Target.School(
          schoolPage,
          schoolDirectory + Paths.parseRelativeFile "reference.md",
          schoolDirectory + Paths.parseRelativeFile "reference.json"
      ) ]
    @ (students
       |> List.map (fun student ->
           Target.StudentSkill(
               student.Page,
               studentSkillDirectory student + SkillFile.skill,
               Some(knowledgeSupplement (studentSkillName student))
           )))
    @ (unplayables
       |> List.map (fun unplayable ->
           let skillName = unplayableSkillName unplayable

           Target.UnplayableSkill(
               unplayable.Page,
               knowledgeSkillDirectory skillName + SkillFile.skill,
               Some(knowledgeSupplement skillName)
           )))

/// テンプレートから本文を生成するrole-playスキル。パスはリポジトリのルートからの相対。
/// 素の衣装の要素からベースの生徒ごとに1つ導出する。
/// 衣装は同じベースの生徒の全ての衣装で、生徒個別スキルが置いたskill.jsonから読む。
/// 素の衣装を先頭に、衣装違いは衣装のスラッグの順に並べる。
let rolePlaySkills: Target.RolePlaySkill<IRelativeDirectoryPath, IRelativeFilePath> list =
    let skillsDirectory = rolePlayDirectory + Paths.parseRelativeDirectory "skills"

    let inputSkillsDirectory =
        rolePlayInputDirectory + Paths.parseRelativeDirectory "skills"

    let skillOf
        (student: Student)
        : Target.RolePlaySkill<IRelativeDirectoryPath, IRelativeFilePath> =
        { Caller = student.Page
          Template = rolePlayInputDirectory
          Input = inputSkillsDirectory + Paths.parseRelativeDirectory student.Base
          Appellation = appellationJson
          Costumes =
            students
            |> List.filter (fun costume -> costume.Base = student.Base)
            |> List.sortBy _.Costume
            |> List.map (fun costume -> studentSkillDirectory costume + SkillFile.skillJson)
          Output = skillsDirectory + Paths.parseRelativeDirectory student.Base }

    students
    |> List.choose (fun student ->
        match student.Costume with
        | None -> Some(skillOf student)
        | Some _ -> None)

/// wikiruの一覧とマニフェストを突き合わせた結果。どれもwikiruのページ名の列。
/// 前の4つはマニフェストを直すべき食い違いで、Upcomingだけは知らせるだけの情報。
type Coverage =
    {
        /// キャラクター一覧にあるのにstudentsに無いページ。足し忘れた生徒と衣装違い。
        MissingStudents: string list
        /// 学校別キャラクター一覧でNPCとされているのにunplayablesに無いページ。
        MissingUnplayables: string list
        /// studentsにあるのにキャラクター一覧に無いページ。改名されたか綴りを間違えている。
        UnknownStudents: string list
        /// unplayablesにあるのに学校別キャラクター一覧でNPCとされていないページ。
        /// 実装されて生徒になったか、改名されたか綴りを間違えている。
        UnknownUnplayables: string list
        /// 学校別キャラクター一覧では生徒とされているのに、キャラクター一覧にもstudentsにも無いページ。
        /// 実装が告知されただけの生徒で、個別ページはプロフィールもボイスも雛形のことが多い。
        /// キャラクター一覧へ載ればMissingStudentsとして現れるため、ここでは漏れとして扱わない。
        Upcoming: string list
    }

/// マニフェストを直すべき食い違いがあるかどうか。
let hasGap (coverage: Coverage) : bool =
    [ coverage.MissingStudents
      coverage.MissingUnplayables
      coverage.UnknownStudents
      coverage.UnknownUnplayables ]
    |> List.exists (List.isEmpty >> not)

/// マニフェストのページ名と、wikiruの一覧から読んだページ名を突き合わせる。
/// 生徒はキャラクター一覧を、プレイアブルではない登場人物は学校別キャラクター一覧を出典にする。
/// 学校別キャラクター一覧は衣装違いを持たず、キャラクター一覧はプレイアブルではない登場人物を持たないため、
/// 片方だけでは全体を確かめられない。
/// 結果の並びは、wikiru側から来るものは一覧の順、マニフェスト側から来るものはマニフェストの順。
/// 取得と切り離してあるので、wikiruへ取りに行かずに検証できる。
let coverageOf
    (studentPages: string list)
    (unplayablePages: string list)
    (characterList: string list)
    (school: School.Entry list)
    : Coverage =
    let isUnplayable (entry: School.Entry) = entry.Rarity = School.unplayableRarity

    // カイテンジャーの5人は同じページを指すため、ページ名にすると重複する。
    let pagesWhere (predicate: School.Entry -> bool) =
        school
        |> List.choose (fun entry ->
            if predicate entry then
                Some(School.entryPage entry)
            else
                None)
        |> List.distinct

    let listed = List.distinct characterList
    let schoolUnplayables = pagesWhere isUnplayable

    let without (known: string list) (pages: string list) =
        let known = Set.ofList known
        pages |> List.filter (fun page -> not (Set.contains page known))

    { MissingStudents = listed |> without studentPages
      MissingUnplayables = schoolUnplayables |> without unplayablePages
      UnknownStudents = studentPages |> without listed
      UnknownUnplayables = unplayablePages |> without schoolUnplayables
      Upcoming = pagesWhere (isUnplayable >> not) |> without (listed @ studentPages) }

/// wikiruの2つの一覧をスナップショットから読んで、マニフェストとの食い違いを調べる。
/// 新しく実装された生徒を見つけるには、先にスナップショットを更新しておく。
/// リポジトリのファイルは読まず、何も書き出さない。
let checkCoverage () : Task<Coverage> =
    task {
        let characterList = Wikiru.readCharacterListPages characterListPage
        let school = Wikiru.readSchoolEntries schoolPage
        let! characterList = characterList
        let! school = school

        return
            coverageOf
                (students |> List.map _.Page)
                (unplayables |> List.map _.Page)
                characterList
                school
    }

/// スナップショットとして取り込むwikiruのページ名。
/// 生成の対象が読むページと、マニフェストの漏れを調べる出典の2つの一覧からなる。
/// 生成が読むページはTarget.wikiruPagesから導出するので、
/// 取り忘れたページが生成の途中で見つかることは無い。
let snapshotPages: string list =
    (wikiruTargets |> List.collect Target.wikiruPages)
    @ [ schoolPage; characterListPage ]
    |> List.distinct

/// マニフェストが読む全てのページをwikiruから取り直して、スナップショットを丸ごと入れ替える。
/// マニフェストから外れたページはスナップショットから消える。
let refreshSnapshot () : Task<unit> = Wikiru.refreshAllPages snapshotPages

/// 同時に進める対象の数。
/// 読むのはローカルのスナップショットなので、CPUの並列度の目安として常識的な数に収める。
[<Literal>]
let degreeOfParallelism: int = 16

/// 名前付きの処理を同時実行数を絞って並列に走らせ、結果を入力の並びで返す。
/// 失敗した処理があれば新しい処理を始めず、走っている処理を待ってから、
/// 失敗した処理の名前を添えたGenerationFailedを送出する。
/// 複数が失敗した時に報告するのはそのうち1つだけになる。
let runBounded (degree: int) (works: (string * (unit -> Task<'T>)) list) : Task<'T list> =
    task {
        let works = Array.ofList works
        let results = Array.zeroCreate works.Length

        do!
            Parallel.ForEachAsync(
                seq { 0 .. works.Length - 1 },
                ParallelOptions(MaxDegreeOfParallelism = degree),
                fun index _ ->
                    let name, work = works[index]

                    ValueTask(
                        task {
                            try
                                let! result = work ()
                                results[index] <- result
                            with error ->
                                return raise (GenerationFailed(name, error))
                        }
                    )
            )

        return List.ofArray results
    }

/// character.mdが挙げるナレッジのうち実在しなかった名前を、character.mdのパスごとに並べたもの。
exception KnowledgeSkillMissing of failures: (IAbsoluteFilePath * string list) list

/// 生徒個別スキルとプレイアブルではない登場人物のスキルの名前。
/// スキル名は出力先のディレクトリの名前と一致する。
/// ユメを語るホシノのように、生徒がプレイアブルではない登場人物のナレッジを引けるとよい場合があるため、
/// character.mdが挙げてよい名前にはそのスキルも含める。
let costumeSkillNames (targets: Target.WikiruTarget<IRelativeFilePath> list) : Set<string> =
    targets
    |> List.choose (function
        | Target.StudentSkill(output = output)
        | Target.UnplayableSkill(output = output) -> Some output.ParentDirectory.Name
        | _ -> None)
    |> Set.ofList

/// character.mdが挙げるナレッジのうち、
/// 生徒個別スキルやプレイアブルではない登場人物のスキルとして実在しない名前を集める。
/// この名前は生成物へ参照先としてそのまま書き出されるため、
/// 綴りを間違えても生成対象を足し忘れても、生成物の差分だけでは気付けない。
/// 実在するものだけになっていれば空を返す。
let missingKnowledgeSkills
    (known: Set<string>)
    (declared: (IAbsoluteFilePath * string list) list)
    : (IAbsoluteFilePath * string list) list =
    declared
    |> List.choose (fun (path, knowledge) ->
        match
            RolePlay.studentKnowledgeNames knowledge
            |> List.filter (fun name -> not (Set.contains name known))
        with
        | [] -> None
        | missing -> Some(path, missing))

/// role-playスキルのcharacter.mdが挙げるナレッジが、
/// 全て実在する生徒個別スキルかプレイアブルではない登場人物のスキルかを確かめる。
/// 実在しない名前があればKnowledgeSkillMissingを送出する。
/// wikiruTargetsとrolePlaySkillsの両方を知っているのはここだけなので、この検査もここが持つ。
///
/// character.mdが無い場合やフロントマターが壊れている場合は、
/// 書き出しの中で起きた時と同じく、対象の名前を添えたGenerationFailedを送出する。
let private checkKnowledgeSkills (root: IAbsoluteDirectoryPath) : Task<unit> =
    task {
        let! declared =
            rolePlaySkills
            |> List.map (fun skill ->
                task {
                    let path = root + skill.Input + SkillFile.character

                    try
                        let! content = File.ReadAllTextAsync path.PathExport
                        return path, (Frontmatter.parse path content).Knowledge
                    with error ->
                        return raise (GenerationFailed(Target.rolePlayName skill, error))
                })
            |> Task.WhenAll

        match missingKnowledgeSkills (costumeSkillNames wikiruTargets) (List.ofArray declared) with
        | [] -> ()
        | failures -> return raise (KnowledgeSkillMissing failures)
    }

/// role-playスキルのSKILL.mdを全て並列に書き出し、書いたパスを返す。整形は掛けない。
/// 失敗した時の扱いはrunBoundedのとおり。
let writeRolePlaySkills (root: IAbsoluteDirectoryPath) : Task<IAbsoluteFilePath list> =
    task {
        // ナレッジの検査が効くのはこの一括の経路だけで、roleplay skillの単体の生成は素通りする。
        // 掛ける場所を増やしても、Manifestへ足す前のスキルはrolePlaySkillsに載っておらず検査の対象にならない。
        // どちらにせよManifestへ足した後の一括更新で落ちるので、ここ1箇所に留める。
        do! checkKnowledgeSkills root

        let! paths =
            rolePlaySkills
            |> List.map (fun skill ->
                Target.rolePlayName skill,
                (fun () -> Target.writeRolePlay (Target.resolveRolePlay root skill)))
            |> runBounded degreeOfParallelism

        return List.concat paths
    }

/// role-playスキルを全て生成し直してから、まとめてnix fmtを掛ける。
/// wikiruのスナップショットも読まないため、テンプレートの変更の反映と生成物の検査に使う。
let createRolePlaySkills (root: IAbsoluteDirectoryPath) : Task<unit> =
    task {
        let! paths = writeRolePlaySkills root
        do! Fmt.formatFiles paths
    }

/// wikiruの対象を全て並列にスナップショットから読んで書き出し、
/// 続けてrole-playスキルを生成し直してから、まとめてnix fmtを1回だけ掛ける。
/// wikiruへは取りに行かないので、wikiの更新を取り込むには先にrefreshSnapshotを呼ぶ。
/// 失敗した時の扱いはrunBoundedのとおりで、整形もrole-playスキルの生成もしない。
/// role-playスキルは呼称表と生徒個別スキルが書いた型のJSONを読むため、
/// それらが古いままかもしれない時には生成し直さない。
let createAll (root: IAbsoluteDirectoryPath) : Task<unit> =
    task {
        // ナレッジの検査は手元のcharacter.mdだけで結果が決まるので、ページを読むより先に掛ける。
        // 後段のwriteRolePlaySkillsでも走るが、そこまで進むと綴りの間違い1つで全ページの読み出しを待たされる上に、
        // 書き出したwikiruの生成物が整形されないままディスクへ残る。
        do! checkKnowledgeSkills root

        let! wikiruPaths =
            wikiruTargets
            |> List.map (fun target ->
                Target.wikiruName target,
                (fun () -> Target.writeWikiru (Target.resolveWikiru root target)))
            |> runBounded degreeOfParallelism

        let! rolePlayPaths = writeRolePlaySkills root
        do! Fmt.formatFiles (List.concat wikiruPaths @ rolePlayPaths)
    }
