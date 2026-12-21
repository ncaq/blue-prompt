# OpenCode

## home-manager

[home-manager](./home-manager.md)のモジュールで、
`blue-prompt.opencode.enable`を有効にすると、
各プラグインのスキルをフラットに展開して`~/.config/opencode/skills/blue-prompt/`へまとめて置きます。

OpenCodeはプラグインの単位を持たず、
素のスキル名のままでは他のマーケットプレイスのスキル名と衝突しうるため、
どのスキルも`role-play-himari`や`jp-wikiru-bluearchive-costume-himari`のように、
プラグイン名をprefixにした名前になります。

スキルを`programs.opencode.skills`へ1つずつ登録すると数百のスキルの分だけ評価が重くなるため、
このオプションは使わずディレクトリを1つリンクします。
`programs.opencode.skills`へ属性セットで登録した他のスキルとは併用でき、
名前が重なった時はassertionでエラーになります。
