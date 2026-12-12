module BluePrompt.Test.AppearanceSourceSpec

open System.IO
open System.Threading.Tasks
open Microsoft.FSharp.Reflection
open Xunit
open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Generator
open BluePrompt.Test.TestPaths

[<Fact>]
let ``見た目を手で書く時と同じ書き方のF#のソースにする`` () =
    let appearance =
        { empty with
            Head =
                { empty.Head with
                    Halo = [ tinted Black Halo ]
                    HairLength = Some VeryLongHair }
            Chest =
                { empty.Chest with
                    Tops = [ wear Jacket |> withColor Blue |> withDetails [ Open ] ] }
            Back =
                { empty.Back with
                    HeadwearOnBack = [ wear Hat |> withWearing [ OnBack ] ] }
            Feet = { Shoes = [ wear Sneakers |> withColor Black ] }
            Belongings = [ untinted Phone ] }

    Assert.Equal(
        String.concat
            "\n"
            [ "/// danbooruで一緒に付いていることの多いタグから生成した見た目。"
              "/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。"
              "/// タグを集めた検索クエリ:"
              "///"
              "///     yuuka_(track)_(blue_archive)"
              "module BluePrompt.Appearance.Generated.YuukaTrack"
              ""
              "open BluePrompt.Appearance.Type"
              ""
              "let appearance: Appearance ="
              "    { empty with"
              "        Head ="
              "            { empty.Head with"
              "                Halo = [ tinted Black Halo ]"
              "                HairLength = Some VeryLongHair }"
              "        Chest ="
              "            { empty.Chest with"
              "                Tops = [ wear Jacket |> withColor Blue |> withDetails [ Open ] ] }"
              "        Back ="
              "            { empty.Back with"
              "                HeadwearOnBack = [ wear Hat |> withWearing [ OnBack ] ] }"
              // 全ての枠が埋まった部位は、withを使わずに新しいレコードとして書く。
              "        Feet ="
              "            { Shoes = [ wear Sneakers |> withColor Black ] }"
              "        Belongings = [ untinted Phone ] }"
              "" ],
        Source.render "yuuka-track" "yuuka_(track)_(blue_archive)" appearance
    )

[<Fact>]
let ``値の無い見た目は空の見た目そのものとして書く`` () =
    Assert.EndsWith(
        "let appearance: Appearance = empty\n",
        Source.render "airi" "airi_(blue_archive)" empty
    )

[<Fact>]
let ``対象の名前からモジュールの名前を導く`` () =
    Assert.Equal("Yuuka", Source.moduleName "yuuka")
    Assert.Equal("NeruBunnyGirl", Source.moduleName "neru-bunny-girl")

[<Fact>]
let ``見た目の型のケースの名前はモジュールの中で重ならない`` () =
    // 生成するソースはケースを型の名前で修飾せずに書く。
    // 名前が重なると、後から宣言した型のケースとして読まれて、別の値になるかコンパイルできなくなる。
    let duplicated =
        typeof<Appearance>.DeclaringType.GetNestedTypes()
        |> Array.filter FSharpType.IsUnion
        |> Array.collect (fun union ->
            FSharpType.GetUnionCases union |> Array.map (fun case -> case.Name, union.Name))
        |> Array.groupBy fst
        |> Array.choose (fun (name, group) ->
            if group.Length > 1 then
                Some(name, group |> Array.map snd |> List.ofArray)
            else
                None)
        |> List.ofArray

    Assert.Equal<(string * string list) list>([], duplicated)

[<Fact>]
let ``索引は対象の名前から見た目のモジュールの値を引く表になる`` () =
    Assert.Equal(
        String.concat
            "\n"
            [ "/// 対象の名前から、生成した見た目を引く索引。"
              "/// 名前は、生徒のスラッグか、衣装のスラッグを`-`で繋いだもの(yuuka、yuuka-track)。"
              "/// 手で編集せず、`blue-prompt-appearance generate`で生成し直す。"
              "module BluePrompt.Appearance.Generated.Index"
              ""
              "open BluePrompt.Appearance.Type"
              ""
              "let all: Map<string, Appearance> ="
              "    Map"
              "        [ \"yuuka\", Yuuka.appearance"
              "          \"yuuka-track\", YuukaTrack.appearance ]"
              "" ],
        Source.renderIndex [ "yuuka"; "yuuka-track" ]
    )

[<Fact>]
let ``対象が無い時の索引は空の表になる`` () =
    Assert.EndsWith("let all: Map<string, Appearance> = Map.empty\n", Source.renderIndex [])

/// 対象の名前だけが意味を持つ、書き出しのテストのための対象。
let private target (name: string) : DanbooruSnapshot.Target = { Name = name; Query = name }

[<Fact>]
let ``対象に無くなった見た目のソースだけを消して、他のファイルを残す`` () : Task =
    task {
        // 以前の生成で書かれた対象の無いソースと、生成物ではないプロジェクトのファイル。
        use directory =
            new TemporaryDirectory([ "Old.fs", "古い見た目\n"; "Generated.fsproj", "<Project />\n" ])

        let! written = Source.writeAll directory.Path [ target "yuuka-track", empty ]

        Assert.Equal<string list>(
            [ (directory.File "YuukaTrack.fs").PathExport
              (directory.File "Index.fs").PathExport ],
            written.Files |> List.map _.PathExport
        )

        Assert.Equal<string list>(
            [ (directory.File "Old.fs").PathExport ],
            written.Removed |> List.map _.PathExport
        )

        // 残るのは、今回書き出したソースと索引と、F#のソースではないファイルだけ。
        Assert.Equal<string list>(
            [ "Generated.fsproj"; "Index.fs"; "YuukaTrack.fs" ],
            directory.Path.GetChildFiles() |> Seq.map _.Name |> Seq.sort |> List.ofSeq
        )

        Assert.Equal(
            Source.render "yuuka-track" "yuuka-track" empty,
            File.ReadAllText (directory.File "YuukaTrack.fs").PathExport
        )

        Assert.Equal(
            Source.renderIndex [ "yuuka-track" ],
            File.ReadAllText (directory.File "Index.fs").PathExport
        )
    }

[<Fact>]
let ``同じモジュールの名前になる対象があれば何も書かずに止まる`` () : Task =
    task {
        use directory = new TemporaryDirectory([ "Old.fs", "古い見た目\n" ])

        // 語の頭を大文字にするので、頭の大文字と小文字だけが違う名前は同じモジュールの名前になる。
        let! error =
            Assert.ThrowsAsync<Source.ModuleNameConflict>(fun () ->
                Source.writeAll directory.Path [ target "ab-c", empty; target "Ab-c", empty ]
                :> Task)

        Assert.Equal("AbC", error.moduleName)
        Assert.Equal<string list>([ "ab-c"; "Ab-c" ], error.names)

        // 止まった時は、書き出しも削除もしていない。
        Assert.Equal<string list>(
            [ "Old.fs" ],
            directory.Path.GetChildFiles() |> Seq.map _.Name |> List.ofSeq
        )
    }

[<Fact>]
let ``索引と同じモジュールの名前になる対象があれば何も書かずに止まる`` () : Task =
    task {
        use directory = new TemporaryDirectory([])

        let! error =
            Assert.ThrowsAsync<Source.ModuleNameConflict>(fun () ->
                Source.writeAll directory.Path [ target "index", empty ] :> Task)

        Assert.Equal("Index", error.moduleName)
        Assert.Empty(directory.Path.GetChildFiles())
    }
