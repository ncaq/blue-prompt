/// F#の標準ライブラリに無い、リストの小さな部品。
module BluePrompt.Lists

/// 先頭から条件を満たし続ける間の要素と、その残りへ分ける。
let span (predicate: 'T -> bool) (list: 'T list) : 'T list * 'T list =
    List.takeWhile predicate list, List.skipWhile predicate list
