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

SKILL.mdがAgent Skillsの仕様に沿っているかは、
統合チェックの`skills-lint`が[agnix](https://github.com/agent-sh/agnix)で検査します。
`name`の文字種や長さ、ディレクトリ名との食い違い、知らないフロントマターのキーなどを見ます。
同じスキルをClaude Codeのプラグインとしての形と、
マニフェストを除いた形の2通りで検査していて、
理由は`flake.nix`の`skills-lint`にあります。
無効にしている規則とその理由は`.agnix.toml`にあります。
これだけを実行したい時は以下を使います。

```console
nix build .#checks.x86_64-linux.skills-lint
```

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

`flake.nix`でパッケージにしているagnixの版を上げた時も同じコマンドで、
ソースとCargoの依存のhashがその版のものへ書き換わります。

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

一部だけを取り直す時は、見た目を持つ姿の名前を渡します。
名前は生徒のスラッグか、衣装のスラッグを`-`で繋いだものです。
シュン（水着）のようにスタイルで姿の変わる衣装は、
`Roster.fs`がスタイルごとに決めた名前(`shun-swimsuit`と`shun-small-swimsuit`)です。

```console
blue-prompt-appearance refresh --name yuuka --name yuuka-track
```

認証情報は環境変数から読みます。
「シークレット」の節の通りに`secrets/danbooru.yaml`をdirenvが読み込んでいれば、
そのまま実行できます。
認証が要るのは、検索に使えるタグが匿名では2つまでで、
素の衣装から衣装違いを2つ除外するクエリが通らないためです。

衣装違いはdanbooruの衣装違いのタグで引き、
素の衣装はキャラクターのタグで引きます。
同じ生徒の他の姿は、タグの含意の親子関係で決めた分だけ除外します。
素の衣装は全ての衣装違いを、衣装違いは他の衣装違いを除外します。
自分のタグが含意するタグの姿は、除外すると自分の投稿まで消えるので除外しません。
シュエリン（水着）のタグはシュン（幼女）のタグを含意するので、
シュエリン（水着）からシュン（幼女）は除外せず、シュン（幼女）からシュエリン（水着）を除外します。
生徒の一覧のスラッグとdanbooruのタグの名前の食い違いと、
衣装違いのタグからは導けない含意の親子関係は、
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

同じ枠に上位の値と下位の値が一緒に観測された時は、
語彙の上位グラフで下位の値へ寄せます。
`hair_bun`と`double_bun`なら`double_bun`だけが残り、
`black_horns`と`demon_horns`なら`black_demon_horns`になります。
`long_hair`と`very_long_hair`のように同じ尺度の別々の段を表す組は、
上位の値に対する頻度の割合で、どの段なのかを決めます。
この組の下位の値だけは、閾値に届かなくても、割合が足りれば読みます。
上位グラフは`src/BluePrompt.Appearance/Type/`の語彙ごとに、
danbooruの含意に由来する辺と、それを補う辺と、頻度で決める辺を分けて置いています。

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
一括更新がwikiruのキャラクター一覧と学校別キャラクター一覧から書き出した生成物と突き合わせるだけで、
スナップショットは読まず、何も書き出しません。
食い違いが1つでもあれば終了コード1で止まります。

```console
blue-prompt wikiru check-manifest --root .
```

スナップショットを読まないので、統合チェックの`manifest-coverage`としても実行されます。
wikiruの今の一覧と比べるには、先にスナップショットを取り直して一括更新します。

```console
blue-prompt wikiru refresh
blue-prompt wikiru all --root .
blue-prompt wikiru check-manifest --root .
```

### 個別の生成

新しい生徒を足す時は、個別のコマンドではなく一括更新を通します。
まず`wikiru refresh`でスナップショットを丸ごと取り直し、
生徒は`src/BluePrompt.Shared/Roster.fs`へ、
それ以外の対象は`Manifest.fs`へ足してから、
`wikiru all`で一括更新してください。
統合チェックの`manifest-coverage`は一括更新が書き出したキャラクター一覧と突き合わせるので、
個別のコマンドだけで足すと、一覧が古いまま残ってチェックが落ちます。

個別のコマンドは、ページの読み方を直す間に1つの対象だけを確かめる時に使います。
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

マニフェストの漏れの確認が読む、キャラクター一覧のページ名のJSONは以下で生成します。
学校別キャラクター一覧は衣装違いを持たないので、衣装違いの漏れはこちらで調べます。

```console
blue-prompt wikiru character-list --page 'キャラクター一覧' \
  --output plugins/jp-wikiru-bluearchive/skills/character-index-by-group/character-list.json
```

生徒個別のスキルはナレッジを埋め込んだ`SKILL.md`全体を以下で生成します。
スキル名は出力先のディレクトリ名から導出されます。
同じディレクトリへ、読んだページの型を`skill.json`として書き出します。
role-playスキルの本文はこのJSONから組み立てます。
配布のどの経路で`skill.json`を除くのかは、
[role-playのREADME](../plugins/role-play/README.md)の「生成の入力の置き場所」にあります。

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
