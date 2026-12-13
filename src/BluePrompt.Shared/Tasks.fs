/// Taskを逐次に回す部品。
module BluePrompt.Tasks

open System.Threading.Tasks

/// 先頭から順に、前の段を待ってから次の段を走らせて畳み込む。
let foldSequential
    (folder: 'State -> 'T -> Task<'State>)
    (state: 'State)
    (items: 'T list)
    : Task<'State> =
    items
    |> List.fold
        (fun (previous: Task<'State>) item ->
            task {
                let! current = previous
                return! folder current item
            })
        (Task.FromResult state)

/// 先頭から順に1つずつfを走らせ、終わるたびにprogressへ伝えて、要素と結果の組を元の順に並べる。
/// 途中で失敗した時は、そこで止まる。
let mapSequential
    (f: 'T -> Task<'U>)
    (progress: 'T -> 'U -> unit)
    (items: 'T list)
    : Task<('T * 'U) list> =
    task {
        let! reversed =
            items
            |> foldSequential
                (fun results item ->
                    task {
                        let! result = f item
                        progress item result
                        return (item, result) :: results
                    })
                []

        return List.rev reversed
    }

/// Optionの中身があればfを走らせる。
let traverseOption (f: 'T -> Task<'U>) (value: 'T option) : Task<'U option> =
    match value with
    | Some value ->
        task {
            let! result = f value
            return Some result
        }
    | None -> Task.FromResult None
