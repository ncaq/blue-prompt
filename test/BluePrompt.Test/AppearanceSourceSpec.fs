module BluePrompt.Test.AppearanceSourceSpec

open Microsoft.FSharp.Reflection
open Xunit
open BluePrompt
open BluePrompt.Appearance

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
              "/// 手で編集せず、`blue-prompt appearance generate`で生成し直す。"
              "/// タグを集めた検索クエリ:"
              "///"
              "///     yuuka_(track)_(blue_archive)"
              "module BluePrompt.Appearances.YuukaTrack"
              ""
              "open BluePrompt.Appearance"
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
        AppearanceSource.render "yuuka-track" "yuuka_(track)_(blue_archive)" appearance
    )

[<Fact>]
let ``値の無い見た目は空の見た目そのものとして書く`` () =
    Assert.EndsWith(
        "let appearance: Appearance = empty\n",
        AppearanceSource.render "airi" "airi_(blue_archive)" empty
    )

[<Fact>]
let ``対象の名前からモジュールの名前を導く`` () =
    Assert.Equal("Yuuka", AppearanceSource.moduleName "yuuka")
    Assert.Equal("NeruBunnyGirl", AppearanceSource.moduleName "neru-bunny-girl")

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
