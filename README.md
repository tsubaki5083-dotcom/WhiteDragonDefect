# GPT龙娘（故障机器人替换外观） / WhiteDragonDefect

**简体中文** | [繁體中文](docs/i18n/README.zht.md) | [English](docs/i18n/README.eng.md) | [한국어](docs/i18n/README.kor.md) | [日本語](docs/i18n/README.jpn.md) | [Deutsch](docs/i18n/README.deu.md) | [Français](docs/i18n/README.fra.md) | [Español (ES)](docs/i18n/README.spa.md) | [Español (LATAM)](docs/i18n/README.esp.md) | [Português (BR)](docs/i18n/README.ptb.md) | [Русский](docs/i18n/README.rus.md) | [Italiano](docs/i18n/README.ita.md) | [Polski](docs/i18n/README.pol.md) | [Türkçe](docs/i18n/README.tur.md) | [ไทย](docs/i18n/README.tha.md) | [Bahasa Indonesia](docs/i18n/README.ind.md)

《杀戮尖塔 2》（Slay the Spire 2）故障机器人（Defect）纯视觉外观替换 MOD，支持 **全部 16 种官方语言**，并已完整适配 **STS2 皮肤管理器（Sts2SkinManager）** 与 **皮肤切换器（STS2-SkinChanger）**。

![Preview](preview.png)

## 功能特性

- **角色外观替换**：替换故障机器人在战斗、火堆休息、商店与角色选择界面的动态外观表现，包含攻击、爪击、防御、施法、能力、跃动、受击、低血量疲惫与逃跑死亡序列动作。
- **91 张专属卡牌插画**：打包为原生 Godot 4.5.1 `.pck`（1000×760 WebP `.ctex`），直接覆盖 `images/packed/card_portraits/defect/`。
- **角色头像与图标**：选角头像、顶部状态栏图标、描边图标及地图标记均打包进 `WhiteDragonDefect.pck`，原生支持热切换与联机头像同步。
- **16 国语言支持（v1.1.1）**：模组列表的名称与简介自动跟随《杀戮尖塔 2》游戏内语言实时切换（覆盖简/繁中、英、韩、日、德、法、西、拉美西、葡、俄、意、波、土、泰、印尼共 16 种官方语言），不改动原版角色名称与台词。
- **纯视觉 MOD**：不修改卡牌数值、战斗规则或任何游戏机制（`affects_gameplay: false`），无前置 MOD 依赖。

## 皮肤管理器 / 皮肤切换器适配说明

- **STS2 皮肤管理器（Sts2SkinManager）**:
  - 自动识别为故障机器人**混合外观 MOD**（角色本体 + 91 张卡牌，共享路径优先级有效）。
  - 提供 `preview.png` 悬停预览。
  - 支持混合面板中独立切换「原版卡面 / MOD 卡面」以及在保留卡面时切换其他故障机器人本体外观。
- **皮肤切换器（STS2-SkinChanger）**:
  - 声明 `TargetCharacterId = "defect"` 并打包标准 `.pck` 角色场景与 91 张卡牌资源，自动同时出现在**故障机器人角色皮肤**与**故障机器人卡牌皮肤**列表中。
  - 角色皮肤与卡牌皮肤完全独立切换、支持热切换与自动恢复原版、兼容选角小模型预览与联机隔离。

## 安装方式

1. **Steam 创意工坊（推荐）**：直接订阅 [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603)。
2. **手动安装**：前往本仓库 [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) 下载最新的 `WhiteDragonDefect-v1.1.1.zip`，解压后将 `WhiteDragonDefect` 文件夹放入游戏根目录的 `mods/` 文件夹（如 `Slay the Spire 2/mods/WhiteDragonDefect/`）。
3. 启动游戏即可；如安装了 **Sts2SkinManager** 或 **STS2-SkinChanger**，可在游戏内直接切换与管理。

## 构建说明

- 环境：.NET 9 SDK、Python 3 + Pillow、`SlayTheSpire2.pck` 及游戏目录 `data_sts2_windows_x86_64/`。
- 生成 `.pck`、`preview.png` 与 `src/CardPortraitCatalog.cs`：
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- 编译 DLL：
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> 说明：本 MOD 仅修改视觉表现，包含 AIGC 内容。当前版本 `v1.1.1`，已针对游戏 `v0.111.x` 实机验证。
