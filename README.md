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

導入の手順はプラットフォームごとに`docs/install/`へ分けて書いてあります。

- [Claude Code](./docs/install/claude-code.md)
- [Claude.ai](./docs/install/claude-ai.md)(web版とモバイルアプリ)
- [OpenCode](./docs/install/opencode.md)
- [Muse](./docs/install/muse.md)
- [Open WebUI](./docs/install/open-webui.md)

Claude CodeとOpenCodeとMuseへの接続は、
[home-manager](./docs/install/home-manager.md)のモジュールでまとめて宣言することもできます。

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
