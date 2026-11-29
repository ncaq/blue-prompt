module BluePrompt.Test.ParseSpec

open Xunit
open XParsec
open XParsec.CharParsers
open BluePrompt.Parse

[<Fact>]
let ``何も読まずに成功するパーサでもfindAllは止まって何も返さない`` () =
    // 0文字の成功を一致として扱うと、同じ位置で止まり続けて終わらない。
    Assert.Empty(findAll inlineSpaces "abc")

[<Fact>]
let ``findAllは読めた箇所の位置と長さと値を重ならないように返す`` () =
    Assert.Equal<Found<string> list>(
        [ { Index = 1; Length = 2; Value = "12" }
          { Index = 4; Length = 3; Value = "345" } ],
        findAll digits "a12b345"
    )

[<Fact>]
let ``replaceは置き換えた後の文字列を読み直さない`` () =
    // 置き換えた結果をもう一度読むと、aが増え続けて終わらない。
    Assert.Equal("aabaa", replace (pchar 'a' >>% "aa") "aba")

[<Fact>]
let ``lineStartは文書の先頭と改行の直後だけを行頭とする`` () =
    let found = findAll (lineStart >>. pchar 'x') "x\nyx\nx"
    Assert.Equal<int list>([ 0; 5 ], found |> List.map _.Index)

[<Fact>]
let ``lineEndは改行の手前と文書の末尾を行末とする`` () =
    let found = findAll (pchar 'x' .>> lineEnd) "x\nxy\nx"
    Assert.Equal<int list>([ 0; 5 ], found |> List.map _.Index)

[<Fact>]
let ``anyLineは空行も1行として読み文書の末尾では失敗する`` () =
    Assert.Equal(Some "", tryPrefix anyLine "\n次の行")
    Assert.Equal(None, tryPrefix anyLine "")

/// 「受け付ける」という行だけを受け付けるlineChoose。
let private chooseAccepted: TextParser<string> =
    lineChoose (fun line -> if line = "受け付ける" then Some line else None)

[<Fact>]
let ``lineChooseは受け付けなかった行を読み進めない`` () =
    // `<|>`は右のパーサの前に読み位置を自分で戻すので、
    // 組み合わせた結果を見ても、lineChooseが位置を戻したのかは分からない。
    // Readerへ直接適用して、失敗した後の位置を見る。
    let reader = Reader.ofString "別の行\n続き" ()

    Assert.True(Result.isError (chooseAccepted reader))
    Assert.Equal(0, reader.Index)

[<Fact>]
let ``lineChooseは受け付けた行を改行ごと読み進める`` () =
    let reader = Reader.ofString "受け付ける\n続き" ()

    Assert.Equal(Ok "受け付ける", chooseAccepted reader |> Result.mapError ignore)
    Assert.Equal("受け付ける\n".Length, reader.Index)
