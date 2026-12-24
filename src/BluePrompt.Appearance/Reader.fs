/// 頻度の付いたタグの並びから、見た目の型への読み取り。
/// タグを枠ごとの語彙で読んで、読めた枠へ値を入れる。
///
/// タグがどこから来たのかは知らない。受け取るのはタグの表記と頻度の組だけで、
/// 人の判断を挟まずに、閾値と語彙だけで機械的に決める。
/// 読めなかったタグと、どの枠か決められなかったタグは、黙って落とさずに結果へ残す。
/// 語彙の漏れと、置き場所の規則の不足が、そこから分かる。
///
/// 1つの枠に上位の値と下位の値が一緒に観測された時は、語彙の上位グラフで下位の値へ寄せる。
/// `hair_bun, double_bun`は`double_bun`だけで足りる。
/// 寄せるかどうかに頻度が要る辺があるので、枠ごとに値と頻度を集めてから、まとめて決める。
///
/// 読むのは頻度が閾値以上のタグだが、曖昧グラフの下位の値だけは、上位の値に対する頻度の割合で決める。
/// `long_hair`が読めている対象の`very_long_hair`は、閾値に届かなくても、割合が足りれば採る。
module BluePrompt.Appearance.Reader

open BluePrompt.Appearance.Slot
open BluePrompt.Appearance.Slots
open BluePrompt.Appearance.Type
open BluePrompt.Appearance.Vocabulary

/// 読み取りの結果。
type Reading =
    {
        /// 読めたタグを入れた見た目。
        Appearance: Appearance
        /// 枠へ入れたタグと、入れた枠の名前。頻度の高い順。
        /// 閾値以上で枠の語彙で読めたタグは、上位グラフで下位の値へ寄せたものも、
        /// 上位の値に対する割合が足りずに採らなかったものも含む。
        /// 閾値に届かなかったタグは、曖昧グラフの下位の値として採ったものだけを含む。
        Placed: (Observation * string) list
        /// 複数の枠の語彙で読めて、どの枠か決められなかったタグと、読めた枠の名前。
        Ambiguous: (Observation * string list) list
        /// 見た目ではないので読まなかったタグと、その理由。
        Ignored: (Observation * string) list
        /// どの枠の語彙でも読めず、読まない語の一覧にも無かったタグ。
        Unread: Observation list
    }

/// 見た目ではないので読まないタグ。読まない理由ごとに分けて持つ。
/// 理由で分けておくと、後で表情だけを別の用途に使う、のような見直しがしやすい。
///
/// ここへ入れるのは、キャラクターの姿ではなく、絵ごとに変わる事柄を表すタグだけにする。
/// 見た目の話だが広すぎて枠へ入れられないタグや、扱いを決めていないタグは入れない。
/// 入れてしまうと読めなかったタグの集計から消えて、決めていないことが見えなくなる。
let private ignoredTags: (string * string list) list =
    [ "人数と関係",
      [ "1girl"
        "solo"
        "multiple_girls"
        "2girls"
        "3girls"
        "1boy"
        "twins"
        "sisters"
        "siblings" ]
      "表情",
      [ "blush"
        "open_mouth"
        "smile"
        "closed_mouth"
        "closed_eyes"
        "grin"
        "one_eye_closed"
        "teeth"
        "sweat"
        "sparkling_eyes"
        "unusually_open_eyes"
        "+_+" ]
      "視線と姿勢と仕草",
      [ "looking_at_viewer"
        "sitting"
        "standing"
        "v"
        // 何を持っているかを言わない語。持ち物そのものは別のタグが表す。
        "holding" ]
      "構図と背景",
      [ "simple_background"
        "white_background"
        "full_body"
        "cowboy_shot"
        "outdoors"
        "beach"
        "onsen" ]
      "絵の中の状態", [ "wet"; "wet_clothes"; "wet_shirt"; "blood"; "electricity" ]
      // 衣装違いのタグで引いた対象に付くのは当然で、姿については何も言っていない。
      "衣装違いや企画の印", [ "official_alternate_costume"; "alternate_costume"; "crossover"; "christmas" ]
      "所属",
      [ "rabbit_platoon_(blue_archive)"
        "problem_solver_68_(blue_archive)"
        "prefect_team_(blue_archive)"
        "gourmet_research_society_(blue_archive)"
        "after-school_sweets_club_(blue_archive)"
        "cleaning_&_clearing_(blue_archive)" ]
      "露出の過激な語", [ "nipples"; "ass"; "underwear" ]
      "銃の型番", [ "beretta_92"; "beretta_1301" ]
      "一緒に写るもの", [ "bird"; "mouse_(animal)"; "bicycle"; "skateboard" ]
      // 髪型が素の衣装と違うという印。見た目は姿ごとに独立して読むので、その姿の髪型のタグがあれば足りる。
      "素の衣装と違うという印", [ "official_alternate_hairstyle" ]
      "絵の雰囲気", [ "yume_kawaii" ]
      // 爪や胸が描かれているというだけの語。長い爪や胸の大きさは別のタグが表す。
      "体の部位が描かれているだけの語", [ "fingernails"; "breasts" ] ]

/// 読まないタグから、読まない理由への対応。
let private ignoredReasons: Map<string, string> =
    ignoredTags
    |> List.collect (fun (reason, tags) -> tags |> List.map (fun tag -> key tag, reason))
    |> Map.ofList

/// 観測したタグ1つの行き先。
type private Route =
    /// 枠へ入れる。indexは枠の並びの中の位置で、labelは結果へ残す枠の名前。
    | Slotted of index: int * label: string
    /// 複数の枠の語彙で読めて、どの枠か決められない。
    | Undecided of labels: string list
    /// 見た目ではないので読まない。
    | Excluded of reason: string
    /// どの枠の語彙でも読めない。
    | Unknown

/// 枠の読み方に、並びの中の位置を振ったもの。
let private indexedSlots: (int * Slot) list = List.indexed slots

/// 置き場所の保留の読み方に、枠の後ろへ続く位置を振ったもの。
let private indexedPendingSlots: (int * Slot) list =
    pendingSlots |> List.mapi (fun index slot -> slots.Length + index, slot)

/// タグの行き先を決める。
/// 1つの枠の語彙でだけ読めたタグを、その枠へ入れる。
/// 複数の枠の語彙で読めたタグは、どの枠か決められないので入れずに残す。
/// 語彙は1つのタグが1つの枠でだけ読めるように作っているので、ここへ来るのは語彙の作りの誤りになる。
/// どの枠でも読めないが見た目の話だと分かるタグは、置き場所の保留へ入れる。
let private route (tag: string) : Route =
    match indexedSlots |> List.filter (fun (_, slot) -> slot.Reads tag) with
    | [ index, slot ] -> Slotted(index, slot.Label)
    | [] ->
        match
            indexedPendingSlots |> List.tryFind (fun (_, slot) -> slot.Reads tag),
            Map.tryFind (key tag) ignoredReasons
        with
        | Some(index, slot), _ -> Slotted(index, slot.Label)
        | None, Some reason -> Excluded reason
        | None, None -> Unknown
    | several -> Undecided(several |> List.map (fun (_, slot) -> slot.Label))

/// 頻度が閾値以上のタグを読んで見た目にする。
/// タグごとに行き先を決めてから、枠ごとに、その枠へ入るタグをまとめて読む。
/// 上位グラフで寄せるのに、同じ枠の他の値と頻度が要るため。
///
/// 閾値に届かなかったタグは、曖昧グラフの下位の値として読める枠にだけ渡す。
/// 採るかどうかは、その枠が上位の値との頻度の比で決める。
let read (threshold: float) (observations: Observation list) : Reading =
    let strong, faint =
        observations
        |> List.sortByDescending _.Frequency
        |> List.partition (fun observation -> observation.Frequency >= threshold)

    let routed =
        strong |> List.map (fun observation -> observation, route observation.Tag)

    /// 行き先が、その位置の枠かどうか。
    let goesTo (index: int) (destination: Route) : bool =
        match destination with
        | Slotted(index = target) -> target = index
        | Undecided _
        | Excluded _
        | Unknown -> false

    let placements =
        indexedSlots @ indexedPendingSlots
        |> List.map (fun (index, slot) ->
            let own =
                routed
                |> List.choose (fun (observation, destination) ->
                    if goesTo index destination then Some observation else None)

            // 行き先も確かめて、複数の枠の語彙で読めるタグを、閾値に届かない時だけ入れてしまわないようにする。
            let weighed =
                faint
                |> List.filter (fun observation ->
                    slot.Weighs observation.Tag && goesTo index (route observation.Tag))

            slot.Label, slot.Place own weighed)

    let appearance =
        placements
        |> List.fold (fun appearance (_, placement) -> placement.Fill appearance) empty

    let adopted =
        placements
        |> List.collect (fun (label, placement) ->
            placement.Adopted |> List.map (fun observation -> observation, label))
        |> List.sortByDescending (fun (observation, _) -> observation.Frequency)

    { Appearance = appearance |> moveFakeEars |> moveEyewearOnHead
      // 採った閾値未満の観測は、どれも閾値以上の観測より頻度が低いので、後ろへ繋げば頻度の高い順になる。
      Placed =
        (routed
         |> List.choose (fun (observation, destination) ->
             match destination with
             | Slotted(label = label) -> Some(observation, label)
             | Undecided _
             | Excluded _
             | Unknown -> None))
        @ adopted
      Ambiguous =
        routed
        |> List.choose (fun (observation, destination) ->
            match destination with
            | Undecided(labels = labels) -> Some(observation, labels)
            | Slotted _
            | Excluded _
            | Unknown -> None)
      Ignored =
        routed
        |> List.choose (fun (observation, destination) ->
            match destination with
            | Excluded(reason = reason) -> Some(observation, reason)
            | Slotted _
            | Undecided _
            | Unknown -> None)
      Unread =
        routed
        |> List.choose (fun (observation, destination) ->
            match destination with
            | Unknown -> Some observation
            | Slotted _
            | Undecided _
            | Excluded _ -> None) }
