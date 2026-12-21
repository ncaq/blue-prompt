# blue-prompt

LLMにブルーアーカイブを扱わせる時に役に立つリポジトリ。
それを目指しています。

## 想定利用環境

### 動作を確認しているハーネス

- [Claude Code](https://code.claude.com/docs)
- [OpenCode](https://opencode.ai/)
- [Claude.ai](https://claude.ai/)
- [ClaudeのAndroidアプリ](https://play.google.com/store/apps/details?id=com.anthropic.claude)
- [Muse](https://muse.ai/)
- [Open WebUI](https://github.com/open-webui/open-webui)

Claudeがメンテナの @ncaq の環境では一番使えるようになっているので、
Claudeを主な対象にしています。
MetaのMuseへはカスタムスキルの形式へ変換して、
ローカルLLMを動かしやすいOpen WebUIへはカスタムモデルとして導入します。

自然言語のデータが多めなので、
フォーマットさえ変換すれば、
普通のLLMサービスならある程度は使えると思います。

## 典型的な使い方

ClaudeのProjectを作成して、
このGitHubリポジトリをファイルとして追加して、
必要なリソースを選択することを想定しています。

必要なリソースはその時次第で選択してください。

[スキル](https://platform.claude.com/docs/en/agents-and-tools/agent-skills/overview)
として提供しているリソースは、
Claude CodeとClaude.aiのweb版にそれぞれ導入することもできます。

# 利用できるリソース

## [plugins/role-play](./plugins/role-play)

『ブルーアーカイブ』のキャラクターとして振る舞わせるスキル集です。

もともとは[Claudeのカスタムスタイル](https://support.claude.com/ja/articles/10181068-%E3%82%B9%E3%82%BF%E3%82%A4%E3%83%AB%E3%81%AE%E8%A8%AD%E5%AE%9A%E3%81%A8%E4%BD%BF%E7%94%A8)
向けに書いていたものですが、
スタイル機能が廃止されてスキルへの移行が案内されたため、
スキルとして書き直しました。

## [plugins/jp-wikiru-bluearchive](./plugins/jp-wikiru-bluearchive)

[ブルーアーカイブ(ブルアカ)攻略有志Wiki](https://bluearchive.wikiru.jp/)
の情報を、
LLMがナレッジベースとして参照しやすい形に整えるためのプラグインです。

LLMはブルーアーカイブについてそれらしい嘘をつくため、
記憶ではなく出典のある事実を引かせることを狙っています。

扱うのはゲーム内で確認できる事実と、
ゲーム内外の事実をまとめた小ネタで、
wiki独自の解説や考察はそのままの形では置きません。
構成したナレッジはリポジトリに置き、
同じページを何度も取得しに行かずに済むようにします。
詳しくは[プラグインのREADME.md](./plugins/jp-wikiru-bluearchive/README.md)を参照してください。

# スキルの導入方法

## Claude Code

このリポジトリ自体がマーケットプレイスになっています。

```console
/plugin marketplace add ncaq/blue-prompt
/plugin install role-play@blue-prompt
```

## home-manager

`homeModules.default`をimportすると、
プラグインとスキル一式をClaude CodeやOpenCodeやMuseへ接続できます。

flakeのinputに追加します。

```nix
{
  inputs.blue-prompt.url = "github:ncaq/blue-prompt";
}
```

home-managerの構成に組み込みます。

```nix
{
  imports = [ inputs.blue-prompt.homeModules.default ];

  blue-prompt = {
    claude-code.enable = true;
    opencode.enable = true;
    muse.enable = true;
  };
}
```

- `blue-prompt.claude-code.enable`は全プラグインを`programs.claude-code.plugins`へ追加します
- `blue-prompt.opencode.enable`は各プラグインのスキルをフラットに展開して`~/.config/opencode/skills/blue-prompt/`へまとめて置きます。
  OpenCodeはプラグインの単位を持たず、
  素のスキル名のままでは他のマーケットプレイスのスキル名と衝突しうるため、
  どのスキルも`role-play-himari`や`jp-wikiru-bluearchive-costume-himari`のように、
  プラグイン名をprefixにした名前になります。
  スキルを`programs.opencode.skills`へ1つずつ登録すると数百のスキルの分だけ評価が重くなるため、
  このオプションは使わずディレクトリを1つリンクします。
  `programs.opencode.skills`へ属性セットで登録した他のスキルとは併用でき、
  名前が重なった時はassertionでエラーになります
- `blue-prompt.muse.enable`は[Muse](#muse)の形式へ変換したスキル一式を、
  1つのリンクで`~/workspace/custom-skills/blue-prompt/`へまとめて置きます。
  Museのカスタムスキルの検索は1段深い配置も拾います

`programs.claude-code`や`programs.opencode`自体の有効化や設定は、
通常通りhome-manager側で行ってください。
有効化されていない場合はassertionでエラーになります。

## Claude.aiのweb版

### マーケットプレイスから導入する

Claude.aiのweb版もプラグインのマーケットプレイスに対応しているため、
Claude Codeと同じくこのリポジトリをそのまま追加できます。
生成物を作ってアップロードする手間が無いので、
基本的にはこちらを使ってください。

- 左のサイドバーの`Customize`を開く
- `Plugins`タブを開く
- `Personal plugins`の`+`から`Add marketplace`を選ぶ
- `Add from a repository`を選んで`https://github.com/ncaq/blue-prompt`を入力する

追加すると`role-play`と`jp-wikiru-bluearchive`が一覧に出るので、
使いたいプラグインを個別に有効化してください。

リポジトリ側の更新はマーケットプレイスから同期されるので、
スキルを改良するたびにZIPを作り直してアップロードし直す必要はありません。

[プラグインは有料プラン(Pro, Max, Team, Enterprise)の機能です](https://support.claude.com/en/articles/13837440-use-plugins-in-claude)。

### ZIPファイルをアップロードする

マーケットプレイスを使わず、
スキル単体をZIPファイルでアップロードすることもできます。
アップロードするファイルをNixで生成できます。
cloneしていなくても以下のコマンドで生成できます。

```console
nix build github:ncaq/blue-prompt#claude-ai-skill
ls result
```

cloneしている場合はリポジトリのルートで以下を実行してください。

```console
nix build .#claude-ai-skill
```

生成されるZIPファイルは`<プラグイン名>-<スキル名>.zip`の形式で、
スキルごとに1つずつ作られます。
利用したいキャラクターのファイルを個別にアップロードしてください。

アップロードは、
`Settings`の`Capabilities`で`Code execution and file creation`を有効にした上で、
`Customize`の`Skills`から行います。

## モバイルアプリ

[公式ドキュメント](https://platform.claude.com/docs/en/agents-and-tools/agent-skills/overview)
がスキルの動作環境として挙げているのは、
Claude API、Claude Code、Claude.aiのweb版の3つで、
iOSとAndroidのアプリについては記載がありません。

しかしプラグインはアカウントに対して追加されるものなので、
web版でマーケットプレイスからプラグインを追加しておけば、
モバイルアプリからでも使えることを確認しています。

ただしアプリ側にはスキルを選ぶ画面が見当たらないため、
会話の最初に「ユウカのスキルを使って」のように、
使いたいスキルを明示的に指定してください。

## Muse

MetaのMuseのカスタムスキルとして使えるように、
全てのスキルをMuseの形式へ変換して書き出せます。

```console
dotnet run --configuration Release --project src/BluePrompt -- muse skills --plugins plugins --output ~/workspace/custom-skills
```

Museのカスタムスキルはプラグインの単位を持たないので、
スキルの名前は`blue_prompt_role_play_yuuka`のようにプラグイン名を前置したsnake_caseになります。
role-playの本文が参照するナレッジの名前も、この名前へ書き換えます。

書き出し先は同期します。
書き出さなかった`blue_prompt_`で始まるディレクトリは消すので、
改名や削除で無くなったスキルは残りません。
`blue_prompt_`で始まらない他のカスタムスキルには触れません。

入力はコミット済みの`plugins/`だけなので、
wikiruやdanbooruのスナップショットの無い環境でも実行できます。
Nixを使える環境では、
同じ変換をした一式を`nix build .#muse-skills`で作れます。
home-managerを使える環境では、
[home-manager](#home-manager)の`blue-prompt.muse.enable`で一式を宣言的に接続できます。

ナレッジのスキルのtitleには`資料: `を前置し、
同じキャラのrole-playのスキルと検索の結果で見分けられるようにしています。
キャラ呼称表と学校別キャラクター一覧は、
日本語の問いかけでも検索に届くように日本語の機能語を入れたtitleにして、
毎回の会話の一覧へ載せます。

## Open WebUI

[Open WebUI](https://github.com/open-webui/open-webui)には、
Claude Codeのスキルのような指示書と参照ファイルの組をオンデマンドで読み込む仕組みがありません。
そのため、
SKILL.mdの本文を、
システムプロンプトへ焼き込んだワークスペースModelの作成フォームJSONへ変換します。
読ませたい参照データは本文が節として持っている前提なので、
変換の側では参照ファイルを解決しません。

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

### 検証しているRAG設定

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

### NixOSモジュールによる宣言的な同期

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

# 著作権と扱う範囲

このリポジトリは非公式であり、
『ブルーアーカイブ』の権利者とは一切関係がありません。

『ブルーアーカイブ』に関する権利は
NEXON Games Co., Ltd. および Yostar, Inc. に帰属します。

扱うのはゲーム内で確認できる事実で、
ストーリーと台詞は読むのに何が必要かで線を引いています。
各リソースに共通する方針は[docs/copyright.md](./docs/copyright.md)に書いてあります。

権利者や情報源の運営から削除や訂正の要請があった場合は、
速やかに対応します。
連絡先はリポジトリのIssueか、
メールアドレス<ncaq@ncaq.net>までお願いします。

# 開発

フォーマットやビルドとテスト、生成物を生成し直すコマンドといった、
リポジトリを変更する時の手順は[docs/development.md](./docs/development.md)に書いてあります。
