# Chica Dragón GPT (Aspecto: El Defectuoso) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | **Español (ES)** | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

Mod de aspecto puramente visual para **El Defectuoso** en *Slay the Spire 2*, con soporte para **los 16 idiomas oficiales** y compatibilidad completa con **Sts2SkinManager** y **STS2-SkinChanger**.

![Preview](../../preview.png)

## Características

- **Reemplazo visual completo**: Combate, hoguera, tienda y selección de personaje con animaciones de ataque, garra, defensa, hechizo, poder, salto, daño, fatiga y derrota huyendo.
- **91 ilustraciones de cartas**: Empaquetadas en `.pck` nativo de Godot 4.5.1 (`1000×760` WebP `.ctex`) sobre `images/packed/card_portraits/defect/`.
- **Retratos e iconos**: Retrato de selección, icono superior, contorno y marcador de mapa incluidos en `WhiteDragonDefect.pck`.
- **16 idiomas (v1.1.1)**: Nombre y descripción en el menú de mods sincronizados automáticamente con el idioma del juego, manteniendo intactos los textos originales del personaje.
- **Solo visual**: Sin cambios en estadísticas ni reglas (`affects_gameplay: false`) y sin dependencias.

## Compatibilidad con gestores de aspectos

- **Sts2SkinManager**:
  - Detectado automáticamente como **aspecto mixto de El Defectuoso** (cuerpo + 91 cartas).
  - Incluye vista previa `preview.png`.
  - Permite alternar de forma independiente cartas originales/mod y aspecto del cuerpo.
- **STS2-SkinChanger**:
  - Declara `TargetCharacterId = "defect"` y aparece tanto en aspectos de personaje como de cartas del Defectuoso.
  - Cambio en caliente independiente, restauración original, vista previa y aislamiento multijugador.

## Instalación

1. **Steam Workshop (recomendado)**: Suscríbete en [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Instalación manual**: Descarga `WhiteDragonDefect-v1.1.1.zip` en [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) y extrae `WhiteDragonDefect` en `<Juego>/mods/WhiteDragonDefect/`.
3. Inicia el juego; gestiona el aspecto en vivo si usas **Sts2SkinManager** o **STS2-SkinChanger**.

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

> Nota: Mod solo visual que contiene contenido AIGC. Versión `v1.1.1`, verificada en `v0.111.x`.
