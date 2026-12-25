{
  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-26.11";
    flake-parts.url = "github:hercules-ci/flake-parts";
    treefmt-nix = {
      url = "github:numtide/treefmt-nix";
      inputs.nixpkgs.follows = "nixpkgs";
    };
    # home-managerモジュールの検証にのみ使用する。
    home-manager = {
      url = "github:nix-community/home-manager/release-26.11";
      inputs.nixpkgs.follows = "nixpkgs";
    };
  };

  outputs =
    inputs@{
      nixpkgs,
      flake-parts,
      treefmt-nix,
      ...
    }:
    let
      inherit (nixpkgs) lib;

      dirNamesIn =
        path: lib.attrNames (lib.filterAttrs (_name: type: type == "directory") (builtins.readDir path));

      pluginDirOf = pluginName: ./plugins + "/${pluginName}";

      # plugins/配下の実ディレクトリからプラグイン一覧を導出する。
      # プラグインやスキルを追加してもここに一覧を追記する必要がなく、
      # 配布物やhome-managerモジュールからの漏れも起きない。
      # system非依存なのでmkFlakeの外で導出し、
      # perSystemとhome-managerモジュールが同じ一覧を共有する。
      pluginNames = dirNamesIn ./plugins;

      # 各プラグインのskills/配下をプラグイン名とスキル名の組で列挙する。
      skills = lib.concatMap (
        pluginName:
        let
          skillsDir = pluginDirOf pluginName + "/skills";
        in
        map (skillName: { inherit pluginName skillName; }) (
          lib.optionals (builtins.pathExists skillsDir) (dirNamesIn skillsDir)
        )
      ) pluginNames;

      # input/にcharacter.mdを持つrole-playスキルは、本文をテンプレートから生成している。
      # 手で貼り付けたデータのままのスキルはcharacter.mdを持たないので対象から外れる。
      # 生成コマンドへ渡す呼び名や出力先はblue-promptのマニフェスト(src/BluePrompt/Manifest.fs)が持ち、
      # ここでは生成し直す前に消す生成物の場所を知るためだけに使う。
      templatedSkillNames = lib.filter (
        skillName: builtins.pathExists (./input/role-play/skills + "/${skillName}/character.md")
      ) (map (skill: skill.skillName) (lib.filter (skill: skill.pluginName == "role-play") skills));

      # plugins/にはあるが、Nixで組み立てる配布物からは除くファイルの名前。
      # skill.jsonは生徒個別スキルの横へ置いた、role-playスキルの本文を組み立てるための入力で、
      # Claude CodeやOpenCodeのスキルとして読ませる意味が無い。
      # 検索には便利なので、
      # Claude CodeとClaude.aiのweb版のマーケットプレイスが配るplugins/には併置したままにしている。
      # character-list.jsonはマニフェストの漏れの確認だけが読む、キャラクター一覧のページ名の生成物で、
      # 本文からもリンクしないので、同じくスキルとして読ませる意味が無い。
      #
      # 手で書く生成の入力(character.mdやSKILL.template.mdなど)は、
      # Claudeのプロジェクトへplugins/を読み込ませても混ざらないように、
      # plugins/ではなくinput/に置いているので、ここで除く必要は無い。
      #
      # F#側で同じ名前を持つのはsrc/BluePrompt.Shared/SkillFile.fsとsrc/BluePrompt/Manifest.fsで、
      # Nixへ定数を渡す手段が無いので重複は仕組み上残る。
      # どちらかの名前を変える時はもう片方も直す。
      nonSkillNames = [
        "skill.json"
        "character-list.json"
      ];

      # 配布しないファイルを除いたディレクトリ。
      # ビルドを挟まず評価時のコピーだけで済ませるため、
      # プラグインをそのまま渡していた時と同じくsystemに依存せず扱える。
      distributable =
        name: path:
        builtins.path {
          inherit name path;
          filter = entry: _type: !(lib.elem (baseNameOf entry) nonSkillNames);
        };

      # プラグインごとの、Open WebUIでの登録先。
      #
      # Open WebUIのModelは会話の入口を選ぶだけで、
      # Claude Codeのスキルのように会話の途中で他のModelを読み込むことはできない。
      # そのため人格を与えるスキルはModelにする意味があるが、
      # 参照して事実を引くだけのスキルはModelにしても選ばれず読まれない。
      # 後者はKnowledgeコレクションとして登録して、
      # 人格側のModelから紐付けたりチャットで`#`を打って引いたりできるようにする。
      openWebuiKinds = {
        role-play = "model";
        jp-wikiru-bluearchive = "knowledge";
      };

      # 分類の追記漏れで、追加したプラグインが黙ってどちらにも登録されない状態を防ぐ。
      openWebuiSkillsOf =
        kind:
        assert lib.assertMsg (lib.sort lib.lessThan (lib.attrNames openWebuiKinds) == pluginNames) ''
          openWebuiKindsのプラグイン一覧がplugins/のディレクトリ一覧と一致しません。
          openWebuiKinds: ${toString (lib.attrNames openWebuiKinds)}
          plugins/: ${toString pluginNames}'';
        lib.filter (skill: openWebuiKinds.${skill.pluginName} == kind) skills;

      # プラグイン名からプラグインディレクトリへの辞書。
      pluginPaths = lib.genAttrs pluginNames (
        pluginName: distributable pluginName (pluginDirOf pluginName)
      );

      # OpenCodeのフラットな名前空間へ展開する時のスキル名。
      #
      # OpenCodeはプラグインの単位を持たないためスキルをフラットに展開する必要があり、
      # 素のスキル名のままでは他のマーケットプレイスのスキルと衝突しうる。
      # 実際にkonokaのhaskell-tasuke:himariとrole-play:himariが衝突して、
      # home-managerの評価が失敗した。
      # ref https://github.com/ncaq/blue-prompt/issues/179
      # 被りにくそうな名前でも衝突しないとは言い切れないので、
      # プラグインごとに有無を決めずに、全てのスキルへプラグイン名をprefixとして付ける。
      #
      # role-playのスキルの本文とcharacter.mdの`knowledge:`は、
      # jp-wikiru-bluearchiveのスキルを`costume-yuuka`のような素の名前で参照している。
      # Claude Codeでも`jp-wikiru-bluearchive:costume-yuuka`のように前置された名前で並ぶので、
      # 素の名前での参照は前置された名前と結び付ける前提で書いてあり、
      # OpenCodeの展開名でも同じように引ける。
      # 素の名前はOpen WebUIのKnowledgeのコレクション名でもあるため、本文の側は書き換えない。
      #
      # この辞書が担うのは展開名のキーの供給までで、
      # 値のスキルディレクトリのSKILL.mdは素のスキル名のまま。
      # OpenCodeはディレクトリ名ではなくSKILL.mdのフロントマターのnameでスキルを登録するため、
      # 登録名の書き換えはmodules/home-manager.nixが接続時に行う。
      #
      # `a-b`と`c`の組と`a`と`b-c`の組のように、
      # 別のプラグイン名とスキル名の組が同じ名前を生む余地は残るため、
      # 片方が黙って消えないように衝突を評価時に検出する。
      flatSkillNameOf =
        { pluginName, skillName }:
        let
          flatName = "${pluginName}-${skillName}";
        in
        # OpenCodeのスキル名の制約(小文字英数をハイフンで繋ぐ)に収まることを表明する。
        # home-managerモジュールが展開名をシェルとsedのスクリプトへそのまま埋め込むため、
        # メタ文字が混ざらないことの前提もこのassertが担う。
        assert lib.assertMsg (
          builtins.match "[a-z0-9]+(-[a-z0-9]+)*" flatName != null
        ) "OpenCodeのスキル名に使えない名前です: ${flatName}";
        flatName;
      skillPaths =
        let
          skillOwners = lib.mapAttrs (_flatName: map (skill: skill.pluginName)) (
            lib.groupBy flatSkillNameOf skills
          );
          skillNameConflicts = lib.filterAttrs (_flatName: owners: 1 < lib.length owners) skillOwners;
        in
        assert lib.assertMsg (
          skillNameConflicts == { }
        ) "blue-promptのプラグイン間でフラットなスキル名が衝突しています: ${builtins.toJSON skillNameConflicts}";
        lib.listToAttrs (
          map (
            skill:
            lib.nameValuePair (flatSkillNameOf skill) (
              distributable skill.skillName (pluginDirOf skill.pluginName + "/skills/${skill.skillName}")
            )
          ) skills
        );

      systems = [ "x86_64-linux" ];

      # モジュールがsystemからこのflakeのpackagesを引く関数。
      # `systems`に無いsystemの構成で有効にすると、
      # 素の属性の参照では`attribute 'aarch64-linux' missing`のような原因の分かりにくい評価エラーになるため、
      # 提供していないことが分かるエラーにする。
      packagesFor =
        system:
        inputs.self.packages.${system}
          or (throw "blue-promptのパッケージは${system}向けに提供していません。対応しているsystem: ${toString systems}");
    in
    flake-parts.lib.mkFlake { inherit inputs; } {
      imports = [
        treefmt-nix.flakeModule
      ];

      inherit systems;

      flake = {
        # プラグインとスキル一式をClaude CodeやOpenCodeやMuseへ接続するhome-managerモジュール。
        # Muse向けのスキル一式は生成コマンドの出力でsystemに依存するため、
        # モジュール側でsystemに応じて解決する。
        # 中身はテキストだけなので、
        # 構成のホストではなくbuildPackages側のsystemから引く。
        homeModules.default = import ./modules/home-manager.nix {
          plugins = pluginPaths;
          skills = skillPaths;
          inherit packagesFor;
        };

        # スキルから生成したOpen WebUIのワークスペースModelとKnowledgeを、
        # 対象インスタンスへ宣言的に同期するNixOSモジュール。
        # 同期コマンドと生成物はsystemに依存するため、
        # モジュール側でホストのsystemに応じて解決する。
        nixosModules.default = import ./modules/nixos.nix {
          inherit packagesFor;
        };
      };

      perSystem =
        {
          config,
          lib,
          pkgs,
          ...
        }:
        let
          # marketplace.jsonの`metadata.version`はリポジトリ全体の配布バージョンとして扱う。
          # プラグイン個別のバージョンはそれぞれのplugin.jsonが持つ。
          # この配布物は全プラグインのスキルをまとめたものなので前者を名前に使う。
          marketplace = lib.importJSON ./.claude-plugin/marketplace.json;

          # F#アナライザーのCLIツール。
          # nixpkgsに存在しないためNuGetから直接パッケージ化する。
          # MSBuildのAnalyzeFSharpProjectターゲットは`dotnet fsharp-analyzers`を起動し、
          # それはdotnet CLIのツール解決でPATH上の`dotnet-fsharp-analyzers`に解決されるため、
          # そのコマンド名の別名も一緒に置く。
          #
          # CLIはBluePrompt.Analyzersが参照するFSharp.Analyzers.SDKと同じ版である必要があるため、
          # 版はdeps.jsonに記録されたSDKの版から導いて二重管理を避ける。
          # ツールのパッケージはfetch-depsの対象にならないので、
          # hashはupdate-depsがfsharp-analyzers.jsonへ書き出したものを使う。
          # SDKだけが上がってhashが古いまま残った時は、
          # 分かりにくいhashの不一致ではなく評価時にここで止める。
          fsharp-analyzers =
            let
              sdk = lib.findFirst (
                dep: dep.pname == "FSharp.Analyzers.SDK"
              ) (throw "deps.jsonにFSharp.Analyzers.SDKがありません。") (lib.importJSON ./deps.json);
              cli = lib.importJSON ./fsharp-analyzers.json;
            in
            assert lib.assertMsg (cli.version == sdk.version) ''
              fsharp-analyzers.jsonの版がdeps.jsonのFSharp.Analyzers.SDKの版と一致しません。
              `nix run .#update-deps`で再生成してください。
              fsharp-analyzers.json: ${cli.version}
              deps.json: ${sdk.version}'';
            pkgs.buildDotnetGlobalTool {
              pname = "fsharp-analyzers";
              inherit (cli) version;
              nugetHash = cli.hash;
              dotnet-sdk = pkgs.dotnet-sdk_10;
              dotnet-runtime = pkgs.dotnet-sdk_10;
              # binのラッパーはfixupフェーズのdotnetFixupHookが作るため、
              # 別名のリンクはその後に張る。
              postFixup = ''
                ln -s $out/bin/fsharp-analyzers $out/bin/dotnet-fsharp-analyzers
              '';
            };

          # Agent Skillsのリンター。
          # nixpkgsに存在しないためソースからパッケージ化する。
          #
          # 版はrenovate.jsonのcustomManagersがGitHubのリリースを見て上げる。
          # Renovateが書き換えるのはversionだけなので、
          # 2つのhashはupdate-depsがその版のものへ揃える。
          # 版だけを上げてhashを古いまま残すと、
          # 古いソースがストアやキャッシュに残っている環境では、
          # hashの不一致にならずに古い版が新しい版の名前でビルドされてしまう。
          agnix = pkgs.rustPlatform.buildRustPackage (finalAttrs: {
            pname = "agnix";
            version = "0.66.2";
            src = pkgs.fetchFromGitHub {
              owner = "agent-sh";
              repo = "agnix";
              tag = "v${finalAttrs.version}";
              hash = "sha256-RQ8R8KeSduwkt/GhjsNaPLxe9Kv6LOaierbl0xLuYew=";
            };
            cargoHash = "sha256-n51QOdoV1/sjrZpN45NHX3P2Aao2SkM2ORMzZpRH9kQ=";
            # ワークスペースにはLSPやMCPのサーバもあるが、使うのはCLIだけ。
            cargoBuildFlags = [ "--package=agnix-cli" ];
            # 上流のテストは一時的なGitリポジトリやHOMEを前提にしたものを含み、
            # サンドボックスで通すための調整を版ごとに追い続けることになる。
            # リンターとして動くことは、このリポジトリのスキルへ掛けるskills-lintが確かめる。
            doCheck = false;
            meta = {
              description = "Linter for AI agent configurations such as Agent Skills";
              homepage = "https://github.com/agent-sh/agnix";
              license = with lib.licenses; [
                asl20
                mit
              ];
              mainProgram = "agnix";
            };
          });

          blue-prompt = pkgs.buildDotnetModule {
            pname = "blue-prompt";
            # 外部に配布しないプログラムなのでバージョン番号に意味が無い。
            # 配布物の版はmarketplace.jsonの`metadata.version`が別に持ち、こちらとは方針が違う。
            version = "0.0.0";
            # plugins/とinput/配下のMarkdown変更でF#の再ビルドが走らないようにソースを限定する。
            src = lib.fileset.toSource {
              root = ./.;
              fileset = lib.fileset.unions [
                # アナライザーの参照はDirectory.Build.propsで全プロジェクトへ注入しているため、
                # restoreの整合性のためにソースへ含める。
                ./Directory.Build.props
                ./Directory.Build.targets
                # リント対象のプロジェクトをglobで集約する単一エントリポイント。
                ./lint.proj
                ./src
                # test/にはNixOSテストのNix式も置いている。
                # そちらの変更でF#の再ビルドが走らないように、F#のテストのプロジェクトだけを含める。
                ./test/BluePrompt.Test
              ];
            };
            # BluePrompt.Analyzersはリント専用の自作アナライザーで配布物ではないが、
            # NuGet依存をdeps.jsonへ含めてサンドボックス内でビルドできるようにするため、
            # projectFileの一覧に含める。
            # BluePrompt.Appearance.Generatorは見た目の生成器で、開発時にだけ使うので配布物ではないが、
            # 本体からは参照されないため、統合チェックでビルドとリントを確かめるために含める。
            projectFile = [
              "src/BluePrompt/BluePrompt.fsproj"
              "src/BluePrompt.Analyzers/BluePrompt.Analyzers.fsproj"
              "src/BluePrompt.Appearance.Generator/BluePrompt.Appearance.Generator.fsproj"
            ];
            testProjectFile = "test/BluePrompt.Test/BluePrompt.Test.fsproj";
            nugetDeps = ./deps.json;
            dotnet-sdk = pkgs.dotnet-sdk_10;
            dotnet-runtime = pkgs.dotnetCorePackages.runtime_10_0;
            doCheck = true;
            nativeCheckInputs = [ fsharp-analyzers ];
            # F#アナライザーによるリントもテストに続けて実行する。
            # nix-fast-buildの統合チェックにリンターを含めるため。
            # アナライザーの違反はDirectory.Build.targetsが渡す`--treat-as-error "*"`が重大度を問わず失敗にする。
            # -warnaserrorは自作アナライザーのビルドのようなMSBuild自身の警告を失敗へ昇格する。
            # Configurationにはビルドと同じ構成(既定はRelease)を指定し、
            # Directory.Build.targetsがCLIのconfigurationフラグへ引き渡すことで、
            # 解析対象を実際に配布・テストされる構成へ揃える。
            # buildPhaseの出力はRuntimeIdentifier付きの別パスへ出るため再利用はされず、
            # 自作アナライザーのRID無しビルドが1回走る。
            # 並列数はnixpkgsのdotnetフック群と同じくNixが割り当てたコア数へ揃えて、
            # 複数derivationの並行ビルド時のCPUの過剰割り当てを避ける。
            # 復元はconfigurePhaseがRuntimeIdentifier付きで済ませているため、
            # リントの入口の復元は飛ばしてinstallPhaseが使う結果を上書きしないようにする。
            postCheck = ''
              dotnet msbuild lint.proj /t:AnalyzeFSharpProject -warnaserror \
                -maxcpucount:"$NIX_BUILD_CORES" -p:Configuration="$dotnetBuildType" \
                -p:BluePromptLintRestore=false
            '';
            executables = [ "BluePrompt" ];
            meta.mainProgram = "BluePrompt";
          };

          # NuGet依存のロックファイルの再生成と整形を一回の実行で済ませる。
          # FSharp.Coreの固定版とF#アナライザーのCLIのhashのように、
          # SDKの版から決まるのにRenovateが追従しないものもここで揃える。
          # agnixのhashも、版から決まるのにRenovateが追従しないものとして同じくここで揃える。
          # コミットは他の変更とコミット単位を揃えたいため行わない。
          # fetch-depsはネットワークを使うためNixサンドボックス外で実行する必要があり、
          # nix runで起動するスクリプトとして提供する。
          update-deps = pkgs.writeShellApplication {
            name = "update-deps";
            runtimeInputs = [
              pkgs.curl
              pkgs.git
              pkgs.gnused
              pkgs.jq
              pkgs.nix
              pkgs.nix-update
              pkgs.xmlstarlet
            ];
            text = ''
              cd "$(git rev-parse --show-toplevel)"
              # FSharp.CoreはFSharp.Analyzers.SDKが完全一致で要求する版へ固定する必要があり、
              # 食い違っていると復元自体が失敗するため、fetch-depsより先に揃える。
              # RenovateはSDKしか上げないので、SDKのnuspecから要求する版を読み取る。
              sdk_version=$(
                xmlstarlet select --template \
                  --value-of '//PackageReference[@Include="FSharp.Analyzers.SDK"]/@Version' \
                  src/BluePrompt.Analyzers/BluePrompt.Analyzers.fsproj
              )
              fsharp_core_version=$(
                curl --fail --silent --show-error --location \
                  "https://api.nuget.org/v3-flatcontainer/fsharp.analyzers.sdk/$sdk_version/fsharp.analyzers.sdk.nuspec" |
                  xmlstarlet select -N nuspec=http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd \
                    --template --match '//nuspec:dependency[@id="FSharp.Core"]' --value-of @version --nl |
                  sort --unique |
                  tr --delete '[]'
              )
              if [[ ! $fsharp_core_version =~ ^[0-9.]+$ ]]; then
                echo "FSharp.Analyzers.SDK $sdk_version が要求するFSharp.Coreの版を1つに決められません: $fsharp_core_version" >&2
                exit 1
              fi
              sed --in-place \
                "s|<FSharpCoreVersion>[^<]*</FSharpCoreVersion>|<FSharpCoreVersion>$fsharp_core_version</FSharpCoreVersion>|" \
                Directory.Build.props
              # fetch-depsは評価時点のソースを復元するため、
              # 上で書き換えた内容を反映させるにはここで評価し直す必要がある。
              "$(nix build --no-link --print-out-paths .#blue-prompt.fetch-deps)" deps.json
              # CLIツールのパッケージはfetch-depsの対象にならないため、
              # SDKと同じ版のhashを別に取得してflake.nixが読むファイルへ書き出す。
              version=$(jq --raw-output '.[] | select(.pname == "FSharp.Analyzers.SDK") | .version' deps.json)
              hash=$(
                nix store prefetch-file --json --hash-type sha256 \
                  "https://www.nuget.org/api/v2/package/fsharp-analyzers/$version" |
                  jq --raw-output .hash
              )
              jq --null-input --arg version "$version" --arg hash "$hash" \
                '{ version: $version, hash: $hash }' >fsharp-analyzers.json
              # 生成されたJSONをリポジトリのフォーマット規約(prettier)に揃える。
              nix fmt deps.json fsharp-analyzers.json
              # agnixのソースとCargoの依存のhashを、flake.nixに書かれた版のものへ書き換える。
              # 版はRenovateか人が既に上げているので、nix-updateには版を探させない。
              # nix-updateはhashを空にして取得し直すため、
              # 古いhashのソースがストアに残っていても、それを新しい版のものとして受け入れない。
              nix-update --flake --version=skip agnix
            '';
          };

          marketplacePluginNames = lib.sort lib.lessThan (map (plugin: plugin.name) marketplace.plugins);

          # Claude.aiのweb版はスキルをZIPファイルでアップロードする形式のため、
          # そのままアップロードできるファイルをスキルごとに生成する。
          # Claude Codeはリポジトリのディレクトリをそのまま読めるので変換は必要ない。
          claude-ai-skill =
            # plugins/のディレクトリ一覧とmarketplace.jsonの登録内容の齟齬を評価時に検出する。
            # 追記漏れの際にどちらに何が足りないかがその場で分かるように、
            # 失敗メッセージには実際の両方の一覧を埋め込む。
            assert lib.assertMsg (marketplacePluginNames == pluginNames) ''
              marketplace.jsonのプラグイン一覧がplugins/のディレクトリ一覧と一致しません。
              marketplace.json: ${toString marketplacePluginNames}
              plugins/: ${toString pluginNames}'';
            pkgs.runCommand "claude-ai-skill-${marketplace.metadata.version}"
              {
                nativeBuildInputs = [
                  pkgs.unzip
                  pkgs.zip
                ];
              }
              ''
                mkdir -p $out
                ${lib.concatMapStrings (
                  skill@{ pluginName, skillName }:
                  # プラグインを跨いでスキル名が重複しても衝突しないように、
                  # 作業ディレクトリと出力ファイルの名前をプラグイン名で名前空間に分ける。
                  # Claude Codeもプラグイン配下のスキルを`plugin:skill`の形で参照するため、
                  # プラグイン名を冠する命名はその慣習にも沿う。
                  # OpenCodeの展開名(flatSkillNameOf)とは結果が同じだが、
                  # 片方の命名を変えた時にもう片方が巻き込まれないように、ここで独立に組み立てる。
                  # ZIP内のルートディレクトリはスキルの`name`と一致させる必要があるため、
                  # そちらはスキル名のままにする。
                  let
                    workDir = "${pluginName}-${skillName}";
                  in
                  ''
                    mkdir -p ${workDir}
                    cp -r ${skillPaths.${flatSkillNameOf skill}} ${workDir}/${skillName}
                    chmod -R u+w ${workDir}
                    # nix storeのタイムスタンプとファイル列挙順に依存しないアーカイブにする。
                    find ${workDir} -exec touch -d "@$SOURCE_DATE_EPOCH" {} +
                    # -Xはuid/gidなどの環境依存の拡張属性を格納しないオプション。
                    (cd ${workDir} && find ${skillName} | sort | zip --quiet -X $out/${workDir}.zip -@)
                  ''
                ) skills}
                # ZIPのルートがスキルの`name`と一致するのはClaude.aiの取り込み条件だが、
                # フラット名と素のスキル名を使い分けるコードの取り違えは、
                # ビルドが通ることだけを見るチェックでは検出できない。
                # 代表1つを開いて、全エントリがスキル名のルートに収まっていることを検証する。
                if unzip -Z1 $out/role-play-kotori.zip | grep -qv -e '^kotori$' -e '^kotori/'; then
                  echo "ZIPのルートディレクトリがスキル名になっていません" >&2
                  exit 1
                fi
              '';
          # スキルをOpen WebUI向けの定義へ変換した一式。
          # kindは変換のサブコマンドの名前で、openWebuiKindsの分類の名前でもある。
          # outputExtensionはスキルごとの出力先の名前へ付ける拡張子で、
          # ファイルを書くModelは`.json`、ディレクトリを書くKnowledgeは空にする。
          #
          # 変換は全スキル分を1回の起動へまとめて渡す。
          # 1件の変換は数ミリ秒で終わるのに、
          # 起動のたびに.NETのランタイムの立ち上げとJITで0.2秒ほど掛かるため、
          # スキルごとに起動し直すとスキルの数に比例してビルドが遅くなる。
          openWebuiDefinitions =
            kind: outputExtension:
            pkgs.runCommand "open-webui-${kind}-${marketplace.metadata.version}" { } ''
              # dotnetランタイムがユーザプロファイルへ書き込もうとするため、
              # サンドボックス内でも書けるHOMEを用意する。
              export HOME="$TMPDIR"
              mkdir -p $out
              ${lib.getExe blue-prompt} open-webui ${kind} ${
                lib.concatMapStringsSep " " (
                  { pluginName, skillName }:
                  # claude-ai-skillと同様に、
                  # プラグインを跨いだスキル名の重複で出力が衝突しないように、
                  # 出力先の名前はプラグイン名で名前空間に分ける。
                  "--skill ${
                    pluginDirOf pluginName + "/skills/${skillName}"
                  } --output $out/${pluginName}-${skillName}${outputExtension}"
                ) (openWebuiSkillsOf kind)
              }
            '';

          # Open WebUIにはスキルのようなオンデマンド読み込みの仕組みが無いため、
          # SKILL.mdの本文をシステムプロンプトへ焼き込んだ、
          # ワークスペースModelの作成フォームJSONを人格のスキルごとに生成する。
          # POST /api/v1/models/createへそのまま渡して登録できる。
          open-webui-model = openWebuiDefinitions "model" ".json";

          # 参照して事実を引くスキルは、
          # 検索でヒットする単位と読ませたい単位が揃うように見出しの単位へ分割して、
          # Knowledgeコレクションの定義一式として生成する。
          open-webui-knowledge = openWebuiDefinitions "knowledge" "";

          # MetaのMuseのカスタムスキルの形式へ変換した全てのスキル。
          # 空の$outへ書き出すので、古いスキルを消す同期はここでは何もしない。
          # 配置はhome-managerモジュールの`blue-prompt.muse.enable`が行う。
          muse-skills = pkgs.runCommand "muse-skills-${marketplace.metadata.version}" { } ''
            # dotnetランタイムがユーザプロファイルへ書き込もうとするため、
            # サンドボックス内でも書けるHOMEを用意する。
            export HOME="$TMPDIR"
            ${lib.getExe blue-prompt} muse skills --plugins ${./plugins} --output $out
          '';

          # role-playスキルの本文はテンプレートとcharacter.mdからの生成物で、
          # 生成し直すのを忘れたままコミットしても今まで誰も気付けなかった。
          # 生成し直して差分が出ないことを確かめる。
          # Template.renderOrFailのプレースホルダの検査も、
          # 生成し直さない限り走らないのでここでまとめて掛かる。
          roleplay-generated =
            let
              # 生成コマンドは書き出した直後にnix fmtを起動する。
              # サンドボックスにはnixもflakeも無いが、
              # 整形を挟まないと呼称表の桁揃えだけで差分が出るため、
              # 同じ設定のtreefmtへ橋渡しするnixを置く。
              #
              # 引数はfmtと--とパスの並びで渡ってくる前提を置いている。
              # Fmt側が--を落としたりオプションを足したりすると、
              # 黙ってパスを1つ食い潰したまま別のものを整形して、
              # このチェックが誤った理由で通ったり落ちたりするため、
              # 前提が崩れたらその場で止める。
              nixShim = pkgs.writeShellScriptBin "nix" ''
                if [ "$1" != fmt ] || [ "$2" != -- ]; then
                  echo "想定していないnixの呼び出しです: $*" >&2
                  exit 1
                fi
                shift 2
                exec ${lib.getExe config.treefmt.build.wrapper} "$@"
              '';
            in
            pkgs.runCommand "roleplay-generated"
              {
                nativeBuildInputs = [
                  nixShim
                  pkgs.diffutils
                ];
              }
              ''
                export HOME="$TMPDIR"
                mkdir -p work
                # treefmtはflake.nixを目印に木の根を探し、
                # そこからprettierとtyposの設定を読む。
                touch work/flake.nix
                cp ${./.editorconfig} work/.editorconfig
                cp ${./.editorconfig-checker.json} work/.editorconfig-checker.json
                cp ${./_typos.toml} work/_typos.toml
                cp ${./.markdownlint-cli2.yaml} work/.markdownlint-cli2.yaml
                # どのスキルを生成するかはblue-promptのマニフェストだけが知っている。
                # 生成物を消してから生成し直すことで、
                # character.mdを持つのにマニフェストから漏れたスキルは、
                # 生成物が無いままになって差分として現れる。
                # 生成物がまだコミットされていないスキルでもここでは止めず、
                # 判定は後段のdiffに一本化する。
                cp -r ${./plugins} work/plugins
                chmod -R u+w work/plugins
                # 生成の入力はplugins/ではなくinput/に置いている。
                # 読むだけなので書き込みの権限は要らない。
                cp -r ${./input} work/input
                ${lib.concatMapStrings (skillName: ''
                  rm -f work/plugins/role-play/skills/${skillName}/SKILL.md
                '') templatedSkillNames}
                ${lib.getExe blue-prompt} roleplay all --root work
                if ! diff -ru ${./plugins}/role-play work/plugins/role-play; then
                  echo "role-playスキルが生成し直されていません" >&2
                  exit 1
                fi
                touch $out
              '';

          # SKILL.mdがAgent Skillsの仕様に沿っているかをagnixで確かめる。
          # スキルの大半は生成物で、`name:`の行をまとめて書き換えるような一括の変更もあるため、
          # 配った先で読み込まれないことでしか気付けなかった食い違いをここで止める。
          # 無効にしている規則とその理由は.agnix.tomlにある。
          #
          # 同じスキルを2通りの形で検査する。
          # agnixはプラグインのマニフェストの下にあるスキルをClaude Codeのスキルとして扱い、
          # その時は未知のフロントマターのキーを検出する代わりに、
          # `name`とディレクトリ名の一致を見ない。
          # Claude Codeはプラグインのスキルの`name`をディレクトリ名と別に付けられるため。
          # しかしClaude.aiのweb版のZIPはルートのディレクトリ名と`name`の一致を求め、
          # claude-ai-skillはディレクトリ名をそのままZIPのルートにしているので、
          # 食い違ったスキルはClaude.aiへ取り込めない。
          # そこでマニフェストを除いた形でも掛けて、
          # どのクライアントのものとも決まらないスキルへ適用される仕様の基準で`name`を検査する。
          skills-lint =
            let
              # 違反をファイルと行と規則のIDの付いた1行ずつへ直して表示する。
              # agnixの人間向けの出力には規則のIDが無く、
              # 無効にするかどうかを判断する時に何の規則なのかを引けない。
              report = pkgs.writeText "skills-lint-report.jq" ''
                .diagnostics[] | "\(.file):\(.line):\(.column): \(.level): \(.rule): \(.message)"
              '';
              lint = form: ''
                cp ${./.agnix.toml} ${form}/.agnix.toml
                status=0
                (cd ${form} && agnix --strict --format json plugins) >${form}.json || status=$?
                jq --raw-output --from-file ${report} ${form}.json >&2
                # 検査の対象が見つからなくなると、agnixは何も確かめずに成功する。
                # 置き場所の形を変えた時などに黙って素通りしないように、全てのスキルを読んだことを確かめる。
                checked=$(jq .files_checked ${form}.json)
                if [ "$checked" -lt ${toString (lib.length skills)} ]; then
                  echo "${form}: agnixが検査したファイルが$checked件で、スキルの数の${toString (lib.length skills)}件に足りません" >&2
                  exit 1
                fi
                # 片方の形でしか出ない違反があるので、ここでは止めずに両方の形の結果を出し切る。
                if [ "$status" -ne 0 ]; then
                  echo "${form}: agnixが違反を検出しました" >&2
                  failed=1
                fi
              '';
              # わざと違反させたスキル。
              # `name`がディレクトリ名と食い違い、知らないフロントマターのキーを持つ。
              canarySkill = pkgs.writeText "skills-lint-canary-SKILL.md" ''
                ---
                name: canary-mismatch
                description: Canary that must be rejected by skills-lint.
                canary-unknown-key: true
                ---

                # Canary
              '';
              # その形で働いているはずの規則が、わざと違反させたスキルを実際に拾うことを確かめる。
              # agnixがスキルの置き場所からクライアントを決める方法は内部の挙動で、
              # 版が上がって変わると、規則が適用されなくなったまま違反が0件で成功してしまう。
              # 設定で規則を誤って無効にした時も同じなので、本物と同じ.agnix.tomlで掛ける。
              canary =
                {
                  form,
                  manifest,
                  rule,
                }:
                ''
                  mkdir -p ${form}-canary/plugins/canary/skills/canary
                  cp ${./.agnix.toml} ${form}-canary/.agnix.toml
                  cp ${canarySkill} ${form}-canary/plugins/canary/skills/canary/SKILL.md
                  ${lib.optionalString manifest ''
                    mkdir ${form}-canary/plugins/canary/.claude-plugin
                    echo '{ "name": "canary" }' >${form}-canary/plugins/canary/.claude-plugin/plugin.json
                  ''}
                  # 違反を拾えば終了コードは0にならないので、終了コードではなく拾った規則を見る。
                  (cd ${form}-canary && agnix --strict --format json plugins) >${form}-canary.json || true
                  if ! jq --exit-status --arg rule ${rule} 'any(.diagnostics[]; .rule == $rule)' ${form}-canary.json >/dev/null; then
                    echo "${form}: わざと違反させたスキルを${rule}が拾いませんでした。agnixの挙動か.agnix.tomlが変わって、この形の検査が働いていません" >&2
                    jq --raw-output --from-file ${report} ${form}-canary.json >&2
                    exit 1
                  fi
                '';
            in
            pkgs.runCommand "skills-lint"
              {
                nativeBuildInputs = [
                  agnix
                  pkgs.jq
                ];
              }
              ''
                # agnixがユーザの設定を探しに行くので、サンドボックス内でも読めるHOMEを用意する。
                export HOME="$TMPDIR"
                failed=0

                # Claude Codeのプラグインとしての形。
                mkdir claude-code-plugin
                cp -r ${./plugins} claude-code-plugin/plugins
                ${lint "claude-code-plugin"}
                ${canary {
                  form = "claude-code-plugin";
                  manifest = true;
                  rule = "CC-SK-017";
                }}

                # マニフェストを除いた、どのクライアントのものとも決まらないAgent Skillsとしての形。
                mkdir agent-skills
                cp -r ${./plugins} agent-skills/plugins
                chmod -R u+w agent-skills/plugins
                ${lib.concatMapStrings (pluginName: ''
                  rm -r agent-skills/plugins/${pluginName}/.claude-plugin
                '') pluginNames}
                ${lint "agent-skills"}
                ${canary {
                  form = "agent-skills";
                  manifest = false;
                  rule = "AS-017";
                }}

                if [ "$failed" -ne 0 ]; then
                  exit 1
                fi
                touch $out
              '';

          # 生成コマンドを手元のソースからReleaseで起動する。
          # dotnet runは構成を指定しないとDebugでビルドするが、
          # MSBuildにはdotnet runからの呼び出しを見分ける手掛かりが無く、
          # 既定の構成を変えるとdotnet buildやdotnet testやリントまでReleaseになってしまう。
          # 開発時の解析はDebugのままにして、生成の実行だけを速くするためにコマンドを分ける。
          # dotnet runは呼び出し元のディレクトリで起動するので、
          # 引数の相対パスはこのコマンドを呼んだ場所が基準になる。
          devCommand =
            name: project:
            pkgs.writeShellApplication {
              inherit name;
              runtimeInputs = [ pkgs.git ];
              # コマンド置換を引数へ直接書くとset -eが効かないため、
              # リポジトリの外で呼ばれた時にその場で止まるよう変数へ受ける。
              text = ''
                root=$(git rev-parse --show-toplevel)
                exec dotnet run --configuration Release --project "$root/src/${project}" -- "$@"
              '';
            };
          blue-prompt-dev = devCommand "blue-prompt" "BluePrompt";
          # 見た目の生成器は本体とは別の実行ファイルで、
          # 生成した見た目のソースがコンパイルできない時でも起動できる。
          blue-prompt-appearance-dev = devCommand "blue-prompt-appearance" "BluePrompt.Appearance.Generator";
        in
        {
          treefmt.config = {
            projectRootFile = "flake.nix";
            programs = {
              actionlint.enable = true;
              deadnix.enable = true;
              fantomas = {
                enable = true;
                # デフォルトはpkgs.dotnet-sdk(SDK 8)なのでプロジェクトと同じSDK 10に揃える。
                dotnet-sdk = pkgs.dotnet-sdk_10;
              };
              nixfmt.enable = true;
              prettier.enable = true;
              shellcheck.enable = true;
              shfmt.enable = true;
              statix.enable = true;
              typos = {
                enable = true;
                # 綴りの誤りは報告するだけにして、書き換えさせない。
                # danbooruのタグや固有の表記を別の語へ書き換えると、書かれている事実が黙って変わる。
                # 実際に姫カットのタグのhime_cutがhim_cutへ書き換わり、気付かないままマージされていた。
                # 報告を見て、本当の誤りなら手で直し、正しい表記なら_typos.tomlへ登録する。
                autoFix = false;
              };
              zizmor.enable = true;
            };
            settings.formatter = {
              editorconfig-checker = {
                command = pkgs.editorconfig-checker;
                includes = [ "*" ];
              };
              # MarkdownがGFMとして壊れていないかの検査。
              # 何を壊れとみなすかは.markdownlint-cli2.yamlに書いている。
              # 整形はprettierが担うので、書き換えずに検査だけを行う。
              # prettierが整形し終えた後の形を検査するように後で動かす。
              markdownlint = {
                command = pkgs.markdownlint-cli2;
                includes = [ "*.md" ];
                priority = 1;
              };
              zizmor.options = [ "--pedantic" ];
            };
          };

          # CIはnix-fast-buildを既定のchecksに対して実行するため、
          # 配布物のビルドもchecksへ露出させて検証対象に含める。
          checks = {
            package-blue-prompt = blue-prompt;
            package-claude-ai-skill = claude-ai-skill;
            package-muse-skills = muse-skills;
            package-open-webui-model = open-webui-model;
            package-open-webui-knowledge = open-webui-knowledge;
            inherit roleplay-generated skills-lint;

            # 生徒の一覧とプレイアブルではない登場人物の一覧に、wikiruの一覧からの漏れが無いかを確かめる。
            # wikiruへ生徒や衣装違いが増えても一括更新は何も言わないため、ここで気付けるようにする。
            # スナップショットはサンドボックスに無いので、
            # 一括更新がwikiruの2つの一覧から書き出してコミットした生成物を読む。
            manifest-coverage = pkgs.runCommand "manifest-coverage" { } ''
              mkdir work
              ln -s ${./plugins} work/plugins
              ${lib.getExe blue-prompt} wikiru check-manifest --root work
              touch $out
            '';

            # home-managerモジュールを実際のhome-manager構成へ組み込んで、
            # プラグインとスキルが実際に接続されていることを検証する。
            # 接続が空になっても評価自体は通り続けるため、
            # 内容を検証しないとモジュールが実質何も接続しなくなった退行を検出できない。
            home-manager-module =
              let
                homeConfiguration = inputs.home-manager.lib.homeManagerConfiguration {
                  inherit pkgs;
                  modules = [
                    inputs.self.homeModules.default
                    {
                      home = {
                        username = "blue-prompt-test";
                        homeDirectory = "/home/blue-prompt-test";
                        stateVersion = "26.11";
                      };
                      programs = {
                        claude-code.enable = true;
                        opencode.enable = true;
                      };
                      blue-prompt = {
                        claude-code.enable = true;
                        opencode.enable = true;
                        muse.enable = true;
                      };
                    }
                  ];
                };
                claudeCodePlugins = homeConfiguration.config.programs.claude-code.plugins;
                # モジュールがhome-managerのバージョンに応じてリストと属性セットを使い分けるため、
                # どちらで接続されても中身を取り出せるようにリストへ揃える。
                pluginPathList =
                  if lib.isList claudeCodePlugins then claudeCodePlugins else lib.attrValues claudeCodePlugins;
                # スキル一式は1つのディレクトリにまとめて接続されるため、
                # 個々のスキルの場所はその下の展開名のディレクトリとして組み立てる。
                opencodeSkillsFile = homeConfiguration.config.xdg.configFile."opencode/skills/blue-prompt" or null;
                opencodeSkillDirs = map (flatName: "${opencodeSkillsFile.source}/${flatName}") (
                  lib.attrNames skillPaths
                );
                museSkillsFile = homeConfiguration.config.home.file."workspace/custom-skills/blue-prompt" or null;
              in
              # Claude Code本体はunfreeでビルドにライセンス許諾の設定が必要なため、
              # 構成全体(activationPackage)ではなく接続先の実体だけをビルド時に検証する。
              assert lib.assertMsg (
                pluginPathList != [ ]
              ) "blue-promptのプラグインがprograms.claude-code.pluginsへ接続されていません";
              assert lib.assertMsg (opencodeSkillsFile != null) "blue-promptのスキルがOpenCodeの設定ディレクトリへ接続されていません";
              # スキルの列挙が空になると、後のスキルごとの検査は何も確かめずに通ってしまう。
              assert lib.assertMsg (opencodeSkillDirs != [ ]) "OpenCodeへ接続するスキルが1つもありません";
              # スキルを1つずつ登録する形へ戻ると評価のコストがスキルの数に比例するため、
              # home-managerのオプションへは何も足していないことを確かめる。
              # ref https://github.com/ncaq/blue-prompt/issues/252
              assert lib.assertMsg (
                homeConfiguration.config.programs.opencode.skills == { }
              ) "blue-promptのスキルがprograms.opencode.skillsへ1つずつ登録されています";
              assert lib.assertMsg (museSkillsFile != null) "blue-promptのスキルがMuseのカスタムスキル置き場へ接続されていません";
              pkgs.runCommand "home-manager-module" { } ''
                # Claude Code側: 接続されたプラグインがマニフェストを持つ実体である。
                ${lib.concatMapStrings (pluginPath: ''
                  test -f ${pluginPath}/.claude-plugin/plugin.json
                '') pluginPathList}
                # OpenCode側: 全スキルが展開名のディレクトリに置かれ、フロントマターのnameも展開名になっている。
                # OpenCodeはフロントマターのnameでスキルを登録するため、
                # 全てのスキルでnameの書き換えが効いたことを確かめる。
                ${lib.concatMapStrings (skillPath: ''
                  sed -n '1,/^---$/p' ${skillPath}/SKILL.md | grep -qx "name: $(basename ${skillPath})"
                '') opencodeSkillDirs}
                # Muse側: 接続された一式の全スキルがSKILL.mdとskill.yamlを持つ。
                # スキルの列挙が空になると検査が何も確かめずに通ってしまうため、件数も見る。
                test "$(find ${museSkillsFile.source} -mindepth 1 -maxdepth 1 -type d | wc -l)" -gt 0
                for skillDir in ${museSkillsFile.source}/*/; do
                  test -f "$skillDir/SKILL.md"
                  test -f "$skillDir/skill.yaml"
                done
                # 配布しないファイルが、どの接続先へも混ざっていない。
                ${
                  let
                    assertClean = path: ''
                      if [ -n "$(find ${path} \( ${
                        lib.concatMapStringsSep " -o " (name: "-name ${name}") nonSkillNames
                      } \) -print -quit)" ]; then
                        echo "配布しないファイルかディレクトリが混ざっています: ${path}" >&2
                        exit 1
                      fi
                    '';
                  in
                  lib.concatMapStrings assertClean (
                    pluginPathList
                    ++ [
                      opencodeSkillsFile.source
                      museSkillsFile.source
                    ]
                  )
                }
                touch $out
              '';

            # NixOSモジュールを実際のNixOS構成へ組み込んで、
            # 同期サービスがスクリプトの実体ごと構成されることを検証する。
            # スクリプトにはモデル定義のディレクトリが焼き込まれているため、
            # この検証は生成物のビルドまで含めて通す。
            nixos-module =
              let
                nixosConfiguration = inputs.nixpkgs.lib.nixosSystem {
                  inherit (pkgs.stdenv.hostPlatform) system;
                  modules = [
                    inputs.self.nixosModules.default
                    {
                      system.stateVersion = "26.11";
                      blue-prompt.open-webui = {
                        enable = true;
                        url = "http://localhost:8080";
                        baseModelId = "test-model";
                        apiKeyFile = "/run/secrets/open-webui-api-key";
                      };
                    }
                  ];
                };
                inherit (nixosConfiguration.config.systemd.services.blue-prompt-open-webui-sync.serviceConfig)
                  ExecStart
                  ;
              in
              # ブートローダなどを持たない最小構成のため、
              # システム全体(toplevel)ではなくExecStartのコマンドラインだけを検証する。
              # ExecStartには同期コマンドと生成物のstoreパスが含まれるため、
              # このファイル経由の参照で全てのビルドまで検証される。
              pkgs.runCommand "nixos-module" { } ''
                execStartFile=${pkgs.writeText "blue-prompt-open-webui-sync-exec-start" ExecStart}
                grep -- 'open-webui" "sync' "$execStartFile"
                # ナレッジとRAGテンプレートも既定で同期の対象になっている。
                grep -- --knowledge "$execStartFile"
                grep -- --rag-template-file "$execStartFile"
                # APIキーはsystemdが実行時に展開するcredentialのパスで渡される。
                grep -- '$'{CREDENTIALS_DIRECTORY}/api-key "$execStartFile"
                # コマンドラインの先頭は実行可能な同期コマンドの実体を指している。
                # escapeSystemdExecArgsが引数をダブルクォートで包むため外して読む。
                program=$(cut --delimiter ' ' --fields 1 "$execStartFile" | tr --delete '"')
                test -x "$program"
                touch $out
              '';

            # 使い捨てのOpen WebUIへ実際に同期して、APIとの約束を確かめる。
            # 詳しくはテストのファイルの冒頭のコメント。
            open-webui-sync = pkgs.testers.runNixOSTest (
              import ./test/open-webui-sync.nix {
                inherit lib pkgs blue-prompt;
                nixosModule = inputs.self.nixosModules.default;
                # Open WebUIのライセンスはnixpkgsではunfreeの扱いなので、
                # このパッケージだけを許可したnixpkgsから取る。
                inherit
                  (import inputs.nixpkgs {
                    inherit (pkgs.stdenv.hostPlatform) system;
                    config.allowUnfreePredicate = package: lib.getName package == "open-webui";
                  })
                  open-webui
                  ;
              }
            );
          };

          packages = {
            # flake.lockの管理バージョンをre-exportすることで安定した利用を促進。
            inherit (pkgs)
              nix-fast-build
              ;

            inherit
              agnix
              blue-prompt
              claude-ai-skill
              muse-skills
              open-webui-knowledge
              open-webui-model
              update-deps
              ;
          };

          devShells.default = pkgs.mkShell {
            buildInputs = with pkgs; [
              # treefmtで指定したプログラムの単体版。
              actionlint
              deadnix
              editorconfig-checker
              fantomas
              markdownlint-cli2
              nixfmt
              prettier
              shellcheck
              shfmt
              statix
              typos
              zizmor

              # nixの関連ツール。
              nix-fast-build

              # GitHub関連ツール。
              gh

              # Agent Skillsのリンター。
              agnix

              # secrets/配下の暗号化と復号。
              sops

              # F#開発ツール。
              dotnet-sdk_10
              fsautocomplete
              fsharp-analyzers
              blue-prompt-dev
              blue-prompt-appearance-dev
            ];
            env = {
              DOTNET_ROOT = "${pkgs.dotnet-sdk_10}/share/dotnet";
              # 初回実行時のウェルカムバナーやロゴ出力を抑止してコマンド出力を綺麗に保つ。
              DOTNET_NOLOGO = "1";
            };
          };
        };
    };

  nixConfig = {
    extra-substituters = [
      "https://cache.nixos.org/"
      "https://niks3-public.ncaq.net/"
      "https://ncaq.cachix.org/"
      "https://nix-community.cachix.org/"
    ];
    extra-trusted-public-keys = [
      "cache.nixos.org-1:6NCHdD59X431o0gWypbMrAURkbJ16ZPMQFGspcDShjY="
      "niks3-public.ncaq.net-1:e/B9GomqDchMBmx3IW/TMQDF8sjUCQzEofKhpehXl04="
      "ncaq.cachix.org-1:XF346GXI2n77SB5Yzqwhdfo7r0nFcZBaHsiiMOEljiE="
      "nix-community.cachix.org-1:mB9FSh9qf2dCimDSUo8Zy7bkq5CX+/rkCWyvRCYg3Fs="
    ];
  };
}
