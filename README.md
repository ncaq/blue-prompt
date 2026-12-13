# blue-prompt

LLMにブルーアーカイブを扱わせる時に役に立つリポジトリ。
それを目指しています。

## 想定利用環境

### LLMサービス

Claudeがメンテナの @ncaq の環境では一番使えるようになっているので、
Claudeを対象に動作確認を行っています。

またローカルLLMを動かしやすい、
[open-webui](https://github.com/open-webui/open-webui)でも、
カスタムモデルとして使えるようにしています。
MetaのMuseのカスタムスキルの形式へも変換できます。

しかし自然言語のデータが多めなので、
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
プラグインとスキル一式をClaude CodeやOpenCodeへ接続できます。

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

ナレッジのスキルのtitleには`資料: `を前置し、
同じキャラのrole-playのスキルと検索の結果で見分けられるようにしています。
キャラ呼称表と学校別キャラクター一覧は、
日本語の問いかけでも検索に届くように日本語の機能語を入れたtitleにして、
毎回の会話の一覧へ載せます。

# 著作権と扱う範囲

このリポジトリは非公式であり、
『ブルーアーカイブ』の権利者とは一切関係がありません。

『ブルーアーカイブ』に関する権利は
NEXON Games Co., Ltd. および Yostar, Inc. に帰属します。

各リソースに共通する方針をここに書きます。
情報源ごとの事情は、
それぞれのリソースのREADME.mdに書いてあります。

## 扱うのは事実

記録するのは、
事実です。

生徒の名前、
所属、
ステータスの数値、
スキルの効果、
実装日といった、
ゲームを遊べば誰でも確認できるものです。
事実それ自体は著作物ではなく、
誰が書いても同じ表現になる部分に著作権は発生しません。

小ネタは、
ゲーム内の事実と現実世界の事実(武器の元ネタなど)をまとめたものです。
これも事実なので、
ゲーム内の事実と同じ扱いに含めます。

## ストーリーの扱い

台詞やストーリーは、
数値と違って表現そのものです。
ゲーム内で確認できる事実だから自由に扱える、
とは言い切れない領域です。

そこで読むのに何が必要かで線を引きます。

### 誰でも読める部分

メインストーリーやイベントストーリーは、
ゲームを起動すれば誰でも読めます。
費用も条件もかかりません。
話の筋を事実として扱う分には、
それほど神経質になる必要はないと考えています。

ただし本文をそのまま並べることはしません。
権利の問題以前に、
参照するためのナレッジとしてかさばるだけで役に立たないからです。
筋を要約する形で扱います。

### 絆ストーリー

絆ストーリーは扱いが違います。

これは基本的にガチャを回して生徒を獲得しないと読めません。
つまり対価を払った人だけが読める部分です。
無料で読める部分と同じ感覚でそのまま載せるのは、
一線を越えていると考えています。

絆ストーリーについては、
何が語られたかの要約と、
そういう設定があるという程度の記述に留めます。
本文を並べることはしません。

## 台詞の扱い

ロビーや戦闘のボイス一覧のように、
ゲーム内で誰でも確認できてwikiにも整理されている台詞は、
既知の事実としてそのまま扱います。
話し方の癖や一人称や語尾は、
[plugins/role-play](./plugins/role-play)のようなリソースが必要とするものです。
表現を鑑賞させるためではなく、
そのキャラクターがどう喋るかという事実を示すために引きます。

絆ストーリーの台詞は上の線引きの通り別で、
本文を並べず要約と短い例に留めます。

## 要請には従う

権利者や情報源の運営から削除や訂正の要請があった場合は、
速やかに対応します。
連絡先はリポジトリのIssueか、
メールアドレス<ncaq@ncaq.net>までお願いします。

# 開発

以下のコマンドはdevShell(direnvをロードした通常の環境)の中で使います。

## フォーマットと統合チェック

フォーマットとリントは以下で実行できます。

```console
nix fmt
```

このうち綴りの検査(typos)は、`plugins`以下を対象から外しています。
中身の大半がwikiruの記事から生成したファイルで、
「M-LOOK」のような固有の表記を英単語の綴り違いとして書き換えてしまうためです。
`plugins`以下の手で書くファイルの綴りも検査されないので、自分で確かめてください。

MarkdownはmarkdownlintでGFMとして壊れていないかを検査します。
列の数が合わない表や定義の無い脚注のように、
読み手のパーサが意図と違う構造を読み取る書き方だけを見ていて、
文体の規則は有効にしていません。
有効にしている規則とその理由は`.markdownlint-cli2.yaml`にあります。
生成物で引っかかった時は、生成物を手で直さずに生成するコードを直して生成し直してください。

統合チェックは以下で実行できます。

```console
nix-fast-build
```

checksの`open-webui-sync`は、
使い捨てのOpen WebUIをsystemd-nspawnのコンテナで立ち上げるNixOSテストで、
Nixのデーモンに`uid-range`のsystem-featureを要求します。
設定の無い環境ではこれだけが落ちるので、
NixOSのマニュアルの"Running Tests"の"System Requirements"に従って設定してください。
CIでは`.github/workflows/check.yml`がこの設定を渡しています。

## ビルドとテスト

slnファイルは使っていないため、
プロジェクトのディレクトリを指定して実行します。

```console
dotnet build src/BluePrompt
dotnet test test/BluePrompt.Test
```

## リント

F#のリンターは統合チェックの一部としても実行されます。
単体で実行したい時は以下を使います。

```console
dotnet msbuild lint.proj /t:AnalyzeFSharpProject -warnaserror -m
```

特定のプロジェクトだけ解析したい時は、
プロジェクトのディレクトリを指定します。

```console
dotnet msbuild src/BluePrompt /t:AnalyzeFSharpProject -warnaserror
```

どちらも解析の前に必要な復元を自分で済ませるため、事前の準備は要りません。

## NuGet依存の更新

fsprojのPackageReferenceを変更したら以下を一回実行するだけで、
deps.jsonとfsharp-analyzers.jsonとDirectory.Build.propsの`FSharpCoreVersion`の再生成と整形が完了します。
コミットは他の変更とまとめて手動で行います。

```console
nix run .#update-deps
```

RenovateのPRでは、
`.github/workflows/update-deps.yml`が同じ再生成をRenovateのブランチへコミットします。

## シークレット

外部のAPIの認証情報は、
[sops](https://getsops.io/)で暗号化して`secrets/`配下にYAMLとして置きます。
暗号化に使う鍵は`.sops.yaml`が決めていて、
復号できるのはそこに載っているGPG鍵の持ち主だけです。

ファイルは環境変数の名前をキーにした、ネストの無いYAMLにします。
`.envrc`が復号して、キーをそのまま環境変数として読み込みます。

新しく作る時も値を変える時も、以下でエディタを開いて編集します。
保存した時に暗号化されます。

```console
sops secrets/danbooru.yaml
```

`.sops.yaml`の鍵を変えた時は、既存のファイルへ以下で反映します。

```console
sops updatekeys secrets/danbooru.yaml
```

## 生成コマンド

生成コマンドを手元のソースから実行する時は、
devShellが置く`blue-prompt`コマンドを使います。
中身は`dotnet run --configuration Release --project src/BluePrompt --`で、
引数はそのまま渡り、相対パスは呼び出した場所が基準になります。
引数無しで起動すると全てのサブコマンドの使い方を表示します。

見た目の生成器は別の実行ファイルで、
同じくdevShellが置く`blue-prompt-appearance`コマンドで実行します。
本体は生成した見た目のソースを参照するので、
生成物がコンパイルできなくなっても生成し直せるように、
生成器だけを本体から分けています。

`plugins/jp-wikiru-bluearchive/`配下のスキルのナレッジと、
`plugins/role-play/`配下のスキルの本文は生成物なので、
手で編集せずこれらのコマンドで生成し直してください。
character.mdやsupplement.mdのような手で書く生成の入力は、
`plugins/`ではなく、その階層を写した`input/`に置いています。
`wikiru`と`roleplay`の生成コマンドは、
読んだ構造を確認する`wikiru article`と`wikiru costume`を除いて、
書き出した直後に`nix fmt`まで実行するので、
生成コマンドだけで内容が確定します。

### wikiruのスナップショット

`wikiru`の生成コマンドはwikiruへ取りに行かず、
ローカルに置いたwikiruのページのスナップショットだけを読みます。
コードを直している間にwikiが編集されても生成物の差分に混ざらず、
差分が変換の違いなのか内容の違いなのかを見分けられます。

wikiruへ取りに行くのは以下のスナップショットの更新だけです。
ページ名を渡さなければ、
`Manifest.fs`に書いた対象と、
`src/BluePrompt.Shared/Roster.fs`の生徒の一覧から導いた対象と、
マニフェストの漏れの確認に使う一覧のページを全て取り直して、
スナップショットを丸ごと入れ替えます。
途中で取得に失敗すると、前のスナップショットがそのまま残ります。

```console
blue-prompt wikiru refresh
```

新しい生徒を足す時のように一部のページだけを足したり取り直したりする時は、
ページ名を渡します。
他のページはそのまま残ります。

```console
blue-prompt wikiru refresh --page '<ページ名>' --page '<ページ名>'
```

スナップショットは`$XDG_CACHE_HOME/blue-prompt/wikiru`に置きます。
`XDG_CACHE_HOME`が無ければ`~/.cache`を使います。
環境変数`BLUE_PROMPT_WIKIRU_SNAPSHOT`でディレクトリを指定すると、そちらを使います。
全てのページの取り直しは指したディレクトリを丸ごと入れ替えるので、
スナップショットだけを置くディレクトリを指してください。
空でもスナップショットでもないディレクトリを指すと、
全てのページの取り直しもページだけの取り直しも、何も書き込まずに止まります。
wikiruのHTMLの原文なので、リポジトリへは置きません。

スナップショットが無い時や、読もうとしたページがスナップショットに無い時は、
取りに行かずに理由を表示して終了コード1で止まります。
生成コマンドは読んだスナップショットのディレクトリと、
ページを取得した時刻の範囲を標準エラーへ出します。

### danbooruのスナップショット

衣装ごとの見た目のタグは、
[danbooru](https://danbooru.donmai.us/)の投稿で一緒に付いていることの多いタグと、
その頻度から集めます。
こちらもdanbooruへ取りに行くのはスナップショットの更新だけです。

名前を渡さなければ、
`src/BluePrompt.Shared/Roster.fs`の全ての生徒と衣装を1件ずつ取り直します。
リクエストの間隔を1秒ずつ空けるので、数分かかります。

```console
blue-prompt-appearance refresh
```

一部だけを取り直す時は、対象の名前を渡します。
名前は生徒のスラッグか、衣装のスラッグを`-`で繋いだものです。

```console
blue-prompt-appearance refresh --name yuuka --name yuuka-track
```

認証情報は環境変数から読みます。
「シークレット」の節の通りに`secrets/danbooru.yaml`をdirenvが読み込んでいれば、
そのまま実行できます。
認証が要るのは、検索に使えるタグが匿名では2つまでで、
素の衣装から衣装違いを2つ除外するクエリが通らないためです。

衣装違いはdanbooruの衣装違いのタグで引き、
素の衣装はキャラクターのタグから衣装違いのタグを除外して引きます。
生徒の一覧のスラッグとdanbooruのタグの名前の食い違いは、
`src/BluePrompt.Appearance.Generator/Target.fs`の上書きの表に書きます。
投稿が1件も無い対象があると、名前の対応の漏れとして一覧を表示して終了コード1で終わります。

スナップショットは`$XDG_CACHE_HOME/blue-prompt/danbooru`に置きます。
環境変数`BLUE_PROMPT_DANBOORU_SNAPSHOT`でディレクトリを指定すると、そちらを使います。

### 見た目の生成

danbooruのスナップショットを全て見た目として読み、
1つの姿につき1つのF#のソースとして、
`src/BluePrompt.Appearance.Generated/`へ書き出します。
対象の名前から見た目を引く索引(Index.fs)も書き出します。
danbooruへは取りに行きません。

```console
blue-prompt-appearance generate --root .
```

本体はこの索引を通して見た目を読み、
role-playスキルの本文の衣装ごとの節へ載せます。
見た目を生成し直した後は、
`blue-prompt roleplay all --root .`でrole-playスキルの本文も生成し直してください。

頻度が閾値以上のタグだけを読みます。
閾値は`--threshold`で渡せて、省略すると0.4です。
対象に無くなった見た目のソースは消します。

書き出したソースは、最後に`nix fmt`を1回だけ実行して整形します。

語彙に無くて読めなかったタグと、
置き場所を決められなかったタグは、
生成の前に集計で確かめられます。

```console
blue-prompt-appearance survey
```

### 立ち絵の取得

見た目を文章で書かせる時の入力にする立ち絵を、
wikiruから取って、見た目ごとの作業ディレクトリへ置きます。
立ち絵のURLは、生徒個別スキルのskill.jsonの基本情報から読みます。

同じ基本情報にあるちびキャラも、一緒に取ります。
立ち絵とは画風の違う、同じ衣装の公式の画像で、
見た目の文章を統合する時に、立ち絵の1枚では紛らわしい所を確かめる資料になります。
ちびキャラを持たない衣装は、名前を表示して飛ばします。

```console
blue-prompt-appearance portrait --root .
```

一部だけを取る時は、対象の名前を渡します。

```console
blue-prompt-appearance portrait --root . --name yuuka --name yuuka-track
```

取得済みの画像は取り直さないので、途中で止まっても続きから再開できます。
取り直したい時は、作業ディレクトリの画像のファイルを消してから実行してください。
wikiruへは接続を使い回して1件ずつ、
前の応答を受け取り終えてから次を取りに行きます。

作業ディレクトリは`$XDG_CACHE_HOME/blue-prompt/appearance/<対象の名前>/`で、
立ち絵は`portrait.png`、ちびキャラは`chibi.png`のように、
中身の先頭のシグネチャから決めた拡張子を付けた名前で置きます。
画像と分からない中身が返ってきた時は、保存せずに止まります。
環境変数`BLUE_PROMPT_APPEARANCE_WORK`でディレクトリを指定すると、そちらを使います。

### 立ち絵の記述

取得した立ち絵をOllamaのモデルへ見せて、見えているものを文章で書かせます。
モデルを1つ指定して、全ての生徒と衣装を順に回します。
ローカルのモデルはVRAMに1つしか載らないので、
複数のモデルに書かせる時は、モデルごとに1回ずつ実行してください。

```console
blue-prompt-appearance describe --root . --model gemma4-31b-mtp:q4_k_m
```

一部だけを書かせる時は、対象の名前を渡します。

```console
blue-prompt-appearance describe --root . --model gemma4-31b-mtp:q4_k_m --name yuuka-track
```

モデルへ渡すのは、`prompt/appearance/describe.md`の指示と立ち絵だけです。
対象の名前もdanbooruのタグも渡しません。
この段階では先入観を持たせずに立ち絵を見させて、見えたものをなるべく多く書かせます。
タグとの突き合わせと、要らない記述の削ぎ落としは、複数のモデルの出力を統合する段階でします。

出力は作業ディレクトリへ、モデルごとに別のファイルとして置きます。
`gemma4-31b-mtp:q4_k_m`の出力なら`gemma4-31b-mtp-q4_k_m.md`で、
同じ名前の`.json`に、モデルと入力の要約と書かせた時刻を記録します。
今の指示と立ち絵から作った出力が既にある見た目は書かせないので、
途中で止まっても続きから再開できます。
指示を直した時は、全ての見た目が作り直されます。

Ollamaの接続先は`--base-url`で渡せて、省略すると`http://localhost:11434`です。

### 一括更新

`src/BluePrompt/Manifest.fs`に書いた対象と、
`src/BluePrompt.Shared/Roster.fs`の生徒の一覧から導いた対象を、
全てスナップショットから読んで書き出し、
続けてrole-playスキルの本文も生成し直してから、
最後に`nix fmt`を1回だけ実行します。
対象のパスはリポジトリのルートからの相対で、`--root`で基準を渡します。

```console
blue-prompt wikiru all --root .
```

wikiの更新を取り込む時は、先にスナップショットを取り直します。

```console
blue-prompt wikiru refresh
blue-prompt wikiru all --root .
```

読み出しに失敗した対象があれば、失敗した対象の名前と理由を表示して終了コード1で止まります。
失敗時は整形もrole-playスキルの生成もしないので、
書き出し済みの生成物は整形されないまま残ります。

wikiruのスナップショットも読まずrole-playスキルの本文だけを全て生成し直す時は以下を使います。
テンプレートを直した時と、
統合チェックの`roleplay-generated`が生成物の鮮度を確かめる時に使われます。

```console
blue-prompt roleplay all --root .
```

### マニフェストの漏れの確認

生徒と衣装違いは`src/BluePrompt.Shared/Roster.fs`へ、
それ以外の対象は`Manifest.fs`へ手で足すため、
wikiruへ生徒や衣装違いが増えても一括更新は何も言いません。
漏れは以下で調べます。
スナップショットのwikiruの一覧と突き合わせるだけで、何も書き出しません。
食い違いが1つでもあれば終了コード1で止まります。
wikiruの今の一覧と比べるには、先にスナップショットを取り直します。

```console
blue-prompt wikiru refresh
blue-prompt wikiru check-manifest
```

スナップショットは手元にしか無いため、統合チェックには含めていません。

### 個別の生成

新しい生徒を足す時は、
`wikiru refresh --page`でそのページをスナップショットへ足し、
個別のコマンドで生成してから、
以後の一括更新に含めるために、
生徒は`src/BluePrompt.Shared/Roster.fs`へ、
それ以外の対象は`Manifest.fs`へ足してください。
個別のコマンドもスナップショットだけを読みます。

一般的なページを整形した`reference.md`は以下で生成します。

```console
blue-prompt wikiru knowledge --page '<ページ名>' --output <出力ファイル>
```

キャラ呼称表のスキルは、
LLM参照用の`reference.md`と機械読み出し用の`reference.json`を以下で同時に生成します。
同じ内容を形式だけ変えて持つので、名前を揃えて拡張子だけを変えています。

```console
blue-prompt wikiru appellation --page 'キャラ呼称表' \
  --markdown-output plugins/jp-wikiru-bluearchive/skills/appellation/reference.md \
  --json-output plugins/jp-wikiru-bluearchive/skills/appellation/reference.json
```

学校別キャラクター一覧のスキルは、
学校ごとの表にまとめた`reference.md`と機械読み出し用の`reference.json`を以下で同時に生成します。

```console
blue-prompt wikiru school --page '学校別' \
  --markdown-output plugins/jp-wikiru-bluearchive/skills/character-index-by-group/reference.md \
  --json-output plugins/jp-wikiru-bluearchive/skills/character-index-by-group/reference.json
```

生徒個別のスキルはナレッジを埋め込んだ`SKILL.md`全体を以下で生成します。
スキル名は出力先のディレクトリ名から導出されます。
同じディレクトリへ、読んだページの型を`skill.json`として書き出します。
role-playスキルの本文はこのJSONから組み立てます。
配布のどの経路で`skill.json`を除くのかは、
[role-playのREADME](plugins/role-play/README.md)の「生成の入力の置き場所」にあります。

```console
blue-prompt wikiru student-skill --page '<生徒のページ名>' --output <SKILL.mdの出力パス>
```

プレイアブルではない登場人物のスキルは以下で生成します。

```console
blue-prompt wikiru unplayable-skill --page '<ページ名>' --output <SKILL.mdの出力パス>
```

どちらも手で書き足す補足を、
出力先の`plugins/`の階層を`input/`へ写した場所から自動で読みます。
`plugins/jp-wikiru-bluearchive/skills/costume-akira/SKILL.md`へ書き出すなら、
`input/jp-wikiru-bluearchive/skills/costume-akira/supplement.md`です。
ファイルが無ければ補足は足されません。

role-playスキルの本文は、
`input/role-play/SKILL.template.md`へ生徒ごとに決まる値を差し込んで以下で生成します。
character.mdとquote/とappearance/は`--input`のディレクトリから読みます。
衣装は`--costume`へ衣装ごとの`skill.json`を並べた順に載ります。
wikiruへはアクセスせず、リポジトリへ併置した生成物だけで完結します。

```console
blue-prompt roleplay skill --character '<キャラクター名>' \
  --template input/role-play \
  --input input/role-play/skills/<生徒> \
  --appellation plugins/jp-wikiru-bluearchive/skills/appellation/reference.json \
  --costume plugins/jp-wikiru-bluearchive/skills/<生徒個別スキル>/skill.json \
  --output <スキルのディレクトリ>
```

ページの読み方を調整する時は、
以下でMarkdownへ書き出す前の記事の構造をJSONで確認できます。
`nix fmt`は実行しません。

```console
blue-prompt wikiru article --page '<ページ名>' --output <出力ファイル>
```

生徒個別ページは、記事の構造をさらに節ごとの専用の型として読んでいます。
以下でその構造をJSONで確認できます。
`content`の`Case`が`Other`の節は、専用の型で読まずに汎用の構造のまま持っている節です。

```console
blue-prompt wikiru costume --page '<生徒のページ名>' --output <出力ファイル>
```

専用の型で読もうとして読めなかった節があると、
生成コマンドはページ名と節と理由を標準エラーへ出します。
その節も汎用の構造のまま書き出されるので、生成物の中身が欠けることはありません。

### Open WebUI向けの生成と同期

全スキル分のModelとKnowledgeは以下で生成します。
出力はビルド成果物でリポジトリへはコミットしないため、
`nix fmt`は実行しません。

```console
nix build .#open-webui-model
nix build .#open-webui-knowledge
```

個別のスキルを変換したい時は以下を使います。

```console
blue-prompt open-webui model --skill <スキルディレクトリ> --output <出力ファイル>
blue-prompt open-webui knowledge --skill <スキルディレクトリ> --output <出力ディレクトリ>
```

`--skill`と`--output`の組は繰り返して渡せて、渡した順に対応します。
全スキル分の生成は、起動のたびに掛かるランタイムの立ち上げを1回で済ませるために、
この形で全ての組を1回の起動へ渡しています。

生成したModelとKnowledgeは以下で対象インスタンスへ同期できます。

```console
blue-prompt open-webui sync --model <モデル定義ディレクトリ> --base-url <ベースURL> \
  [--base-model-id <id>] [--api-key-file <パス>] \
  [--knowledge <ディレクトリ>] [--rag-template-file <パス>]
```

登録先へ書き込んだ項目だけを1行ずつ表示して、
変更の無い項目は表示しません。
最後に、対象の総数と書き込んだ件数を1行で表示します。
この行が出ていれば、同期は最後まで走っています。

```text
同期完了: Model 152件中変更0件、Knowledge 336件中変更0件、RAGテンプレート変更なし
```
