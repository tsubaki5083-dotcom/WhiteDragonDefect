# Fille Dragon GPT (Skin : Le Défectueux) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | **Français** | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

Mod de skin purement visuel pour **Le Défectueux** dans *Slay the Spire 2*, prenant en charge **les 16 langues officielles** et entièrement compatible avec **Sts2SkinManager** et **STS2-SkinChanger**.

![Preview](../../preview.png)

## Fonctionnalités

- **Remplacement visuel complet** : Combat, feu de camp, marchand et écran de sélection avec animations d'attaque, griffe, défense, sort, pouvoir, bond, dégâts, fatigue et défaite en fuite.
- **91 illustrations de cartes** : Pack Godot 4.5.1 `.pck` (`1000×760` WebP `.ctex`) remplaçant `images/packed/card_portraits/defect/`.
- **Portraits et icônes** : Portrait de sélection, icône de barre supérieure, contour et marqueur de carte intégrés dans `WhiteDragonDefect.pck`.
- **16 langues (v1.1.1)** : Le nom et la description du mod s'adaptent en temps réel à la langue du jeu tout en conservant les textes vanilla du personnage.
- **Purement visuel** : Aucune modification de gameplay (`affects_gameplay: false`), aucune dépendance.

## Compatibilité Sts2SkinManager / STS2-SkinChanger

- **Sts2SkinManager**:
  - Détecté automatiquement comme **skin mixte du Défectueux** (corps + 91 cartes).
  - Aperçu au survol via `preview.png`.
  - Bascule indépendante entre cartes vanilla et cartes du mod.
- **STS2-SkinChanger**:
  - Déclare `TargetCharacterId = "defect"` et apparaît dans les listes **Skins de personnage** et **Skins de cartes** du Défectueux.
  - Changement à chaud indépendant, retour vanilla, aperçu miniature et isolation multijoueur.

## Installation

1. **Steam Workshop (recommandé)** : Abonnez-vous à [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Installation manuelle** : Téléchargez `WhiteDragonDefect-v1.1.1.zip` depuis [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) et extrayez `WhiteDragonDefect` dans `<Jeu>/mods/WhiteDragonDefect/`.
3. Lancez le jeu ; gérez le skin directement en jeu avec **Sts2SkinManager** ou **STS2-SkinChanger**.

## Compilation

- Prérequis : .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` et `data_sts2_windows_x86_64/`.
- Générer `.pck`, `preview.png` et `src/CardPortraitCatalog.cs` :
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- Compiler la DLL :
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Note : Mod purement visuel contenant du contenu AIGC. Version `v1.1.1`, vérifiée sur `v0.111.x`.
