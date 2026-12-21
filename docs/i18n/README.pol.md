# Smocza Dziewczyna GPT (Skórka: Defekt) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | **Polski** | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

Czysto wizualna skórka dla **Defekta** w *Slay the Spire 2*, obsługująca **wszystkie 16 oficjalnych języków** oraz w pełni kompatybilna z **Sts2SkinManager** i **STS2-SkinChanger**.

![Preview](../../preview.png)

## Funkcje

- **Pełna zmiana wyglądu**: Walka, ognisko, sklep i ekran wyboru postaci z animacjami ataku, pazurów, bloku, zaklęć, mocy, skoku, trafienia, zmęczenia i ucieczki po porażce.
- **91 ilustracji kart**: Natywny pakiet Godot 4.5.1 `.pck` (`1000×760` WebP `.ctex`) dla `images/packed/card_portraits/defect/`.
- **Portrety i ikony**: Portret wyboru, ikona górnego paska, obrys i znacznik mapy w `WhiteDragonDefect.pck`.
- **16 języków (v1.1.1)**: Nazwa i opis moda w grze automatycznie dopasowują się do języka gry, bez modyfikacji oryginalnych tekstów postaci.
- **Wyłącznie wizualny**: Brak zmian mechaniki (`affects_gameplay: false`) i brak zależności.

## Kompatybilność z menedżerami skórek

- **Sts2SkinManager**:
  - Automatycznie rozpoznawany jako **mieszana skórka Defekta** (postać + 91 kart).
  - Podgląd `preview.png` po najechaniu kursorem.
  - Niezależne przełączanie oryginalnych/modowych kart i modelu postaci.
- **STS2-SkinChanger**:
  - Deklaruje `TargetCharacterId = "defect"` i pojawia się w listach **Skórek postaci** oraz **Skórek kart** Defekta.
  - Niezależne przełączanie na żywo, powrót do oryginału, podgląd i izolacja sieciowa.

## Instalacja

1. **Steam Workshop (zalecane)**: Zasubskrybuj [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Ręcznie**: Pobierz `WhiteDragonDefect-v1.1.1.zip` z [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) i wypakuj `WhiteDragonDefect` do `<Gra>/mods/WhiteDragonDefect/`.
3. Uruchom grę; z **Sts2SkinManager** lub **STS2-SkinChanger** możesz przełączać skórkę bezpośrednio w grze.

## Budowanie

- Wymagania: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` i `data_sts2_windows_x86_64/`.
- Generowanie `.pck`, `preview.png` i `src/CardPortraitCatalog.cs`:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- Kompilacja DLL:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Uwaga: Mod wyłącznie wizualny, zawiera elementy AIGC. Wersja `v1.1.1`, zweryfikowana na `v0.111.x`.
