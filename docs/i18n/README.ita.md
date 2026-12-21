# Ragazza Drago GPT (Skin: Defect) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | **Italiano** | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

Mod di skin puramente estetica per **Defect** in *Slay the Spire 2*, con supporto per **tutte le 16 lingue ufficiali** e piena compatibilità con **Sts2SkinManager** e **STS2-SkinChanger**.

![Preview](../../preview.png)

## Funzionalità

- **Sostituzione visiva completa**: Combattimento, falò, mercante e selezione personaggio con animazioni di attacco, artiglio, parata, lancio, potere, balzo, danno, stanchezza e fuga alla sconfitta.
- **91 illustrazioni di carte**: Pacchetto nativo Godot 4.5.1 `.pck` (`1000×760` WebP `.ctex`) per `images/packed/card_portraits/defect/`.
- **Ritratti e icone**: Ritratto di selezione, icona superiore, contorno e segnaposto mappa inclusi in `WhiteDragonDefect.pck`.
- **16 lingue (v1.1.1)**: Nome e descrizione nel menu Mod seguono automaticamente la lingua del gioco senza toccare i testi vanilla del personaggio.
- **Solo estetica**: Nessuna modifica al gameplay (`affects_gameplay: false`) e nessuna dipendenza.

## Compatibilità con i gestori di skin

- **Sts2SkinManager**:
  - Riconosciuta automaticamente come **skin mista per Defect** (corpo + 91 carte).
  - Anteprima al passaggio del mouse tramite `preview.png`.
  - Attivazione indipendente per carte originali/mod e aspetto del corpo.
- **STS2-SkinChanger**:
  - Dichiara `TargetCharacterId = "defect"` e compare sia nelle **Skin personaggio** sia nelle **Skin carte** di Defect.
  - Cambio a caldo indipendente, ripristino originale, mini-anteprima e isolamento multigiocatore.

## Installazione

1. **Steam Workshop (consigliato)**: Iscriviti su [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Manuale**: Scarica `WhiteDragonDefect-v1.1.1.zip` da [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) ed estrai `WhiteDragonDefect` in `<Gioco>/mods/WhiteDragonDefect/`.
3. Avvia il gioco; gestisci la skin in tempo reale con **Sts2SkinManager** o **STS2-SkinChanger**.

## Compilazione

- Requisiti: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` e `data_sts2_windows_x86_64/`.
- Genera `.pck`, `preview.png` e `src/CardPortraitCatalog.cs`:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- Compila la DLL:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Nota: Mod puramente estetica contenente materiale AIGC. Versione `v1.1.1`, verificata su `v0.111.x`.
