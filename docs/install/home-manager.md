# home-manager

`homeModules.default`をimportすると、
プラグインとスキル一式を[Claude Code](./claude-code.md)や[OpenCode](./opencode.md)や[Muse](./muse.md)へ接続できます。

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

使わない接続先のオプションは書かなくて構いません。
それぞれのオプションが何をするのかは、接続先ごとの文書に書いてあります。

- `blue-prompt.claude-code.enable`: [Claude Code](./claude-code.md#home-manager)
- `blue-prompt.opencode.enable`: [OpenCode](./opencode.md#home-manager)
- `blue-prompt.muse.enable`: [Muse](./muse.md#home-manager)

`programs.claude-code`や`programs.opencode`自体の有効化や設定は、
通常通りhome-manager側で行ってください。
有効化されていない場合はassertionでエラーになります。
