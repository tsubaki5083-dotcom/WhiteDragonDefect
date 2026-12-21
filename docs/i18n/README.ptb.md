# Garota Dragão GPT (Skin: O Defeituoso) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | **Português (BR)** | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

Mod de skin puramente visual para **O Defeituoso** em *Slay the Spire 2*, com suporte a **todos os 16 idiomas oficiais** e compatibilidade total com **Sts2SkinManager** e **STS2-SkinChanger**.

![Preview](../../preview.png)

## Recursos

- **Substituição visual completa**: Combate, fogueira, loja e tela de seleção com animações de ataque, garra, bloqueio, conjuração, poder, salto, dano, fadiga e fuga na derrota.
- **91 ilustrações de cartas**: Empacotadas em `.pck` nativo do Godot 4.5.1 (`1000×760` WebP `.ctex`) substituindo `images/packed/card_portraits/defect/`.
- **Retratos e ícones**: Retrato de seleção, ícone superior, contorno e marcador de mapa integrados ao `WhiteDragonDefect.pck`.
- **16 idiomas (v1.1.1)**: Nome e descrição do mod no jogo acompanham automaticamente o idioma escolhido, sem alterar os textos originais do personagem.
- **Apenas visual**: Sem mudanças na jogabilidade (`affects_gameplay: false`) e sem dependências.

## Compatibilidade com gerenciadores de skins

- **Sts2SkinManager**:
  - Detectado automaticamente como **skin mista do Defeituoso** (corpo + 91 cartas).
  - Inclui prévia `preview.png` ao passar o mouse.
  - Alternância independente entre cartas originais/mod e aparência do corpo.
- **STS2-SkinChanger**:
  - Declara `TargetCharacterId = "defect"` e aparece nas listas de **Skins de Personagem** e **Skins de Cartas** do Defeituoso.
  - Troca a quente independente, retorno ao original, miniatura de prévia e isolamento multiplayer.

## Instalação

1. **Steam Workshop (recomendado)**: Inscreva-se em [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Manual**: Baixe `WhiteDragonDefect-v1.1.1.zip` em [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) e extraia `WhiteDragonDefect` em `<Jogo>/mods/WhiteDragonDefect/`.
3. Inicie o jogo; gerencie facilmente dentro do jogo se usar **Sts2SkinManager** ou **STS2-SkinChanger**.

## Compilação

- Requisitos: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` e `data_sts2_windows_x86_64/`.
- Gerar `.pck`, `preview.png` e `src/CardPortraitCatalog.cs`:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- Compilar DLL:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Nota: Mod puramente visual contendo ativos AIGC. Versão `v1.1.1`, verificada na `v0.111.x`.
