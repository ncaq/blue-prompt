/// danbooruのスナップショットを見た目として読んだ結果の集計。
/// 語彙の漏れと、置き場所を決める規則の不足を、全ての対象を通して数える。
/// 見た目を生成する前に、語彙と規則をどこから直すべきかを決めるために使う。
module BluePrompt.Appearance.Generator.Survey

open System.Threading.Tasks
open Singulink.IO
open BluePrompt.Appearance.Reader
open BluePrompt.Appearance.Slot

/// スナップショットの関連タグを、読み取りへ渡す観測にする。
let observations (snapshot: DanbooruSnapshot.Snapshot) : Observation list =
    snapshot.Result.RelatedTags
    |> List.map (fun related ->
        { Tag = related.Tag.Name
          Frequency = related.Frequency })

/// 対象を全てスナップショットから読んで、見た目として読み取る。
let readAll
    (directory: IAbsoluteDirectoryPath)
    (threshold: float)
    (targets: DanbooruSnapshot.Target list)
    : Task<(DanbooruSnapshot.Target * Reading) list> =
    task {
        let! snapshots =
            targets
            |> List.map (fun target -> DanbooruSnapshot.read directory target.Name)
            |> Task.WhenAll

        return
            List.zip targets (List.ofArray snapshots)
            |> List.map (fun (target, snapshot) -> target, read threshold (observations snapshot))
    }

/// タグごとに、そのタグが現れた対象の数と、最も高い頻度を数える。対象の数の多い順に並べる。
let private tally (observations: Observation list) : (string * int * float) list =
    observations
    |> List.groupBy _.Tag
    |> List.map (fun (tag, group) -> tag, group.Length, group |> List.map _.Frequency |> List.max)
    |> List.sortByDescending (fun (tag, count, _) -> count, tag)

/// 読み取りの結果を、人が読む集計の行にする。
/// 読めなかったタグと決められなかったタグは、現れた対象の数の多い順に上からtop件を出す。
let report (top: int) (readings: (DanbooruSnapshot.Target * Reading) list) : string list =
    let all = readings |> List.map snd
    let placed = all |> List.collect _.Placed
    let ambiguous = all |> List.collect _.Ambiguous
    let ignored = all |> List.collect _.Ignored
    let unread = all |> List.collect _.Unread

    let total = placed.Length + ambiguous.Length + ignored.Length + unread.Length

    let summary =
        [ $"対象: %d{readings.Length}件"
          // 枠へ入れたタグには、閾値に届かなかったが曖昧グラフの下位の値として採ったタグも入る。
          $"閾値以上のタグと、上位の値との割合で採ったタグ: 延べ%d{total}件"
          $"- 枠へ入れた: %d{placed.Length}件"
          $"- 枠を決められなかった: %d{ambiguous.Length}件"
          $"- 見た目ではないので読まなかった: %d{ignored.Length}件"
          $"- 読めなかった: %d{unread.Length}件" ]

    let ignoredLines =
        ignored
        |> List.countBy snd
        |> List.sortByDescending snd
        |> List.map (fun (reason, count) -> $"- %s{reason}: %d{count}件")

    let slotLines =
        placed
        |> List.countBy snd
        |> List.sortByDescending snd
        |> List.map (fun (label, count) -> $"- %s{label}: %d{count}件")

    let ambiguousSlots =
        ambiguous
        |> List.map (fun (observation, labels) -> observation.Tag, labels)
        |> Map.ofList

    let ambiguousLines =
        tally (ambiguous |> List.map fst)
        |> List.truncate top
        |> List.map (fun (tag, count, highest) ->
            let labels = String.concat ", " (Map.find tag ambiguousSlots)
            $"- %s{tag}: %d{count}件 最大%.2f{highest} (%s{labels})")

    let unreadTally = tally unread

    let unreadLines =
        unreadTally
        |> List.truncate top
        |> List.map (fun (tag, count, highest) -> $"- %s{tag}: %d{count}件 最大%.2f{highest}")

    List.concat
        [ summary
          [ ""; "枠ごとの入れた数:" ]
          slotLines
          [ ""; "枠を決められなかったタグ:" ]
          ambiguousLines
          [ ""; "読まなかった理由ごとの数:" ]
          ignoredLines
          [ ""; $"読めなかったタグ(%d{unreadTally.Length}種類のうち上位):" ]
          unreadLines ]
