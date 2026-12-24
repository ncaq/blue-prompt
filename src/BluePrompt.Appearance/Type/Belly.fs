/// 腹の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Belly

open BluePrompt.Appearance.Vocabulary

/// 腹の露出。服の上からへそが分かる場合も含む。
[<Struct>]
type BellyExposure =
    | Navel
    | Midriff
    | CoveredNavel

let bellyExposure: Vocabulary<BellyExposure> =
    ofUnion (fun exposure ->
        match exposure with
        | Navel -> names "navel" []
        | Midriff -> names "midriff" [ "stomach" ]
        | CoveredNavel -> names "covered_navel" [])

/// 腹。
/// 腹を覆う衣服の本体は胸の上衣か腰の下衣に書くので、露出だけを持つ。
type Belly =
    {
        /// 腹の露出。衣装。
        BellyExposure: BellyExposure list
    }
