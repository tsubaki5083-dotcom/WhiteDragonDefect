# GPT龙娘（故障机器人替换外观） / WhiteDragonDefect

《杀戮尖塔 2》（Slay the Spire 2）故障机器人（Defect）视觉替换 MOD，已适配 **STS2 皮肤管理器（Sts2SkinManager）** 与 **皮肤切换器（STS2-SkinChanger）**。

![Preview](preview.png)

## 功能特性

- **角色外观替换**：替换故障机器人在战斗、火堆休息、商店与角色选择界面的动态外观表现，包含攻击、爪击、防御、施法、能力、跃动、受击、低血量疲惫与逃跑死亡序列动作。
- **91 张专属卡牌插画**：打包为原生 Godot 4.5.1 `.pck`（1000×760 WebP `.ctex`），直接覆盖 `images/packed/card_portraits/defect/`。
- **角色头像与图标**：选角头像、顶部状态栏图标、描边图标及地图标记均打包进 `WhiteDragonDefect.pck`，原生支持热切换与联机头像同步。
- **纯视觉 MOD**：不修改卡牌数值、战斗规则或任何游戏机制（`affects_gameplay: false`），无前置 MOD 依赖。

## 皮肤管理器 / 皮肤切换器适配说明（v1.1.0）

- **STS2 皮肤管理器（Sts2SkinManager）**：
  - 自动识别为故障机器人**混合外观 MOD**（角色本体 + 91 张卡牌，共享路径优先级有效）。
  - 提供 `preview.png` 悬停预览。
  - 支持混合面板中独立切换「原版卡面 / MOD 卡面」以及在保留卡面时切换其他故障机器人本体外观。
- **皮肤切换器（STS2-SkinChanger）**：
  - 声明 `TargetCharacterId = "defect"` 并打包标准 `.pck` 角色场景与 91 张卡牌资源，自动同时出现在**故障机器人角色皮肤**与**故障机器人卡牌皮肤**列表中。
  - 角色皮肤与卡牌皮肤完全独立切换、支持热切换与自动恢复原版、兼容选角小模型预览与联机隔离。

## 安装方式

1. 前往本仓库右侧 [Releases](../../releases) 下载最新的 `WhiteDragonDefect-v1.1.0.zip`。
2. 解压后将 `WhiteDragonDefect` 文件夹放入游戏根目录的 `mods/` 文件夹下（例如 `Slay the Spire 2/mods/WhiteDragonDefect/`）。
3. 启动游戏即可；如安装了 **STS2 皮肤管理器** 或 **皮肤切换器**，可在游戏内直接切换与管理。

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
