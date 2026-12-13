# role-play

ゲーム『ブルーアーカイブ』のキャラクターとして振る舞わせるスキル集です。

このスキル集が生まれた経緯と導入方法は、
リポジトリルートの[README.md](../../README.md)に書いてあります。

## 収録スキル

実装済みの生徒を、衣装違いをまとめて1人につき1つのスキルとして収録しています。
一覧は[skills](./skills)のディレクトリと、
`src/BluePrompt.Shared/Roster.fs`の`students`がそのまま持っているので、ここには並べません。

| スキルの例 | キャラクター | 所属                                      |
| ---------- | ------------ | ----------------------------------------- |
| `yuuka`    | 早瀬ユウカ   | ミレニアムサイエンススクール セミナー     |
| `kotori`   | 豊見コトリ   | ミレニアムサイエンススクール エンジニア部 |
| `seia`     | 百合園セイア | トリニティ総合学園 ティーパーティー       |

スキル名は名字を含めない名前のみにしています。
作中で生徒が名字で呼ばれることはほとんどなく、
名字を思い出せなくてもスキルを呼び出せるようにするためです。

## 衣装ごとの参照データ

どのスキルの本文にも、
衣装(実装)ごとのプロフィールとゲーム内ボイス一覧と小ネタの節があります。
中身は
[ブルーアーカイブ(ブルアカ)攻略有志Wiki](https://bluearchive.wikiru.jp/)
の生徒個別ページを読んだ型から作ります。
型はjp-wikiru-bluearchiveプラグインの生徒個別スキルが、
SKILL.mdと一緒にskill.jsonとして書き出しています。
role-playスキルの本文はそのJSONを読み戻して組み立てるので、
衣装の中身をMarkdownの文字列から読み直すことはありません。

wikiruの内容を取り込み直す時は、
リポジトリルートで以下のコマンドを実行してください。
`wikiru refresh`でwikiruのページのスナップショットを取り直し、
`wikiru all`で`src/BluePrompt/Manifest.fs`に書いた生成物と、
`src/BluePrompt.Shared/Roster.fs`の生徒の一覧から導いた生成物を、
全てまとめて更新して、
続けてrole-playスキルの本文も生成し直します。
生成のコマンドはスナップショットだけを読むので、
`wikiru refresh`を省くとwikiの更新は取り込まれません。
`blue-prompt`はdevShellが置くコマンドで、
手元のソースをReleaseでビルドして起動します。

```console
blue-prompt wikiru refresh
blue-prompt wikiru all --root .
```

## 本文の生成

どのスキルのSKILL.mdも自動生成ファイルです。
本文の骨格はリポジトリの`input/role-play/SKILL.template.md`が持っていて、
全ての生徒が同じものを使います。
生徒ごとに違うのは差し込む値だけです。

生成したSKILL.mdはClaude Codeのスキルになり、
Open WebUIのModelのシステムプロンプトにもそのままなります。
ナレッジはClaude Codeではスキルとして読み込み、
Open WebUIでは紐付けから自動で渡されますが、
本文を分けると生成の経路まで二重になるため、
テンプレートにはどちらの経路でも成り立つ言い回しだけを書きます。

- `{{caller}}`: 演じる生徒の呼び名。生成コマンドの引数がそのまま入ります
- `{{character}}`: `input/role-play/skills/<生徒>/character.md`の本文。
  その生徒をどう位置付けるかを手で書く唯一の場所で、
  演じ方の補正のような生徒固有の指示もここへ足します
- `{{playing}}`: 全生徒に共通する演じ方の指示。
  会話相手のプレイヤーが先生であることと、口調をボイスの書き起こしから読み取ることを伝えます
- `{{appellation}}`: jp-wikiru-bluearchiveプラグインのappellationスキルに同梱の生成済みreference.jsonから抜き出した呼称表。
  誰をどう呼ぶかは没入感を大きく左右するため、別ファイルへ分けずスキル本体へ直接埋め込みます
- `{{costumes}}`: 衣装ごとの参照データ。
  生徒個別スキルの型から、基本情報のプロフィールと紹介文とボイスと小ネタだけを残したものです。
  出典のwikiruのページ名を見出しにした節へ入ります。
  中身の見出しは基本情報から始まる二段目なので、
  一段目の衣装の見出しを立てた下へ収めると階層が揃います。
  衣装はそれぞれ別のページなので脚注を1から数えますが、
  全ての衣装を1つの記事の木へ繋ぐ時に通し番号へ振り直すので、
  脚注のラベルは本文の中で重なりません
- `{{quotes}}`: `input/role-play/skills/<生徒>/quote/`に置いた代表的な発言。
  他の穴が節の中身だけを受け取るのに対して、これだけは見出しごと差し込まれます。
  発言を用意していない生徒では見出しだけが残らないように、0件なら節ごと消えるためです
- `{{knowledgeSkills}}`: character.mdのフロントマターのknowledge:から`appellation`を除いた、
  この生徒のナレッジのスキル名の一覧。
  フロントマターと本文へ同じ一覧を二度書くと衣装が増えた時に食い違うため、
  本文の側は書かれた一覧から組み立てます

テンプレートはここに挙げた穴を全て使う必要があります。
どれかを書き忘れると、
差し込むはずの内容が黙って落ちないようにエラーで止まります。

生成物のフロントマターはcharacter.mdのものをそのまま写します。
解釈して組み直すと、
このリポジトリが読まない項目を書き足した時に黙って落ちるためです。

プロフィールや口調を手で書き下すことはしません。
プロフィールは衣装ごとの参照データが本文へ入るため、
どちらの経路でも重複するだけだからです。
口調の要約も置きません。
要約は書き手が目を引かれた特徴だけを強めてしまい、
ボイスの書き起こしが持っている語彙と言い回しの幅を潰すためです。

衣装ごとの参照データを別ファイルにせず本文へ入れているのは、
演じ始める前に全ての衣装へ目を通させる前提だからです。
別ファイルとして開かせても読ませる量は変わらず、
開くかどうかの判断とファイルを開く往復だけが増えます。
Open WebUIのModelにはそもそも別ファイルを開く手段がありません。

全生徒に効く指示を変えたい時はテンプレートを、
その生徒だけの指示を変えたい時はcharacter.mdを編集して、
以下のコマンドで生成し直してください。
SKILL.mdはファイル名が決まっているため、
渡すのはテンプレートのディレクトリと、その生徒の入力のディレクトリと、出力先のディレクトリです。
SKILL.mdを直接編集してはいけません。
wikiruへはアクセスしません。
呼称表や衣装の中身そのものを更新したい時は、
先に`wikiru appellation`や`wikiru student-skill`で再生成してください。
衣装は`--costume`へ並べた順に本文へ載ります。

```console
blue-prompt roleplay skill --character 'ユウカ' \
  --template input/role-play \
  --input input/role-play/skills/yuuka \
  --appellation plugins/jp-wikiru-bluearchive/skills/appellation/reference.json \
  --costume plugins/jp-wikiru-bluearchive/skills/costume-yuuka/skill.json \
  --costume plugins/jp-wikiru-bluearchive/skills/costume-yuuka-pajama/skill.json \
  --costume plugins/jp-wikiru-bluearchive/skills/costume-yuuka-track/skill.json \
  --output plugins/role-play/skills/yuuka
```

テンプレートを直した時のように全生徒分をまとめて生成し直す時は、
`src/BluePrompt.Shared/Roster.fs`に書いた生徒を全て書き出して`nix fmt`を1回で掛ける以下を使います。
統合チェックの`roleplay-generated`もこれを実行して生成物の鮮度を確かめます。

```console
blue-prompt roleplay all --root .
```

新しい生徒を足す時は、
`input/role-play/skills/<生徒>/character.md`を書いた上で`src/BluePrompt.Shared/Roster.fs`の`students`へその生徒の行を足してください。
衣装違いが増えた時は、その生徒の行の衣装の並びへ足します。
生徒個別スキルの`StudentSkill`と、
role-playスキルの`rolePlaySkills`は、どちらもこの行から導かれます。
role-playスキルの衣装は、同じ生徒の全ての衣装の生徒個別スキルが書いたskill.jsonです。
衣装ごとの節の基本情報の直後には、danbooruのタグから生成した見た目(`src/BluePrompt.Appearance.Generated/`)も載ります。
生徒や衣装を足した後は、`blue-prompt-appearance`で見た目も生成してから本文を生成し直してください。

行を足し忘れると統合チェックの`roleplay-generated`が、
生成し直されない生成物の差分として止まります。

## 代表的な発言

作中でその生徒が実際に話した長めの発言を、
`input/role-play/skills/<生徒>/quote/`へ1つ1つのMarkdownとして手で置きます。
`seia`スキルのエデン条約についての説明がこれにあたります。

衣装ごとの参照データが持っているボイスは短いセリフばかりなので、
話の運び方や長い語りの組み立ては読み取れません。
そこだけをこのファイルが担います。

ファイルは`## `の見出しから始めてください。
本文では1つの節へ並べて差し込まれるため、
見出しが無いと発言と発言の切れ目が消えます。
始まっていない場合はエラーで止まります。
並びはファイル名の順なので、順序は名前で決められます。

出典はwikiruではなくメインストーリーなので生成では作れません。
書き手が発言の本文と一緒に書きます。

発言を用意していない生徒も居るので、
quote/が無ければ0件として扱い、
本文からは節ごと消えます。

## 生成の入力の置き場所

生成の入力であるcharacter.mdとquote/とappearance/とテンプレートは、
このディレクトリではなくリポジトリの`input/role-play/`に置いています。
このディレクトリをClaudeのプロジェクトへそのまま読み込ませても、
スキルとして読ませる意味の無い入力が混ざらないようにするためです。
`input/`の中はこのディレクトリの階層をそのまま写しています。

新しく手で書く入力を増やす時も、このディレクトリではなく`input/`へ置いてください。

生徒個別スキルの横に置いたskill.jsonは、
role-playスキルの本文を組み立てる入力ですが、
検索にも便利なので`plugins/`へ併置したままにしています。
Nixで組み立てるOpenCodeのスキルとhome-manager経由のClaude Codeのプラグインと配布ZIPからは、
リポジトリルートのflake.nixの`nonSkillNames`で除いています。
マーケットプレイスはプラグインのディレクトリをそのまま配るため、
その経路では一緒に配られます。
`nonSkillNames`へ足すのは、このように`plugins/`へ併置する生成物だけです。

## 注意

スタイルはチャット全体に常時適用されるものでしたが、
スキルはClaudeが必要と判断した時に読み込まれるものです。
そのため各スキルには人格を維持するための指示を含めていますが、
スタイルと完全に同じ挙動になるわけではありません。
