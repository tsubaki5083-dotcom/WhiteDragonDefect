# GPT Dragon Girl (The Defect Skin) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | **English** | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

A visual-only **The Defect** replacement skin mod for *Slay the Spire 2*, supporting **all 16 official game languages** and fully compatible with **Sts2SkinManager** and **STS2-SkinChanger**.

![Preview](../../preview.png)

## Features

- **Character Visual Replacement**: Replaces The Defect across combat, campfire rest sites, merchant shops, and the character-select screen—including Attack, Claw, Shield, Cast, Power, Leap, Hit, low-HP Tired, and fleeing Death animations.
- **91 Custom Card Illustrations**: Packed into native Godot 4.5.1 `.pck` (`1000×760` WebP `.ctex`) overriding `images/packed/card_portraits/defect/`.
- **Portraits & Icons**: Character-select portrait, top-panel icon & outline, and map marker are packed directly into `WhiteDragonDefect.pck` for seamless hot-swapping and multiplayer sync.
- **16-Language Support (v1.1.1)**: Mod title and description in the in-game Mods screen automatically switch to match all 16 official *Slay the Spire 2* languages, while keeping vanilla character names and dialogue untouched.
- **Visual-Only & Standalone**: Zero gameplay changes (`affects_gameplay: false`) and no required dependencies.

## Skin Manager / Skin Changer Compatibility

- **Sts2SkinManager**:
  - Auto-detected as a **mixed Defect skin mod** (character body + 91 cards with standard priority handling).
  - Includes `preview.png` for hover previews.
  - Supports independently toggling Vanilla Cards / Mod Cards and pairing the card art with other Defect body skins.
- **STS2-SkinChanger**:
  - Declares `TargetCharacterId = "defect"` with standard `.pck` character scenes and 91 card portraits, automatically appearing in both **Defect Character Skins** and **Defect Card Skins**.
  - Independent hot-swapping for body and cards, clean vanilla fallback, character-select preview, and multiplayer isolation.

## Installation

1. **Steam Workshop (Recommended)**: Subscribe to [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Manual Install**: Download the latest `WhiteDragonDefect-v1.1.1.zip` from [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) and extract the `WhiteDragonDefect` folder into `<Game Root>/mods/WhiteDragonDefect/`.
3. Launch the game. If **Sts2SkinManager** or **STS2-SkinChanger** is installed, you can switch and manage the skin directly in-game.

## Build Instructions

- Requirements: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck`, and the game's `data_sts2_windows_x86_64/` directory.
- Build `.pck`, `preview.png`, and `src/CardPortraitCatalog.cs`:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- Build the DLL:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Note: Visual-only mod containing AIGC assets. Current version `v1.1.1`, verified on game build `v0.111.x`.
