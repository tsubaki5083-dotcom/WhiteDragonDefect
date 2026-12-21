# GPT龍娘（故障機器人替換外觀） / WhiteDragonDefect

[简体中文](../../README.md) | **繁體中文** | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

《殺戮尖塔 2》（Slay the Spire 2）故障機器人（Defect）純視覺外觀替換 MOD，支援 **全部 16 種官方語言**，並完整適配 **STS2 皮膚管理器（Sts2SkinManager）** 與 **皮膚切換器（STS2-SkinChanger）**。

![Preview](../../preview.png)

## 功能特色

- **角色外觀替換**：替換故障機器人在戰鬥、火堆休息、商店與角色選擇介面的動態表現，包含攻擊、爪擊、防禦、施法、能力、躍動、受擊、低血量疲憊與逃跑死亡動畫。
- **91 張專屬卡牌插畫**：封裝為原生 Godot 4.5.1 `.pck`（1000×760 WebP `.ctex`），直接覆蓋 `images/packed/card_portraits/defect/`。
- **角色頭像與圖示**：選角頭像、頂部狀態列圖示、描邊圖示及地圖標記皆封裝於 `WhiteDragonDefect.pck`，原生支援熱切換與連線頭像同步。
- **16 國語言支援（v1.1.1）**：模組列表名稱與簡介自動隨《殺戮尖塔 2》遊戲語言即時切換，不更動原版角色名稱與台詞。
- **純視覺 MOD**：不改動卡牌數值、戰鬥規則或任何遊戲機制（`affects_gameplay: false`），無前置 MOD 依賴。

## 皮膚管理器／皮膚切換器適配說明

- **STS2 皮膚管理器（Sts2SkinManager）**:
  - 自動識別為故障機器人**混合外觀 MOD**（角色本體 + 91 張卡牌，共享路徑優先順序有效）。
  - 提供 `preview.png` 懸停預覽。
  - 支援於混合面板中獨立切換「原版卡面／MOD 卡面」，並可在保留卡面時切換其他故障機器人本體外觀。
- **皮膚切換器（STS2-SkinChanger）**:
  - 宣告 `TargetCharacterId = "defect"` 並封裝標準 `.pck` 角色場景與 91 張卡牌資源，自動同時顯示於**故障機器人角色皮膚**與**故障機器人卡牌皮膚**列表。
  - 角色皮膚與卡牌皮膚完全獨立切換，支援熱切換、自動還原原版、選角小模型預覽與連線隔離。

## 安裝方式

1. **Steam 創意工坊（推薦）**：直接訂閱 [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603)。
2. **手動安裝**：前往 [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) 下載最新 `WhiteDragonDefect-v1.1.1.zip`，解壓後將 `WhiteDragonDefect` 資料夾放入遊戲根目錄的 `mods/` 資料夾下。
3. 啟動遊戲即可；若已安裝 **Sts2SkinManager** 或 **STS2-SkinChanger**，可於遊戲內直接切換管理。

## 建置說明

- 環境：.NET 9 SDK、Python 3 + Pillow、`SlayTheSpire2.pck` 與遊戲目錄 `data_sts2_windows_x86_64/`。
- 產生 `.pck`、`preview.png` 與 `src/CardPortraitCatalog.cs`：
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- 編譯 DLL：
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> 備註：本 MOD 僅修改視覺表現，包含 AIGC 內容。目前版本 `v1.1.1`，已於遊戲 `v0.111.x` 實機驗證。
