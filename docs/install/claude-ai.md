# Claude.ai

## web版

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
web版で[マーケットプレイスからプラグインを追加](#マーケットプレイスから導入する)しておけば、
モバイルアプリからでも使えることを確認しています。

ただしアプリ側にはスキルを選ぶ画面が見当たらないため、
会話の最初に「ユウカのスキルを使って」のように、
使いたいスキルを明示的に指定してください。
