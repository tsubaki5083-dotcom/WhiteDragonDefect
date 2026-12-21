# GPT 드래곤 걸 (디펙트 스킨) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | **한국어** | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | [ไทย](README.tha.md) | [Bahasa Indonesia](README.ind.md)

*Slay the Spire 2* **디펙트(The Defect)** 전용 순수 비주얼 외형 교체 모드입니다. **공식 16개 언어**를 모두 지원하며 **Sts2SkinManager** 및 **STS2-SkinChanger**와 완벽하게 호환됩니다.

![Preview](../../preview.png)

## 주요 기능

- **캐릭터 외형 교체**: 전투, 화톳불 휴식처, 상점, 캐릭터 선택 화면의 디펙트 외형을 전면 교체합니다. 공격·할퀴기·방어·시전·파워·도약·피격·저체력 피로·도주 사망 전용 애니메이션을 포함합니다.
- **91종 전용 카드 일러스트**: 네이티브 Godot 4.5.1 `.pck` (`1000×760` WebP `.ctex`)으로 패키징되어 `images/packed/card_portraits/defect/`를 깔끔하게 덮어씁니다.
- **초상화 및 아이콘**: 캐릭터 선택 초상화, 상단 바 아이콘/외곽선, 맵 마커가 `WhiteDragonDefect.pck`에 통합되어 핫스왑과 멀티플레이어 동기화를 기본 지원합니다.
- **16개 언어 지원 (v1.1.1)**: 인게임 모드 화면의 이름과 설명이 현재 게임 언어(한국어 포함 공식 16개 언어)에 맞춰 자동으로 변경되며, 바닐라 캐릭터명·대사는 그대로 유지합니다.
- **순수 비주얼 모드**: 게임플레이 밸런스나 규칙을 전혀 수정하지 않으며(`affects_gameplay: false`) 선행 모드가 필요 없습니다.

## 스킨 매니저 / 스킨 체인저 호환 안내

- **Sts2SkinManager**:
  - 디펙트 **복합 스킨 모드**(캐릭터 본체 + 카드 91종)로 자동 인식됩니다.
  - `preview.png` 마우스 오버 미리보기를 제공합니다.
  - 바닐라 카드 / 모드 카드 개별 전환 및 다른 디펙트 본체 스킨과의 조합을 지원합니다.
- **STS2-SkinChanger**:
  - `TargetCharacterId = "defect"` 선언과 표준 `.pck` 씬·카드 91종 패키징으로 **디펙트 캐릭터 스킨**과 **디펙트 카드 스킨** 목록에 모두 자동 표시됩니다.
  - 캐릭터 스킨과 카드 스킨의 독립 핫스왑, 바닐라 복구, 선택 화면 미니 프리뷰 및 멀티플레이어 격리를 지원합니다.

## 설치 방법

1. **Steam 창작마당 (권장)**: [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603)에서 구독하세요.
2. **수동 설치**: [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases)에서 최신 `WhiteDragonDefect-v1.1.1.zip`을 받아 압축을 푼 뒤 `WhiteDragonDefect` 폴더를 게임 루트의 `mods/` 폴더(`Slay the Spire 2/mods/WhiteDragonDefect/`)에 복사합니다.
3. 게임을 실행하면 바로 적용됩니다. **Sts2SkinManager** 또는 **STS2-SkinChanger**를 사용 중이라면 게임 내에서 자유롭게 전환할 수 있습니다.

## 빌드 안내

- 환경: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck`, 게임 디렉터리 `data_sts2_windows_x86_64/`.
- `.pck`, `preview.png`, `src/CardPortraitCatalog.cs` 생성:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- DLL 빌드:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> 참고: 시각 효과만 변경하는 모드이며 AIGC 콘텐츠가 포함되어 있습니다. 현재 버전 `v1.1.1` (`v0.111.x` 실기 검증 완료).
