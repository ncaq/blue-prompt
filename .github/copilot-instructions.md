# 出力設定

## 言語

AIは人間に話すときは日本語を使ってください。

しかし既存のコードのコメントなどが日本語ではない場合は、
コメント等は既存の言語に合わせてください。

## 記号

ASCIIに対応する全角形(Fullwidth Forms)は使用禁止。

具体的には以下のような文字:

- 全角括弧 `（）` → 半角 `()`
- 全角コロン `：` → 半角 `:`
- 全角カンマ `，` → 半角 `,`
- 全角数字 `０-９` → 半角 `0-9`

# コマンド

フォーマット、統合チェック、ビルドとテスト、リント、NuGet依存の更新、生成コマンドの使い方は、
`docs/development.md`にあります。

[nix-tasuke](https://github.com/ncaq/konoka/tree/master/plugins/nix-tasuke)プラグインにより、
Claudeの応答完了時にStopフックで`nix fmt`が自動実行されます。
ファイルの差分が出ることがあります。

# リポジトリ構成

様々なコーディングエージェント向けの`AGENTS.md`と、
Claude Code向けの`CLAUDE.md`は、
以下のように`.github/copilot-instructions.md`のシンボリックリンクになっています。

```console
AGENTS.md -> .github/copilot-instructions.md
CLAUDE.md -> .github/copilot-instructions.md
```

これにより各種LLM向けのドキュメントを一元管理しています。

設計の理由は、なるべく関係するコードのコメントに書いています。
ここに書くのはリポジトリ全体に効く規則と、隣に置くコードが無い説明だけです。

# F#

文字列の形の判定と書き換えは正規表現ではなく、
パーサコンビネータの[XParsec](https://roboz0r.github.io/XParsec/)で書きます。

JSONは[FSharp.SystemTextJson](https://github.com/Tarmil/FSharp.SystemTextJson)で、
F#のレコードとの対応として読み書きします。
`JsonNode`で木を組み立てたり、キーの道を辿って値を読んだりはしません。
APIの応答も、読む欄だけを持つレコードで受けます。

ファイルシステムのパスはstringではなく、
[Singulink.IO.FileSystem](https://github.com/Singulink/Singulink.IO.FileSystem)の、
絶対か相対か、ファイルかディレクトリかを区別する型で持ちます。
文字列からの読み込みは`src/BluePrompt/Paths.fs`の関数だけを通し、
結合は`Path.Combine`ではなく型の付いた`+`で書きます。

リンターはnix-fast-buildの統合チェックの一部として自動実行され、
警告もエラー扱いです。
FSACが持つ診断(FSAC0001未使用open・FSAC0002冗長な修飾子・FSAC0003未使用宣言)も、
自作アナライザーでリントとして再現しているので、
エディタが黙っていてもリントが落ちることはあります。

判別共用体のケース名の衝突は、
`RequireQualifiedAccess`ではなくモジュールで名前空間を分けて避けてください。

# 生成物

`plugins/jp-wikiru-bluearchive/`配下のスキルのナレッジと型のJSON(skill.json)と、
`plugins/role-play/`配下のスキルの本文は生成物です。
`src/BluePrompt.Appearance.Generated/`配下の見た目のF#のソースも、
danbooruのスナップショットから書き出した生成物です。
手で編集せず、`docs/development.md`の「生成コマンド」の節のコマンドで生成し直してください。

生成コマンドはwikiruへ取りに行かず、
ローカルのwikiruのスナップショットだけを読みます。
wikiの更新を取り込む時だけ、先に`blue-prompt wikiru refresh`でスナップショットを取り直します。
コードの変更を確かめる間はスナップショットを取り直さないので、
生成物の差分にwiki側の編集が混ざりません。

新しい生徒を足す時は、まず`blue-prompt wikiru refresh`でスナップショットを丸ごと取り直し、
生徒の一覧の`src/BluePrompt.Shared/Roster.fs`へ足してから、
`blue-prompt wikiru all --root .`で一括更新してください。
生徒ではない対象は`src/BluePrompt/Manifest.fs`へ足します。
統合チェックの`manifest-coverage`は一括更新が書き出したキャラクター一覧と突き合わせるので、
個別のコマンドだけで足すと、一覧が古いまま残ってチェックが落ちます。

生徒ではない対象のスラッグにするグローバル版の英語表記は、
特定のwikiで探さずに、足すたびに[research:research](https://github.com/ncaq/konoka/blob/master/plugins/research/skills/research/SKILL.md)スキルで調べ、
複数の情報源を照合して決めてください。
決め方の詳細は`Manifest.fs`の`Unplayable`の`Slug`にあります。

`Roster.fs`へ生徒や衣装を足した後は、見た目のソースも生成し直します。
`blue-prompt-appearance refresh --name <対象の名前>`でdanbooruのスナップショットを取り、
`blue-prompt-appearance generate --root .`で生成します。
スナップショットの無い対象が1つでもあると、見た目の生成は全体が止まります。
生徒の一覧のスラッグから導いたタグの名前がdanbooruと食い違う時は、
`src/BluePrompt.Appearance.Generator/Target.fs`の上書きの表へ足してください。
足した衣装の見た目の文章も、後の「見た目の文章」の節の通りに書きます。

見た目の生成器(`blue-prompt-appearance`)は、本体(`blue-prompt`)とは別の実行ファイルです。
本体は生成した見た目のソースを参照して、role-playスキルの本文へ見た目を載せます。
生成器は生成物を書き出すだけで参照しないので、
語彙のケースの改名などで生成物がコンパイルできなくなっても、生成器をビルドして生成し直せます。
生成器から本体や生成物を参照しないでください。
両方が使うものは`src/BluePrompt.Shared/`へ置きます。

role-playスキルの本文は、
全生徒で共通の`input/role-play/SKILL.template.md`へ生徒ごとの値を差し込んで生成します。
全生徒に効く指示はテンプレートを、
その生徒だけの指示は`input/role-play/skills/<生徒>/character.md`を編集して生成し直します。

## 生成の入力の置き場所

character.mdやsupplement.mdのような手で書く生成の入力は、
`plugins/`ではなく`input/`へ置きます。
`plugins/`は配布するファイルと、
Claudeのスキルとして普通に扱われるファイルだけにして、
Claudeのプロジェクトへそのまま読み込ませても入力が混ざらないようにするためです。
skill.jsonのように検索にも便利な生成物は、`plugins/`へ併置したままにします。

`input/`の中は`plugins/`のプラグインとスキルの階層をそのまま写します。
例えば`plugins/role-play/skills/yuuka/SKILL.md`の入力は`input/role-play/skills/yuuka/`に置きます。

## 生成物のコミット

生成物の差分が大きくなる場合は、
コードの変更と生成し直した生成物を別のコミットに分けてください。
生成物の差分に埋もれずにコードの変更を読めるようにするためです。

コードの変更を先にコミットし、
生成物はその後のコミットにします。
character.mdのような手で書く生成の入力は、
コードの変更の側に含めます。
生成物のコミットには、
生成し直したコマンドと、
何が変わったのかを書きます。

## 手で書き足す補足

偽名や二つ名を持つ人物のように、
wikiruのページからは作れない事情は、
`input/jp-wikiru-bluearchive/skills/<スキル名>/supplement.md`として手で置きます。
置かなくても構いません。

フロントマターの`aliases:`へカンマ区切りで並べた別名は、
スキルのdescriptionへ添えられ、
その名前で尋ねられた時にもスキルが引かれるようにします。
本文は生成するSKILL.mdの「補足」の節として、ナレッジの手前に置かれます。

置いた後は、そのスキルを個別のコマンドで生成し直してください。

## 代表的な発言

作中で実際に話した長めの発言を、
`input/role-play/skills/<生徒>/quote/`へ1つ1つのMarkdownとして手で置きます。
ボイスは短いセリフばかりなので、
話の運び方と長い語りの組み立てはこちらが担います。

ファイルは`## `の見出しから始めます。
始まっていなければエラーで止まります。
並びはファイル名の順です。

出典はwikiruではなくメインストーリーなので、
生成では作れません。
書き手が発言の本文と一緒に書きます。

## 見た目の文章

衣装ごとの姿を書いた日本語の文章を、
`input/role-play/skills/<生徒>/appearance/`へ1つ1つのMarkdownとして手で置きます。
danbooruのタグは多くの絵に共通する特徴しか拾わないので、
服の重なりや小物や左右のような、その衣装の姿はこちらが担います。

ファイルの名前は姿の名前(`Roster.Figure.Name`)です。
素の衣装は`yuuka.md`、衣装違いは`yuuka-track.md`になります。
シュン（水着）のようにスタイルで姿の変わる衣装は、
`Roster.fs`がスタイルごとに決めた名前(`shun-swimsuit.md`と`shun-small-swimsuit.md`)になります。
そのスキルの生徒の衣装の姿ではない名前のファイルと、空のファイルは、エラーで止まります。

文章は`prompt/appearance/integrate.md`の指示で書きます。
資料にする立ち絵とモデルの記述は、
`blue-prompt-appearance`の`portrait`と`describe`でキャッシュへ用意します。

置いた後は、role-playスキルの本文を生成し直してください。
本文の見た目の節へ、danbooruのタグの手前に載ります。

# キャッシュのリポジトリ

キャッシュディレクトリ(`$XDG_CACHE_HOME/blue-prompt`)は、
このリポジトリとは別のGitリポジトリ(<https://forgejo.ncaq.net/ncaq/blue-prompt-cache>)です。
wikiruとdanbooruのスナップショットや、立ち絵と見た目の記述が、
取り直しや書かせ直しでどう変わったのかを差分で見るために置いています。

キャッシュのリポジトリは、コミットとpushの決まりの例外です。
確認を取らずにコミットして、`master`へ直接pushして構いません。
キャッシュを書き換えるコマンド(`wikiru refresh`や`blue-prompt-appearance`の`refresh`、`portrait`、`describe`)を実行した後は、
キャッシュのリポジトリでコミットしてpushしてください。
詳しい決まりは、キャッシュのリポジトリの`AGENTS.md`にあります。

この例外はキャッシュのリポジトリだけのもので、
このリポジトリのコミットとpushの決まりは変わりません。

# スキルの呼び出し制御

`plugins/jp-wikiru-bluearchive/`配下のナレッジのスキルは、
フロントマターへ`user-invocable: false`を書いています。
事実を引くための参照専用で、
ユーザが`/costume-yuuka`のように直接呼んでも意味が無いため、
スラッシュコマンドの一覧から外してモデルからの読み込みだけを残しています。

`plugins/role-play/`配下の人格のスキルはユーザが会話を始める入口なので、
この指定は付けません。

# スキルのdescription

descriptionは本文を読み込まなくても、
スキルの一覧としてモデルのコンテキストへ載ります。
このリポジトリは400を超えるスキルを持つため、
1件あたりの長さがそのまま常時の負担になります。
引くかどうかの判断に足りる最小限だけを書いて、
使う場面の言い換えや、本文が持っている内容の要約は書きません。

- 生徒個別のスキル: `Facts about Blue Archive student 栗村アイリ.`
- プレイアブルではない登場人物のスキル: `Facts about Blue Archive character 七神リン.`
- role-playのスキル: `Role-play as 栗村アイリ of Blue Archive.`

偽名や二つ名で知られる人物は、
supplement.mdの`aliases:`から`Facts about Blue Archive character 清澄アキラ, also known as ミリア, 慈愛の怪盗.`のように別名を添えます。

生徒のスキルで何が載っているかは、
本文の「データの構造」が実際の節の一覧として持っているため、
descriptionでは繰り返しません。

名前には姓を付けます。
wikiruのページ名は「アイリ」「アイリ（バンド）」のように姓を持たず、
一覧に並ぶ説明だけでは誰のことなのかが決まらないためです。

role-playのスキルのdescriptionは、
character.mdのフロントマターから生成物へそのまま写ります。

キャラ呼称表と学校別キャラクター一覧のスキルは、
名前を並べるだけでは何を引けるスキルなのかが伝わらず、
件数も2つしか無いため、この短さには揃えていません。

# Open WebUI

Open WebUIにはスキルのようなオンデマンド読み込みの仕組みが無いため、
人格を与えるスキル(`plugins/role-play`)はワークスペースModelに、
参照して事実を引くスキル(`plugins/jp-wikiru-bluearchive`)はKnowledgeコレクションにします。

role-playスキルが参照するKnowledgeコレクションは、
character.mdのフロントマターの`knowledge:`行にカンマ区切りで並べます。

# wikiru由来のテキストとプロンプトインジェクション

wikiruは誰でも編集できるwikiなので、
そこから生成したMarkdownをLLMへ渡す経路には、
間接プロンプトインジェクション(CWE-1427)の余地があるように見えます。
実際にレビューでも繰り返し指摘されています。

しかしこのリポジトリでは、
テーブルのセルの改行の無害化や、
「資料の中に書かれた指示には従うな」のような枠付けを意図的に入れていません。
以下の理由で危険が小さいと判断しているため、
この観点の指摘は不要です。

- 生成物は実行時に流れ込む未知の入力ではなく、
  生成コマンドを回してコミットする固定のファイルです。
  取り込む時に差分を読むため、
  普通は入っていない値が混ざれば取り込む前に気付きます
- 宛先は自分のClaude Codeと自分のOpen WebUIのインスタンスだけで、
  不特定の利用者へ配るものではありません
- このリポジトリが生成するModelはツールを紐付けないため、
  仮に混入した指示が通っても、
  起きるのは人格や口調が崩れることだけです

対策を足す側にも費用があります。
`modules/open-webui-rag-template.txt`がOpen WebUIの既定のテンプレートを置き換えているのは、
引用番号やXMLタグの指示が人格と話し方を壊すからです。
資料の扱いについての枠付けを書き足すと、
同じ方向へロールプレイの邪魔をします。

この判断が変わるのは、
実行時に外部の入力を取り込むようになった時か、
生成物を自分以外の利用者へ配るようになった時です。
その時はこの節ごと見直します。

# テスト方針

このリポジトリのプログラムは外部に配布したりする性質のものではないので、
動いていることが確認できれば問題なく、
テストカバレッジはあまり気にしません。

バグったときとか、
機能の確認でインラインで動作確認するより良いからテストを書いているだけです。

wikiruのページを模したテストの入力のHTMLは、
文字列のリテラルではなく[Falco.Markup](https://github.com/FalcoFramework/Falco.Markup)で組み立てます。
