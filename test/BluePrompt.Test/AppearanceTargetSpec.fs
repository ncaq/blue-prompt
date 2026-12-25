module BluePrompt.Test.AppearanceTargetSpec

open Xunit
open BluePrompt
open BluePrompt.Appearance.Generator.Target

/// 生徒1人分の、素の衣装と衣装違いの並び。
let private student (slug: string) (costumes: string list) : Roster.Student list =
    { Page = slug
      Base = slug
      Costume = None
      Styles = [] }
    :: (costumes
        |> List.map (fun costume ->
            { Page = $"%s{slug}（%s{costume}）"
              Base = slug
              Costume = Some costume
              Styles = [] }))

/// 対象の名前と検索クエリの組にする。
let private queries (students: Roster.Student list) : (string * string) list =
    targets students |> List.map (fun target -> target.Name, target.Query)

[<Fact>]
let ``衣装違いの無い生徒はキャラクターのタグだけで引く`` () =
    Assert.Equal<(string * string) list>(
        [ "aoba", "aoba_(blue_archive)" ],
        queries (student "aoba" [])
    )

[<Fact>]
let ``同じ生徒の他の衣装違いを除外する`` () =
    // 素の衣装は全ての衣装違いを除外し、衣装違いは他の衣装違いだけを除外する。
    // 素の衣装だけを表すタグは無いので、衣装違いから素の衣装は除外できない。
    Assert.Equal<(string * string) list>(
        [ "hina", "hina_(blue_archive) -hina_(dress)_(blue_archive) -hina_(swimsuit)_(blue_archive)"
          "hina-dress", "hina_(dress)_(blue_archive) -hina_(swimsuit)_(blue_archive)"
          "hina-swimsuit", "hina_(swimsuit)_(blue_archive) -hina_(dress)_(blue_archive)" ],
        queries (student "hina" [ "dress"; "swimsuit" ])
    )

[<Fact>]
let ``別の生徒の衣装違いは除外しない`` () =
    let students = student "hina" [ "swimsuit" ] @ student "iori" [ "swimsuit" ]

    Assert.Equal<(string * string) list>(
        [ "hina", "hina_(blue_archive) -hina_(swimsuit)_(blue_archive)"
          "hina-swimsuit", "hina_(swimsuit)_(blue_archive)"
          "iori", "iori_(blue_archive) -iori_(swimsuit)_(blue_archive)"
          "iori-swimsuit", "iori_(swimsuit)_(blue_archive)" ],
        queries students
    )

[<Fact>]
let ``danbooruと呼び方の違う生徒と衣装はdanbooruの名前で引く`` () =
    // 語の区切りは、生徒の一覧の`-`からdanbooruの`_`へ機械的に置き換える。
    Assert.Equal<(string * string) list>(
        [ "hibiki", "hibiki_(blue_archive) -hibiki_(cheer_squad)_(blue_archive)"
          "hibiki-cheer-squad", "hibiki_(cheer_squad)_(blue_archive)" ],
        queries (student "hibiki" [ "cheer-squad" ])
    )

    // 生徒のローマ字の綴りと衣装の呼び方は、上書きの表で読み替える。
    // 素のフィナはシズコと一緒に描かれることが多いので、シズコも除外する。
    Assert.Equal<(string * string) list>(
        [ "fina", "pina_(blue_archive) -pina_(guide)_(blue_archive) -shizuko_(blue_archive)"
          "fina-guide", "pina_(guide)_(blue_archive)" ],
        queries (student "fina" [ "guide" ])
    )

    Assert.Equal<(string * string) list>(
        [ "neru",
          "neru_(blue_archive) -neru_(bunny)_(blue_archive) -neru_(school_uniform)_(blue_archive)"
          "neru-bunny-girl", "neru_(bunny)_(blue_archive) -neru_(school_uniform)_(blue_archive)"
          "neru-uniform", "neru_(school_uniform)_(blue_archive) -neru_(bunny)_(blue_archive)" ],
        queries (student "neru" [ "bunny-girl"; "uniform" ])
    )

[<Fact>]
let ``生徒と衣装の組み合わせで表せない対象は決まった語で引く`` () =
    // シュン(幼女)は別のキャラクターのタグで、素のシュンからもそのタグを除外する。
    Assert.Equal<(string * string) list>(
        [ "shun", "shun_(blue_archive) -shunling_(blue_archive) -shun_(swimsuit)_(blue_archive)"
          "shun-small", "shunling_(blue_archive) -shun_(swimsuit)_(blue_archive)"
          "shun-swimsuit", "shun_(swimsuit)_(blue_archive) -shunling_(blue_archive)" ],
        queries (student "shun" [ "small"; "swimsuit" ])
    )

    // シュン（水着）のスタイルのうち、子供の姿のシュエリン（水着）はシュン（幼女）の衣装違いのタグで表す。
    // そのタグはシュン（幼女）のタグを含意するので、シュエリン（水着）からシュン（幼女）は除外できない。
    // 素のシュンはシュン（幼女）を除外すれば、その下のシュエリン（水着）も外れる。
    let styledShun =
        student "shun" [ "small"; "swimsuit" ]
        |> List.map (fun costume ->
            if costume.Costume = Some "swimsuit" then
                { costume with
                    Styles =
                        [ { Tab = "シュン（水着）"
                            Name = "shun-swimsuit" }
                          { Tab = "シュエリン（水着）"
                            Name = "shun-small-swimsuit" } ] }
            else
                costume)

    let small =
        String.concat
            " "
            [ "shunling_(blue_archive)"
              "-shun_(swimsuit)_(blue_archive)"
              "-shunling_(swimsuit)_(blue_archive)" ]

    Assert.Equal<(string * string) list>(
        [ "shun", "shun_(blue_archive) -shunling_(blue_archive) -shun_(swimsuit)_(blue_archive)"
          "shun-small", small
          "shun-swimsuit", "shun_(swimsuit)_(blue_archive) -shunling_(blue_archive)"
          "shun-small-swimsuit",
          "shunling_(swimsuit)_(blue_archive) -shun_(swimsuit)_(blue_archive)" ],
        queries styledShun
    )

    // ケイはキャラクターのタグに実装前の姿が混ざるので、生徒としての姿のタグで引く。
    Assert.Equal<(string * string) list>(
        [ "kei", "kei_(student)_(blue_archive)" ],
        queries (student "kei" [])
    )

    // 外部コラボのキャラクターは、元の作品のタグと作品のタグの両方で絞る。
    Assert.Equal<(string * string) list>(
        [ "misaka-mikoto", "misaka_mikoto blue_archive" ],
        queries (student "misaka-mikoto" [])
    )

[<Fact>]
let ``一緒に描かれることが多すぎる相手の写った投稿を除外する`` () =
    // トモエはチェリノと一緒に描かれることが多いので、チェリノのキャラクターのタグを除外する。
    // キャラクターのタグは全ての衣装の投稿に付くので、チェリノのどの衣装の投稿も外れる。
    Assert.Equal<(string * string) list>(
        [ "tomoe", "tomoe_(blue_archive) -tomoe_(qipao)_(blue_archive) -cherino_(blue_archive)"
          "tomoe-qipao", "tomoe_(qipao)_(blue_archive) -cherino_(blue_archive)" ],
        queries (student "tomoe" [ "qipao" ])
    )

[<Fact>]
let ``一緒に描かれる相手は衣装ごとに除外する`` () =
    // アイリは素の衣装でも衣装違いでもカズサと描かれ、バンドの衣装ではヨシミとも描かれる。
    // 素の衣装はバンドの衣装を除外する分だけタグの残りが少なく、ヨシミまでは除外できない。
    let band =
        "airi_(band)_(blue_archive) -kazusa_(blue_archive) -yoshimi_(blue_archive)"

    Assert.Equal<(string * string) list>(
        [ "airi", "airi_(blue_archive) -airi_(band)_(blue_archive) -kazusa_(blue_archive)"
          "airi-band", band ],
        queries (student "airi" [ "band" ])
    )

[<Fact>]
let ``除外表のキーは姿の名前で値は生徒のスラッグ`` () =
    // 表は文字列で引くので、書き間違いや衣装の改名があると除外が黙って外れる。
    let slugs = Roster.figures Roster.students |> List.map _.Name |> Set.ofList
    let bases = Roster.students |> List.map _.Base |> Set.ofList
    Assert.NotEmpty companionExclusions

    let unknownTargets =
        companionExclusions
        |> Map.keys
        |> Seq.filter (fun key -> not (slugs.Contains key))

    Assert.Empty unknownTargets

    let unknownCompanions =
        companionExclusions
        |> Map.values
        |> Seq.concat
        |> Seq.filter (fun companion -> not (bases.Contains companion))

    Assert.Empty unknownCompanions

[<Fact>]
let ``生徒の一覧の全ての姿が互いに違う語で引く`` () =
    // 先頭ではないスタイルの姿は、決まった語の表に書き忘れると、先頭のスタイルと同じ語で引いてしまう。
    let duplicated =
        Roster.figures Roster.students
        |> List.countBy term
        |> List.choose (fun (word, count) -> if count > 1 then Some word else None)

    Assert.Equal<string list>([], duplicated)

[<Fact>]
let ``生徒の一覧の全ての対象が3タグに収まる`` () =
    // Memberのアカウントが検索に使えるタグは3つまでで、除外するタグも数に入る。
    let overflowing =
        targets Roster.students
        |> List.choose (fun target ->
            if target.Query.Split(' ').Length > 3 then
                Some target.Name
            else
                None)

    Assert.Equal<string list>([], overflowing)
