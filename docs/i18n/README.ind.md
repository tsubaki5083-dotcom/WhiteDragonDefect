# Gadis Naga GPT (Skin Si Defect) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | **Bahasa Indonesia**

Mod skin khusus visual untuk **Si Defect** di *Slay the Spire 2*, mendukung **seluruh 16 bahasa resmi** serta kompatibel penuh dengan **Sts2SkinManager** dan **STS2-SkinChanger**.

![Preview](../../preview.png)

## Fitur

- **Penggantian Visual Karakter**: Pertempuran, api unggun, toko, dan layar pemilihan karakter lengkap dengan animasi serang, cakar, bertahan, mantra, kekuatan, lompat, terkena serangan, lelah, dan kabur saat kalah.
- **91 Ilustrasi Kartu Khusus**: Dikemas dalam `.pck` asli Godot 4.5.1 (`1000×760` WebP `.ctex`) yang menimpa `images/packed/card_portraits/defect/`.
- **Potret & Ikon**: Potret pemilihan, ikon panel atas, garis tepi, dan penanda peta tersedia di dalam `WhiteDragonDefect.pck`.
- **Dukungan 16 Bahasa (v1.1.1)**: Nama dan deskripsi mod otomatis mengikuti bahasa game secara langsung tanpa mengubah teks asli karakter.
- **Murni Visual**: Tanpa perubahan gameplay (`affects_gameplay: false`) dan tanpa dependensi.

## Kompatibilitas Pengelola Skin

- **Sts2SkinManager**:
  - Terdeteksi otomatis sebagai **mod skin campuran Si Defect** (tubuh + 91 kartu).
  - Menyertakan pratinjau hover `preview.png`.
  - Mendukung pengalihan independen antara kartu bawaan/mod serta tampilan tubuh.
- **STS2-SkinChanger**:
  - Mendeklarasikan `TargetCharacterId = "defect"` dan muncul otomatis di daftar **Skin Karakter** serta **Skin Kartu** Si Defect.
  - Pergantian langsung secara terpisah, pemulihan ke bawaan, pratinjau mini, dan isolasi multipemain.

## Cara Pemasangan

1. **Steam Workshop (Disarankan)**: Berlangganan di [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Manual**: Unduh `WhiteDragonDefect-v1.1.1.zip` dari [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) lalu ekstrak folder `WhiteDragonDefect` ke `<Folder Game>/mods/WhiteDragonDefect/`.
3. Jalankan game; jika memakai **Sts2SkinManager** atau **STS2-SkinChanger**, skin dapat langsung diganti di dalam game.

## Panduan Build

- Kebutuhan: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck`, dan direktori `data_sts2_windows_x86_64/`.
- Buat `.pck`, `preview.png`, dan `src/CardPortraitCatalog.cs`:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- Kompilasi DLL:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Catatan: Mod murni visual yang mengandung aset AIGC. Versi `v1.1.1`, terverifikasi pada `v0.111.x`.
