/// 例外の送出を確かめるための部品。
/// F#の例外は中身で等しさが決まるので、
/// 型と持っている値を1つの値としてまとめて見比べる。
module BluePrompt.Test.Expect

open System.Threading.Tasks
open Xunit

/// actionがexpectedと等しい例外を送出することを確かめる。
let raises (expected: exn) (action: unit -> 'T) : unit =
    Assert.Equal(expected, Assert.ThrowsAny<exn>(fun () -> action () |> ignore))

/// 非同期のactionがexpectedと等しい例外を送出することを確かめる。
let raisesAsync (expected: exn) (action: unit -> Task<'T>) : Task<unit> =
    task {
        let! raised = Assert.ThrowsAnyAsync<exn>(fun () -> action () :> Task)
        Assert.Equal(expected, raised)
    }
