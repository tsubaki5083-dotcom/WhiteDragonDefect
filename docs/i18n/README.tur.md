# GPT Ejderha Kız (Arıza Görünümü) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | **Türkçe** | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

*Slay the Spire 2* içindeki **Arıza (The Defect)** için **16 resmi dilin tamamını** destekleyen, **Sts2SkinManager** ve **STS2-SkinChanger** ile tam uyumlu görsel görünüm modu.

![Preview](../../preview.png)

## Özellikler

- **Tam Karakter Görünümü**: Savaş, kamp ateşi, tüccar ve karakter seçim ekranında saldırı, pençe, blok, büyü, güç, sıçrama, hasar, düşük can ve kaçarak yenilgi animasyonları.
- **91 Özel Kart Çizimi**: Doğal Godot 4.5.1 `.pck` (`1000×760` WebP `.ctex`) ile `images/packed/card_portraits/defect/` üzerine yazılır.
- **Portreler ve Simgeler**: Seçim portresi, üst panel simgesi/çerçevesi ve harita işareti `WhiteDragonDefect.pck` içinde paketlidir.
- **16 Dil Desteği (v1.1.1)**: Mod menüsündeki ad ve açıklama oyun dilini otomatik takip eder; orijinal karakter metinleri korunur.
- **Yalnızca Görsel**: Oynanış değişikliği (`affects_gameplay: false`) ve bağımlılık yoktur.

## Görünüm Yöneticisi Uyumluluğu

- **Sts2SkinManager**:
  - Arıza için **karma görünüm modu** (gövde + 91 kart) olarak otomatik algılanır.
  - `preview.png` ile fare üstü önizleme sunar.
  - Orijinal/mod kartları ve gövde görünümü bağımsız değiştirilebilir.
- **STS2-SkinChanger**:
  - `TargetCharacterId = "defect"` tanımıyla hem **Karakter Görünümleri** hem **Kart Görünümleri** listesinde otomatik görünür.
  - Bağımsız anlık değiştirme, orijinale dönüş, önizleme ve çok oyunculu izolasyonu destekler.

## Kurulum

1. **Steam Atölyesi (önerilen)**: [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603) üzerinden abone olun.
2. **Manuel Kurulum**: [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) sayfasından `WhiteDragonDefect-v1.1.1.zip` dosyasını indirip `WhiteDragonDefect` klasörünü `<Oyun>/mods/WhiteDragonDefect/` içine çıkarın.
3. Oyunu başlatın; **Sts2SkinManager** veya **STS2-SkinChanger** yüklüyse oyun içinden doğrudan geçiş yapabilirsiniz.

## Derleme

- Gereksinimler: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` ve `data_sts2_windows_x86_64/`.
- `.pck`, `preview.png` ve `src/CardPortraitCatalog.cs` oluştur:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- DLL derle:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Not: Yalnızca görsel moddur ve AIGC içerik barındırır. Sürüm `v1.1.1`, `v0.111.x` üzerinde doğrulandı.
