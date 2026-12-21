# Open WebUI

[Open WebUI](https://github.com/open-webui/open-webui)には、
Claude Codeのスキルのような指示書と参照ファイルの組をオンデマンドで読み込む仕組みがありません。
そのため、
SKILL.mdの本文を、
システムプロンプトへ焼き込んだワークスペースModelの作成フォームJSONへ変換します。
読ませたい参照データは本文が節として持っている前提なので、
変換の側では参照ファイルを解決しません。

## Modelを生成して登録する

cloneしていなくても以下のコマンドで生成できます。

```console
nix build github:ncaq/blue-prompt#open-webui-model
ls result
```

cloneしている場合はリポジトリのルートで以下を実行してください。

```console
nix build .#open-webui-model
```

生成されるJSONファイルは`<プラグイン名>-<スキル名>.json`の形式で、
スキルごとに1つずつ作られます。
Open WebUIの`POST /api/v1/models/create`へそのまま渡して登録できます。

```console
curl -X POST "$OPEN_WEBUI_URL/api/v1/models/create" \
  -H "Authorization: Bearer $OPEN_WEBUI_API_KEY" \
  -H "Content-Type: application/json" \
  -d @result/role-play-yuuka.json
```

実際に推論へ使う上流モデルを表す`base_model_id`は、
登録先のインスタンスに依存するため`null`で生成されます。
登録後にワークスペースのモデル編集画面か更新APIで基盤モデルを設定してください。

なお`appellation`のような事実を引くスキルは、
参照ファイルへのリンクを本文に持つためエラーで止まります。
Open WebUIには会話の途中でファイルを開く手段が無く、
リンクを残しても開けない参照を読ませるだけだからです。
これらは`nix build .#open-webui-knowledge`で作るKnowledgeコレクションとして登録してください。

## 検証しているRAG設定

Knowledgeコレクションの分割の粒度は、
作者が以下のRAG設定のインスタンスで検索が当たることを実測して決めています。
別の設定でも動きますが、
検索の当たり方はこの構成でしか検証していません。

- 埋め込みモデル: [intfloat/multilingual-e5-large](https://huggingface.co/intfloat/multilingual-e5-large)。
  e5系はprefixを前提に学習されているため、
  `RAG_EMBEDDING_QUERY_PREFIX`に`query: `を、
  `RAG_EMBEDDING_CONTENT_PREFIX`に`passage: `を指定します
- 埋め込みエンジン: `RAG_EMBEDDING_ENGINE`は`ollama`で、GGUFのq8_0量子化。
  ただしエンジンの違いは検索精度に影響しないことを実測で確認しているので、
  既定のsentence-transformersのままモデル名だけ合わせても同じ結果になります
- 分割と検索: `CHUNK_SIZE`は1000、`CHUNK_OVERLAP`は100、`RAG_TOP_K`は3の、
  いずれもOpen WebUIの既定値。ハイブリッド検索とリランカーは使っていません
- ベクタDB: `VECTOR_DB`は`pgvector`。
  既定のChromaDBでの動作は未検証ですが、検索の当たり方が変わる要素ではないはずです

実測の経緯と数値は以下のissueに記録があります。

- エンジンの選定: https://github.com/ncaq/blue-prompt/issues/171
- モデルの選定: https://github.com/ncaq/blue-prompt/issues/196

この設定での登録先の実際の構築は、
作者のdotfilesの https://github.com/ncaq/dotfiles/pull/1550 が行っています。

モデルの乗り換えや、
ハイブリッド検索とリランカーの導入でこの前提が変わる時は、
モデルの選定のissueの測定をやり直した上でこの節を更新します。

## NixOSモジュールによる宣言的な同期

Open WebUIをNixOSで運用している場合は、
`nixosModules.default`をimportすると、
全スキル分のModelを対象インスタンスへ宣言的に同期できます。
エンドポイントのURLのような、
登録先のインスタンスに依存してこのリポジトリからは知り得ない情報だけを入力します。

```nix
{
  imports = [ inputs.blue-prompt.nixosModules.default ];

  blue-prompt.open-webui = {
    enable = true;
    url = "http://open-webui.example.com:8080";
    # 実際に推論へ使う上流モデル。
    # 省略すると新規作成時はnullになり、登録後にUIで選んだ値を保持します。
    baseModelId = "qwen3:32b";
    # 認証を有効にしているインスタンスではAPIキーのファイルを指定します。
    # systemdのcredentialとして実行時に読むためNix storeへは入りません。
    # apiKeyFile = "/run/secrets/open-webui-api-key";
  };
}
```

Open WebUIは`WEBUI_AUTH`を無効にしてもAPIにはBearerトークンを要求するため、
`apiKeyFile`を省略した場合は、
認証無効時のadminとしてサインインしてトークンを取得してから同期します。
UIが裏で行っているのと同じことを自分で行うだけなので、
インスタンス側に追加の設定は要りません。

systemdサービスが、
起動時とスキルの変更時にAPIで登録済みのModelと突き合わせて、
無ければ作成し、
差分があれば更新し、
差分が無ければ何も書き込みません。
繰り返し実行しても結果は同じです。

同期は裏で走り、
boot時の`multi-user.target`の到達や`nixos-rebuild switch`は完了を待ちません。
Knowledgeのアップロードは登録先での埋め込みで長く掛かるためです。
成否は`nixos-rebuild`の出力には出ないので、
`systemctl status blue-prompt-open-webui-sync`とジャーナルで確かめてください。

スキルが改良された時は、
flake inputを更新して構成を切り替えるだけで、
変わったModelが自動で上書きされます。
UIでシステムプロンプトなどを書き換えていても、
スキル側の内容で上書きされます(`base_model_id`の選択は保持されます)。
また更新が発生した時は、
公開範囲やタグのような同期が管理しないUI側の設定も、
まとめてリセットされる可能性があります。

スキル側から消えたModelの削除までは行わないので、
不要になったModelはUIか削除APIで消してください。
