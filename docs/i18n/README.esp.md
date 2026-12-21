# Chica Dragón GPT (Aspecto: El Defectuoso) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | **Español (LATAM)** | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

Mod de apariencia puramente visual para **El Defectuoso** en *Slay the Spire 2*, compatible con **los 16 idiomas oficiales**, **Sts2SkinManager** y **STS2-SkinChanger**.

![Preview](../../preview.png)

## Características

- **Reemplazo visual completo**: Combate, fogata, tienda y selección de personaje con animaciones de ataque, garra, bloqueo, conjuro, poder, salto, daño, cansancio y derrota huyendo.
- **91 ilustraciones de cartas**: Empaquetadas en `.pck` nativo de Godot 4.5.1 (`1000×760` WebP `.ctex`) en `images/packed/card_portraits/defect/`.
- **Retratos e íconos**: Retrato de selección, ícono superior, contorno y marcador de mapa incluidos en `WhiteDragonDefect.pck`.
- **16 idiomas (v1.1.1)**: Nombre y descripción del mod sincronizados automáticamente con el idioma del juego sin modificar los textos originales del personaje.
- **Solo visual**: Sin cambios en jugabilidad (`affects_gameplay: false`) ni dependencias.

## Compatibilidad con administradores de skins

- **Sts2SkinManager**:
  - Detectado automáticamente como **skin mixta de El Defectuoso** (cuerpo + 91 cartas).
  - Incluye vista previa `preview.png`.
  - Permite alternar independientemente cartas originales/mod y aspecto del cuerpo.
- **STS2-SkinChanger**:
  - Declara `TargetCharacterId = "defect"` y aparece automáticamente en skins de personaje y de cartas de El Defectuoso.
  - Cambio en caliente independiente, restauración original, vista previa y aislamiento multijugador.

## Instalación

1. **Steam Workshop (recomendado)**: Suscríbete en [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Instalación manual**: Descarga `WhiteDragonDefect-v1.1.1.zip` desde [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) y extrae `WhiteDragonDefect` en `<Juego>/mods/WhiteDragonDefect/`.
3. Inicia el juego; gestiona el skin directamente si usas **Sts2SkinManager** o **STS2-SkinChanger**.

## Compilación

- Requisitos: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` y `data_sts2_windows_x86_64/`.
- Generar `.pck`, `preview.png` y `src/CardPortraitCatalog.cs`:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- Compilar DLL:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Nota: Mod solo visual con contenido AIGC. Versión `v1.1.1`, verificada en `v0.111.x`.
