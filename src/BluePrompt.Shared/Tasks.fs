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

/// Optionの中身があればfを走らせる。
let traverseOption (f: 'T -> Task<'U>) (value: 'T option) : Task<'U option> =
    match value with
    | Some value ->
        task {
            let! result = f value
            return Some result
        }
    | None -> Task.FromResult None
