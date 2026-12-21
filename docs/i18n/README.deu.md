# GPT-Drachenmädchen (Skin: Das Defekte) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | **Deutsch** | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

Ein rein visueller Ersatz-Skin für **Das Defekte** in *Slay the Spire 2* mit Unterstützung für **alle 16 offiziellen Sprachen** sowie voller Kompatibilität zu **Sts2SkinManager** und **STS2-SkinChanger**.

![Preview](../../preview.png)

## Funktionen

- **Charakter-Austausch**: Ersetzt Das Defekte im Kampf, am Lagerfeuer, beim Händler und in der Charakterauswahl inklusive eigener Angriffs-, Verteidigungs-, Macht-, Treffer-, Erschöpfungs- und Flucht-Todesanimationen.
- **91 eigene Kartenillustrationen**: Als natives Godot-4.5.1-`.pck` (`1000×760` WebP `.ctex`) für `images/packed/card_portraits/defect/`.
- **Porträts & Symbole**: Auswahlporträt, Kopfleisten-Symbol, Umriss und Kartenmarkierung direkt in `WhiteDragonDefect.pck`.
- **16 Sprachen (v1.1.1)**: Mod-Name und -Beschreibung im Spiel passen sich automatisch der gewählten Sprache an; Standard-Charakternamen bleiben unverändert.
- **Rein visuell**: Keine Gameplay-Änderungen (`affects_gameplay: false`) und keine Abhängigkeiten.

## Kompatibilität mit Skin-Managern

- **Sts2SkinManager**:
  - Automatisch als **gemischter Defekte-Skin** erkannt (Charakter + 91 Karten).
  - Beinhaltet `preview.png` für die Hover-Vorschau.
  - Kartenbilder und Charaktermodell lassen sich unabhängig umschalten.
- **STS2-SkinChanger**:
  - Deklariert `TargetCharacterId = "defect"` und erscheint automatisch in beiden Listen (Charakter- & Kartenskins).
  - Unabhängiges Hot-Swapping, Rückkehr zum Original, Vorschau und Mehrspieler-Isolation.

## Installation

1. **Steam Workshop (empfohlen)**: [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603) abonnieren.
2. **Manuell**: `WhiteDragonDefect-v1.1.1.zip` aus [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) nach `<Spielordner>/mods/WhiteDragonDefect/` entpacken.
3. Spiel starten; mit **Sts2SkinManager** oder **STS2-SkinChanger** direkt im Spiel umschaltbar.

## Build-Anleitung

- Voraussetzungen: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` und `data_sts2_windows_x86_64/`.
- `.pck`, `preview.png` und `src/CardPortraitCatalog.cs` erstellen:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- DLL kompilieren:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Hinweis: Rein visueller Mod mit AIGC-Inhalten. Version `v1.1.1`, geprüft mit `v0.111.x`.
