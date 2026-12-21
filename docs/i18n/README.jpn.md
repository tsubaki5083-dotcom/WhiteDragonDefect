# GPTドラゴン娘（ディフェクトスキン） / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | **日本語** | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

『Slay the Spire 2』の**ディフェクト（The Defect）**専用ビジュアル変更MODです。**公式全16言語**に対応し、**Sts2SkinManager** と **STS2-SkinChanger** の両方に完全対応しています。

![Preview](../../preview.png)

## 主な特徴

- **キャラクター見た目の差し替え**：戦闘・休憩所・ショップ・キャラ選択画面のディフェクトを全面差し替え。攻撃・爪撃・防御・詠唱・パワー・跳躍・被弾・低HP疲労・逃走敗北アニメーションを収録。
- **91枚の専用カードイラスト**：ネイティブ Godot 4.5.1 `.pck`（`1000×760` WebP `.ctex`）で `images/packed/card_portraits/defect/` を直接置換。
- **アイコン＆マップマーカー**：キャラ選択ポートレート、上部バーアイコン／アウトライン、マップマーカーを `WhiteDragonDefect.pck` に同梱し、ホットスワップとマルチプレイ同期に対応。
- **全16言語対応（v1.1.1）**：ゲーム内MOD画面の名称・説明が16の公式言語に自動追従します。バニラのキャラクター名やテキストは変更しません。
- **純ビジュアルMOD**：ゲームバランスやルールには無影響（`affects_gameplay: false`）、前提MOD不要。

## スキンマネージャー／スキンチェンジャー対応

- **Sts2SkinManager**:
  - ディフェクト**複合スキンMOD**（本体＋カード91枚）として自動認識。
  - `preview.png` ホバープレビューに対応。
  - バニラカード／MODカードの個別切替や、他ディフェクト本体スキンとの組み合わせが可能。
- **STS2-SkinChanger**:
  - `TargetCharacterId = "defect"` 宣言と標準 `.pck` 構成により、**ディフェクトキャラスキン**と**ディフェクトカードスキン**の両方に自動表示。
  - 本体・カードの独立ホットスワップ、バニラ復帰、ミニプレビュー、マルチプレイ隔離に対応。

## インストール方法

1. **Steam ワークショップ（推奨）**：[Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603) をサブスクライブ。
2. **手動インストール**：[Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) から `WhiteDragonDefect-v1.1.1.zip` をダウンロードし、`WhiteDragonDefect` フォルダをゲームルート内の `mods/` へ展開。
3. ゲームを起動すれば適用されます。**Sts2SkinManager** / **STS2-SkinChanger** 導入時はゲーム内から自由に切替可能です。

## ビルド手順

- 必要環境：.NET 9 SDK、Python 3 + Pillow、`SlayTheSpire2.pck`、および `data_sts2_windows_x86_64/`。
- `.pck`、`preview.png`、`src/CardPortraitCatalog.cs` を生成：
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- DLL をビルド：
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> 注記：本MODは見た目のみを変更し、AIGC素材を含みます。現在バージョン `v1.1.1`（`v0.111.x` 実機検証済み）。
