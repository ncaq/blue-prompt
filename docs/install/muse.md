# Muse

MetaのMuseのカスタムスキルとして使えるように、
全てのスキルをMuseの形式へ変換して書き出せます。

Museのカスタムスキルはプラグインの単位を持たないので、
スキルの名前は`blue_prompt_role_play_yuuka`のようにプラグイン名を前置したsnake_caseになります。
role-playの本文が参照するナレッジの名前も、この名前へ書き換えます。

ナレッジのスキルのtitleには`資料: `を前置し、
同じキャラのrole-playのスキルと検索の結果で見分けられるようにしています。
キャラ呼称表と学校別キャラクター一覧は、
日本語の問いかけでも検索に届くように日本語の機能語を入れたtitleにして、
毎回の会話の一覧へ載せます。

## コマンドで書き出す

```console
dotnet run --configuration Release --project src/BluePrompt -- muse skills --plugins plugins --output ~/workspace/custom-skills
```

書き出し先は同期します。
書き出さなかった`blue_prompt_`で始まるディレクトリは消すので、
改名や削除で無くなったスキルは残りません。
`blue_prompt_`で始まらない他のカスタムスキルには触れません。

入力はコミット済みの`plugins/`だけなので、
wikiruやdanbooruのスナップショットの無い環境でも実行できます。

## Nixで作る

Nixを使える環境では、
同じ変換をした一式を以下で作れます。

```console
nix build .#muse-skills
```

## home-manager

[home-manager](./home-manager.md)のモジュールで、
`blue-prompt.muse.enable`を有効にすると、
変換したスキル一式を1つのリンクで`~/workspace/custom-skills/blue-prompt/`へまとめて置きます。
Museのカスタムスキルの検索は1段深い配置も拾います。
