# Девушка-дракон GPT (Скин: Дефект) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | **Русский** | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

Чисто косметический мод внешнего вида **Дефекта** для *Slay the Spire 2* с поддержкой **всех 16 официальных языков** и полной совместимостью с **Sts2SkinManager** и **STS2-SkinChanger**.

![Preview](../../preview.png)

## Возможности

- **Полная замена внешности**: Бой, костёр, магазин и экран выбора персонажа с анимациями атаки, когтей, защиты, заклинания, таланта, прыжка, урона, усталости и побега при поражении.
- **91 иллюстрация карт**: Нативный пакет Godot 4.5.1 `.pck` (`1000×760` WebP `.ctex`) для `images/packed/card_portraits/defect/`.
- **Портреты и значки**: Портрет выбора, иконка верхней панели, контур и маркер карты упакованы в `WhiteDragonDefect.pck`.
- **16 языков (v1.1.1)**: Название и описание мода в игре автоматически подстраиваются под выбранный язык, не меняя ванильные тексты персонажа.
- **Только визуал**: Без изменений геймплея (`affects_gameplay: false`) и без зависимостей.

## Совместимость с менеджерами скинов

- **Sts2SkinManager**:
  - Автоматически определяется как **смешанный скин Дефекта** (модель + 91 карта).
  - Превью при наведении через `preview.png`.
  - Раздельное переключение оригинальных/модовых карт и модели персонажа.
- **STS2-SkinChanger**:
  - Объявляет `TargetCharacterId = "defect"` и отображается одновременно в списках **Скины персонажей** и **Скины карт** Дефекта.
  - Независимая горячая замена, возврат к оригиналу, мини-превью и изоляция в сетевой игре.

## Установка

1. **Steam Workshop (рекомендуется)**: Подпишитесь на [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603).
2. **Вручную**: Скачайте `WhiteDragonDefect-v1.1.1.zip` из [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) и распакуйте `WhiteDragonDefect` в `<Папка игры>/mods/WhiteDragonDefect/`.
3. Запустите игру; при наличии **Sts2SkinManager** или **STS2-SkinChanger** скин можно переключать прямо в игре.

## Сборка

- Требования: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` и `data_sts2_windows_x86_64/`.
- Сгенерировать `.pck`, `preview.png` и `src/CardPortraitCatalog.cs`:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- Собрать DLL:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> Примечание: чисто визуальный мод с использованием AIGC-материалов. Версия `v1.1.1`, проверено на `v0.111.x`.
