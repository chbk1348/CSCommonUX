> [!CAUTION]
> **수정 금지 · 배포 금지.** 이 저장소는 공개되어 있지만 오픈소스가 아닙니다. 원저작자의 허락 없이 코드를 고치거나, 복사 · 재배포 · 다른 곳에 올리기(Steam 창작마당 포함) · 판매를 할 수 없습니다. 허락 없이 할 수 있는 일은 열람뿐입니다. → [라이선스](#-라이선스) · [LICENSE](LICENSE)

<div align="center">

# 🎨 CSModernUX 4.1.1

### 시티즈: 스카이라인 모드 공용 UI · 디자인 정본

**모드 8개가 같은 모양 · 같은 치수로 그려지게 합니다.**<br>
색 · 치수 토큰과 버튼 · 입력 칸 · 모달 · 툴바 부품을 한곳에 두고, 모드는 git 서브모듈로 가져다 씁니다.

![UX](https://img.shields.io/badge/UX-4.1.1-2ED4BF?style=for-the-badge)
![License](https://img.shields.io/badge/라이선스-수정·배포%20금지-C62828?style=for-the-badge)
![Mods](https://img.shields.io/badge/사용%20모드-8개-5CC8FF?style=for-the-badge)

![Cities: Skylines](https://img.shields.io/badge/Cities%3A%20Skylines-1.21-1F6FEB?style=flat-square)
![.NET Framework 3.5](https://img.shields.io/badge/.NET%20Framework-3.5-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Language](https://img.shields.io/badge/언어-한국어-7F8894?style=flat-square)

[라이선스](#-라이선스) · [구성](#-구성) · [사용하는 모드](#-사용하는-모드) · [부품 규격](#-부품-규격) · [변경 내역](#-변경-내역)

</div>

---

## 🚫 라이선스

**수정 금지 · 배포 금지** — [LICENSE](LICENSE)

- 오픈소스가 아닙니다. 저작권은 원저작자(chbk1348)에게 있습니다.
- 원저작자의 허락 없이 코드를 고치거나, 이를 바탕으로 2차 저작물을 만들 수 없습니다.
- 원저작자의 허락 없이 복사 · 재배포 · 다른 곳에 올리기(Steam 창작마당 포함) · 판매를 할 수 없습니다. 고친 판도 마찬가지입니다.
- 허락 없이 할 수 있는 일은 열람뿐입니다. 허락 요청은 [이슈](https://github.com/chbk1348/CSCommonUX/issues)로 남겨 주세요.
- 이전에 MIT 라이선스로 공개된 판에는 그 당시 조건이 적용됩니다.

---

## 📦 구성

이 저장소(chbk1348/CSCommonUX)가 정본입니다. 이름은 4.0 부터 CSModernUX 이고, 저장소와 서브모듈 폴더 이름은 그대로 CSCommonUX 입니다.

| 자리 | 내용 |
|---|---|
| `CSModern/Style/Colors/Tokens.cs` | 색 이름(`Pal` · `Look`). 값은 없음 |
| `CSModern/Style/Colors/Light.cs` · `Dark.cs` | 라이트 값 · 다크 값. 서로 읽지 않음 |
| `CSModern/Style/Colors/Fixed.cs` | 테마와 상관없는 색(지도 · 방송 · 전광판 · 나라 · 메달) |
| `CSModern/Style/Colors/Theme.cs` | 테마 고르기 `CSModernTheme.Use(light, palette)` 와 기본 팔레트 |
| `CSModern/Style/CSModernDesign*.cs` | 치수 토큰 `CSModernDesign` 한 벌 |
| `CSModern/UI/Components/` | IMGUI 부품. 파일 하나에 부품 하나 |
| `CSModern/UI/` | 게임 옵션 패널 · 지도 도구 독 · 대화상자 · 입력 막기 |
| `CSModern/Imgui/Draw*.cs` | 그리기 바탕(글 · 모서리 · 선 · 아이콘) |
| `CSModern/Core/` | 모드 진입 · 로그 · 설정 XML · 업데이트 내역 · Harmony · 계측 |
| `CSModern/DesignCheck.targets` | 모드 코드에 색 값이나 직접 그린 IMGUI 부품이 늘면 빌드 오류(CSC001) |
| `Tests/theme-check.ps1` | 라이트 · 다크가 모든 색을 채우는지, 글이 읽히는지 검사 |

---

## 🧩 사용하는 모드

모드 8개가 씁니다. 모두 개인 사용 / 비공개입니다.

FIA 월드 모터스포츠 챔피언십 · 올림픽 · 거버넌스 · 대중교통 · 주차장 그리기 · 지구 그리기 · City Sound Extension · 모드 허브

---

## 📐 부품 규격

### 🎯 원칙

- **카드 없음**: 화면은 제목, 내용, 구분선으로만 나눕니다. 면과 테두리는 게임 화면 위에 뜨는 것(모달 · 툴바 · 독 · 방송 카드 · 알림)과 뜻이 있는 것(고른 칸 · 상태 색 · 입력 칸)에만 씁니다.
- **설명은 꼭 필요할 때만**: 이름으로 뜻이 통하면 설명을 쓰지 않습니다. 되돌릴 수 없는 일과 조건만 한 줄로 적습니다.
- **부품은 한 벌**: 같은 일을 하는 부품을 새로 만들지 않습니다.

### 🎨 색

- 색 값은 `Style/Colors` 에만 둡니다. 부품과 모드는 이름(`Pal` · `Look`)만 씁니다.
- 라이트와 다크를 가르는 곳은 `CSModernTheme.Use` 하나입니다. 부품은 지금 테마를 묻지 않습니다.
- 새 색은 `Tokens.cs` 에 이름을, `Light.cs` 와 `Dark.cs` 에 값을 하나씩 넣습니다. 한쪽이라도 빠지면 `theme-check.ps1` 이 알려 줍니다.
- 기본 팔레트는 라이트와 다크 모두 청록입니다(`CSModernTheme.DefaultPalette`). 모드는 `Use` 에 다른 팔레트를 넘길 수 있습니다.

### 🧱 부품

| 쓰임 | 부품 |
|---|---|
| 틀 | `WindowFrame` · `WindowHead` · `PageHead` · `Section` · `Surface` · `ScrollArea` · `ScrollBar` |
| 누르기 | `Button` · `IconButton` · `TextLink` · `Fab` · `Launcher` |
| 입력 | `Textfield` · `Select` · `Segmented` · `Switch` · `Check` · `Slider` · `Stepper` · `Field` · `Tabs` |
| 줄 · 표 | `ListRow` · `RowItem` · `ShareRow` · `Table` · `Cells` · `Tile` |
| 값 · 상태 | `Kpi` · `Stat` · `Metric` · `Badge` · `Chip` · `Tag` · `StatusDot` · `StageTrack` · `ScoreBar` · `Progress` · `Meter` · `Gauge` · `EmptyState` |
| 그림 | `Chart` · `Plot` · `HBar` · `StackBar` · `Gantt` · `Calendar` · `Avatar` · `Icons` |
| 위에 뜨는 것 | `Modal` · `Dialog` · `Popover` · `Toast` · `Notice` · `Tooltip` |
| 툴바 | `Toolbar` · `SubToolBar` · `PillBar` · `DockBarPanel` · `CSModernToolbar` |
| 표지 · 방송 | `RoadSign` · `RunwaySign` · `Scoreboard` · `TrainTag` · `TyreBadge` · `Podium` · `MapPin` |

| 지도 | `MapStroke` · `Marks` · `MapLabel` |

부품을 고치면 `UxCheck.SelfCheck` 를 부르는 모드의 자체 검사도 함께 돌립니다.

### 🧭 하단 툴바 · 서브 툴바 · 독 (`CSModernUX.Toolbar` · `SubToolBar` · `Dockbar` · `SubDockBar`)

셋 다 글래스 · 그림자 없이 불투명 판(`Look.BarSurface`) + 1px 선(`Look.BarLine`)만 씁니다(치수 · 계산 · 뜯어져 나오기는 `PillBar`, 파일 `UI/Components/PillBar.cs` · `UI/CSModernToolbar.cs`). 메인 알약은 높이 64 · 안쪽 8 · 칸 48 · 반지름 = 높이/2 · 칸 사이 2이고, 안 고른 칸은 아이콘만(폭 44), 고른 칸은 모드 파스텔 채움(`Look.PastelFill` · `PastelInk`) + [아이콘 24 · 8 · 이름 14 굵게] 한 덩어리를 가운데에 두며 폭 = 24 + 8 + 글폭 + 28 입니다. 고른 칸을 옮기면 칸 폭이 부드럽게 늘고 줄며 글은 열린 만큼 나타나고, 누르면 0.96배, 안 고른 칸 호버는 옅은 알약입니다.

- `Toolbar.Bar` — 모드 창 하단(창 아래 14). 설정은 탭에서 빼 알약 오른쪽 12 에 지름 64 FAB(고르면 파스텔), 알약 + FAB 를 묶어 가운데 정렬. 스크롤 끝 안전 영역 `Toolbar.SafeH`.
- `SubToolBar.Bar` — 메인 위 12 에 높이 48 · 안쪽 8 · 칸 32(반지름 16) · 칸 폭 = 글폭 + 28(최소 64) · 칸 사이 4 · 글 13, 고른 칸 서브 파스텔(`PastelSubFill` · `PastelSubInk`). 메인 뒤(아래 가운데 기준)에서 가로 62% · 세로 55% · 아래로 68 숨어 있다 0.46초 동안 올라오며 끝에서 살짝 튕기고(투명 0.22초), 없어질 때 거꾸로 들어가며 다 나오기 전에는 클릭을 받지 않습니다. 안전 영역 `SubToolBar.SafeH`.
- `CSModernToolbar.Dockbar` — 지도 도구 독. 위에서 아래로 [도구 알약 + 오른쪽 12 FAB 줄(설정 막대 `PillBar.IconGroup` · 되돌리기 파랑 · 취소 빨강 · 확정 = 모드 파스텔 · 모드 나가기 = 판 면 + 빨강 아이콘, 맨 오른쪽)] → 12 → `SubDockBar` 옵션 막대(높이 48 · 칩 32 · 반지름 24 · 칩 사이 4, 이름 글 `PillBar.SubText` · 구분선 `SubSep`) → 12 → 안내 알약(높이 34 · 반지름 17 · 좌우 16 · 굵은 머리 + 6 + 설명, 문구의 첫 세 칸 띄움 앞이 머리). 옵션 막대는 메인 뒤에서 **아래로**(위 가운데 기준 · 숨으면 위로 68) 뜯어져 나오고, 옵션이 있는 도구끼리 바꾸면 접히지 않고 폭만 바뀝니다. 옵션 막대가 없으면 안내 알약이 메인 아래 12 로 올라옵니다. `top` 을 주면 그 높이에 붙고(주차장 · 지구 그리기), 안 주면 화면 아래에 붙어 옵션 · 안내 자리를 메인 아래에 비워 둡니다(F1 서킷 에디터 · 플레이스메이커).

파스텔 값은 `CSModernTheme.Use(light, palette)` 가 청록(정치 · 주차장) · F1 빨강 · 하늘 · 보라(지구 그리기) · 금색(올림픽) 팔레트에 맞춰 채웁니다.

### 🗺️ 지도 선 · 구역 (`CSModernUX.MapStroke` · `Marks` · `MapLabel`)

지도에 선이나 구역을 그리는 모드는 모두 이 부품만 씁니다(파일 `UI/Map/`). 색은 `Pal.MapArea`(모드 색) · `Pal.MapBad`(지우기 · 놓을 수 없음)이고 `CSModernTheme.Use` 가 채우므로 `static readonly` 로 받아 두지 않습니다.

- 직접 지정한 점과 점 사이에는 선만 보입니다. 도로를 따라 채운 중간 점에는 점 · 손잡이를 그리지 않습니다.
- 선: 그리는 중 · 가리킴 · 고름은 굵기 1, 놓은 것은 `DoneWidth` · `DoneAlpha`, 커서까지 미리보기는 `Dashes`(칸 = 굵기 × 3), 흰 테두리 1.8배. 이어진 조각은 테두리를 모두 깐 다음 본선.
- 점: 시작 = 흰 원, 마지막 · 커서 = 색 원, 가리킨 자리 = 큰 색 원, 꼭짓점 = `Vertex`, 닫는 자리 = `Close`, 고를 수 있는 자리 = `Spot`.
- 구역: 그리는 동안 `Hatch` 빗금. 이름표는 `MapLabel`(보통 흰 판 · 고름 모드 색 · 문제 색).

### 🪟 모달 (`CSModernUX.Modal`)

`Modal.Frame` 은 화면 덮개(`Look.Scrim` — 다크 검정 55% · 라이트 35%) 위 가운데 판을 그립니다: 폭 최대 560(`Modal.Place` 가 화면이 좁으면 줄이고 매번 가운데) · 모서리 14 · 불투명 면(`Look.FieldFocus`) · 1px 선(`Look.BarLine`) · 모달에만 그림자(다크 0 10 26 검정 50% · 라이트 0 8 22 검정 12%). 머리 56 = 왼쪽 20 제목 17 굵게 · 12 뒤 설명 12.5 보조색 · 오른쪽 16 지름 32 원 닫기(회색 알약 면 + X 16). 몸은 좌우 20 · 위 4 · 아래 16 · 요소 사이 12 이고, 몸 부품은 `Modal.Tabs`(알약 홈 + 고른 칸 파스텔 알약 36) · `Textfield`(알약 40) · 타일 격자(4열 · 높이 72 · 사이 8 — 칸은 `CSModernUX.Tile.In`, 반지름 20 · 고르면 파스텔 · 글 색 `Tile.Ink` · `Tile.Sub`)입니다. 발(`footer`)은 64 · `Look.Foot` 면 + 위 1px `Look.FootLine`, `Modal.FootButton` 이 오른쪽부터 [주 = 모드 파스텔 알약 40] [보통 = 회색 알약 40] 을 8 간격 · 좌우 16 으로 놓고 아이콘 + 글을 한 덩어리로 가운데 둡니다. 열 때 10 아래에서 0.18초, 닫을 때 0.14초(`CSModernAnim.Modal` · `BeginModal`, 곡선 `Modal.Ease` = cubic-bezier(.2,.8,.2,1)), 단추 눌림 0.96배. 알림 · 변경 내역 창(`CSModernDialog`)도 같은 틀을 씁니다.

### ✏️ 글 칸 (`CSModernUX.Textfield`)

`Textfield.In` 은 알약 칸입니다: 높이 40 · 반지름 = 높이/2 · 안쪽 왼쪽 16 · 오른쪽 8 · 요소 사이 4 · 글 14.5 · 그림자 없음. 바탕 `Look.Pill`(라이트 #F1F3F4 · 다크 #1B1F26), 호버는 안쪽 1px `Look.PillHoverLine`, 초점은 바탕 `Look.FieldFocus` + 안쪽 1.5px 모드 파스텔 테두리(`Look.PastelRing` — 청록 라이트 #0B4F47 · 다크 #B8EFE6, 커서도 같은 색), 잘못은 안쪽 1.5px 빨강(`Pal.Red`, 초점이어도 유지), 꺼짐은 `Look.Off` 바탕 · 글 · 단위 `OffText` · 호버/오류 테두리 없음. 호버 · 초점 전환은 0.12초. 앞 아이콘 16(Dim, 오른쪽 4), 앞뒤 단위는 값이 있을 때만 굵은 보조색, 지우기 ✕ 는 초점이고 값이 있을 때만 지름 28 원(아이콘 14 · 누름 영역 = 칸 오른쪽 끝 · 눌림 표시 없음). `Labeled` 는 위 이름 12 보조색 · 아래 도움말 12 · 높이 18(잘못이면 빨강).

### 🏷️ 옵션 패널 머리 마크

- `CSModernOptionsPanel.LogoIcon`(SVG path, viewBox 24)을 넘기면 로고 그림이 없는 모드 머리에 28px 둥근 타일 + 아이콘이 붙음. 둘 다 없으면 자리를 비움(예전 빨강 "F1" 글 제거).

---

## 📝 변경 내역

<details open>
<summary><b>UX 4.1.1 변경 (2026-12-27)</b></summary>

- **추가:** `ScrollArea.Pin` — 스크롤하는 몸통 안 사이드 패널을 제자리에 고정. 화면보다 길면 그 칸만 따로 스크롤. 몸통 휠을 직접 다루는 창은 `ScrollArea.OverPin` 이 참이면 휠을 받지 않을 것.
- **추가:** `InputBlocker.BlocksMap`(게임 UI를 숨긴 동안 지도 클릭을 막을 자리) · `InputBlocker.TakeMouse`(숨긴 동안 매 프레임 부름).
- **수정:** FPS Booster가 꺼진 `UIInput` 을 계속 돌려, 숨은 게임 메뉴가 지도 클릭을 막고 눌리던 것.

</details>

<details>
<summary><b>UX 4.1.0 변경 (2026-12-27)</b></summary>

- **지도 부품 추가:** `MapStroke`(선 · 점선 · 빗금 · 구역 · 건물 · 도로) · `Marks`(점 · 꼭짓점) · `MapLabel`(이름표). 여섯 모드의 지도 그리기를 이 부품으로 모음.
- **모드 선 색:** `Pal.MapArea` · `MapOnArea` · `MapBad` · `MapOnBad` 를 팔레트에 맞춰 채움. `MapSelect` · `MapRouteSelect` · `MapBroken` 은 이 색을 따름.
- **색 변경:** 제동판 `MapBrake150` 초록 · `MapBrake100` 주황. **추가:** `MapTorch`.
- **수정:** `TrainTag` 에 다음 역이나 승객 글이 없으면 빈 구분점이 남던 것.

</details>

<details>
<summary><b>UX 4.0.1 변경 (2026-12-23)</b></summary>

- **색 추가:** 오륜 공식 색 `Pal.RingBlue` · `RingYellow` · `RingBlack` · `RingGreen` · `RingRed`(테마와 상관없이 고정).

</details>

<details>
<summary><b>UX 4.0.0 변경 (2026-12-23)</b></summary>

- **이름:** CSCommonUX → **CSModernUX**. 네임스페이스 · 폴더 · 파일 · 형식 · 빌드 속성의 `CSCommon…` 이 모두 `CSModern…` 이 됨. 3.x(main)는 옛 이름 그대로.
- **카드 없음:** `Section` · `Surface` · `Kpi` 와 게임 옵션 패널에서 면 · 테두리 · 제목 칩을 없애고 제목과 구분선만 남김. `Surface.Flat` 과 `Flat35` 선택은 없앰.
- **부품 한 벌:** 3.0 과 3.5 로 나뉘어 있던 부품을 합치고 이름 끝의 35 를 뗌. 치수도 `CSModernDesign` 하나로 합침.
- **색 한 곳:** 색 정의를 `Style/Colors` 로 모으고 라이트와 다크를 파일로 나눔. 기본 팔레트는 청록.
- **옵션 패널:** 모드 이름 · 판 · 탭 · 항목만 남김. 긴 설명은 그리지 않음.
- **지움:** `Card` · 채팅 부품 · 어느 모드도 쓰지 않던 색과 치수. 올림픽만 쓰던 `MasterDetail` · `Bracket` 은 올림픽 모드로 옮김.
- **그대로:** 하단 툴바 · 서브 툴바 · 독의 모양. 허브 공유 키 `CSCommonUX.Hub.v1`(3.x 모드와 함께 켜도 서로 알아봄). GitHub 저장소 주소.

</details>

<details>
<summary><b>UX 3.8.10 변경 (2026-12-23)</b></summary>

- **수정:** 게임 설정 패널에 탭이 많으면 탭 줄이 패널 밖으로 나가던 문제. `Tabs.At` 의 `maxW` 를 넘으면 여백은 그대로 두고 탭 줄을 끌거나 휠로 옆으로 밀어서 봄. 고른 탭은 저절로 보이는 자리로 옴. 폭이 남는 모드는 그대로.
- **추가:** `CSCommonOptionsPanel.Flat35` 를 켜면 게임 설정 패널이 3.5 창 설정 화면 꼴(카드 없음 · 큰 제목 · 줄 64 · 3.5 부품)로 나옴. 기본은 꺼짐이라 다른 모드는 그대로 — 지금은 FIA 모드만 씀.

</details>

<details>
<summary><b>UX 3.8.9 변경 (2026-12-23)</b></summary>

- **추가:** 카드 없는 판. `Surface.Flat` 을 켜 둔 동안 카드 · 히어로 · 빈 자리 · 안쪽 칸 · KPI 칸이 면과 테두리 없이 묶음 사이 선(`Pal.DividerFlat`)만 긋고 제목은 20 굵게 나옴. 기본은 꺼짐이라 다른 모드는 그대로 — 지금은 FIA 모드 창만 씀.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.9 로.

</details>

<details>
<summary><b>UX 3.8.8 변경 (2026-12-23)</b></summary>

- **추가:** 하단 툴바가 모든 탭의 이름을 늘 보이는 선택 인자. `Toolbar.Bar` 의 `named`, `Toolbar.BackFab` 의 `names`, `PillBar.Cell` 의 `named`. 칸 폭이 고정이라 탭을 바꿔도 버튼 자리가 그대로임. 기본값은 예전 동작이고 지금은 FIA 모드만 씀.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.8 로.

</details>

<details>
<summary><b>UX 3.8.7 변경 (2026-12-22)</b></summary>

- **고침:** 설정 패널을 제자리에서 다시 지으면(`KeepPlaceOnRebuild`) 스크롤이 맨 위로 올라가던 문제. 새 탭이 스크롤 자리와 함께 내용 높이도 이어받음 — 지금은 사운드 모드만 씀.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.7 로.

</details>

<details>
<summary><b>UX 3.8.6 변경 (2026-12-21)</b></summary>

- **토큰 추가:** `Pal.MapRouteSelect` (시민 경주 지도 고른 경로 테두리, 금색 #FFD166) · `Pal.MapRouteFinish` (결승 표식 · 이름표, 흰색 #FFFFFF). 값은 `MapSelect` · `MapHandle` 와 같고 쓰임만 따로 이름을 둠 — 보이는 색은 그대로.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.6 로.

</details>

<details>
<summary><b>UX 3.8.5 변경 (2026-12-21)</b></summary>

- **폐기한 모드 토큰 정리(지움):** 날씨 / 기후(기상청) 모드를 그만 만들어 그 모드만 쓰던 값을 뺌 — `Pal.RadarInk` · `RadarSub` · `RadarLive` · `RadarWarn` · `RadarStreak` (레이더 밝은 지도 색) · `Look.SkyHeroFill`. 하늘 팔레트 · `Look.SkySubFill` 은 다른 모드가 써서 그대로.
- **문구:** 기상청 모드를 말하던 주석 · 사용하는 모드 표 · 팔레트 설명을 고침.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.5 로.

</details>

<details>
<summary><b>UX 3.8.4 변경 (2026-12-20)</b></summary>

- **올림픽 3.0 보드에 맞춤(고침):** 보기 칩 글 `ViewChipFont` 12 → 12.5 · 배지 좌우 `Badge.PadX` 12 → 10(배지 폭 4 줄어듦) · 나라 코드 칸 글 `Section.CodeFont` 12 → 11. 세 부품을 쓰는 모든 모드에서 해당 글 · 폭이 조금 달라짐.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.4 로.

</details>

<details>
<summary><b>UX 3.8.3 변경 (2026-12-20)</b></summary>

- **폐기한 모드 토큰 정리(지움):** 프로야구 리그 · 콘서트 모드를 그만 만들어 그 모드만 쓰던 값을 뺌 — 팔레트 `CSCommonPalette.Green`(야구 초록), 팀 · 볼카운트 색 `Pal.Ball*`, 공연 · 예매 사이트 · 의향서 색 `Pal.Concert*` · `Pal.Site*` · `Pal.Letter*`, 야구 화면 치수(`CSCommonDesign` 의 일정 · 경기 · 기록 · 알림 칸 — 거버넌스 · 대중교통이 쓰는 `TableRowH` · `CompareRowH` · `CrowdChartH` · `SettingRowH` 는 같은 값으로 남김), 공연 그림 부품 `Concert`. 다른 모드가 쓰던 이름은 없음(팬챗 색 `Pal.Chat*` 은 F1 · 거버넌스가 써서 그대로).
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.3 으로.

</details>

<details>
<summary><b>UX 3.8.2 변경 (2026-11-29)</b></summary>

- **긴 고르기 목록 스크롤(고침):** `Select` 펼친 목록이 `CSCommonDesign.MenuMaxRows`(8줄) · 화면 남은 자리까지만 보이고 넘치면 휠로 굴림. 목록 위 휠은 목록이 먹어 뒤 창 · 지도가 같이 움직이지 않음 · 열 때 고른 줄이 보이게 시작 · 넘칠 때만 오른쪽 `ScrollBar` 막대. 아래 자리가 모자라면 위 · 아래 중 넓은 쪽으로 폄. `Select35` 도 같은 목록이라 함께 고쳐짐. 시그니처 · 색은 그대로.
- **목록 막대 끌기(추가):** 펼친 목록의 스크롤 막대를 `ScrollBar.Handle` 로 잡아 끌거나 길을 누를 수 있음(`ScrollArea` 와 같음) — 끄는 동안 줄 누름 · 목록 닫힘 · 뒤 창으로 누름이 새지 않음. 넘칠 때 줄 칸 위아래 여백을 둥근 모서리 깊이(반지름 · 여백으로 계산)로 맞춰, 반쯤 굴린 고른 줄 바탕이 모서리 밖으로 나가지 않음.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.2 로.

</details>

<details>
<summary><b>UX 3.8.1 변경 (2026-11-28)</b></summary>

- **토스트 앞 판 등록(고침):** `Toast35.Flush` 가 그린 자리를 `Draw.Block` 으로 앞 판에 남기고 그 안에서 그림. 토스트 밑에 있던 창 단추 · 목록이 토스트 위 클릭 · 호버를 함께 받던 것을 막음 — 토스트 단추는 그대로 눌림. 시그니처 · 치수 · 색은 그대로.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8.1 로.

</details>

<details>
<summary><b>UX 3.8 변경 (2026-11-28)</b></summary>

- **방송 카드 토큰 · 순위 변화 칸 · 포디움 칸 · B5 결승 뒤 장면 토큰(추가만):** 위 「3.8 방송 카드 토큰」 절. 기존 부품 · 토큰 · 시그니처는 그대로라 다른 모드 화면은 바뀌지 않음.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.8 로.

</details>

<details>
<summary><b>UX 3.7 변경 (2026-11-28)</b></summary>

- **탭 토큰 · 꼴 모음(추가만):** 위 「3.7 탭 토큰 · 꼴 모음」 절. 기존 부품 · 토큰 · 시그니처는 그대로라 다른 모드 화면은 바뀌지 않음.
- **넣지 않음:** `Menu35`(펼친 목록 3.5) — 캔버스 규격이 없어 다음으로 미룸(지금은 3.0 `Select` 목록).
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.7 로.

</details>

<details>
<summary><b>UX 3.6 변경 (2026-11-27)</b></summary>

- **탭 부품 추가(추가만):** 위 「3.6 탭 부품」 절. 3.0 · 3.1 부품 · 토큰은 그대로라 다른 모드 화면은 바뀌지 않음. `CSCommonToolbar` 에는 3.5 툴팁 등록(`Tip35`)과 그리기 분기만 더함 — 기존 `Tip` 은 그대로.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.6 으로.

</details>

<details>
<summary><b>UX 3.5.2 변경 (2026-11-27)</b></summary>

- **창 틀 호버 · 누름(추가만):** `WindowFrame35.Close` · `Series` 안 고른 칸에 마우스를 올리면 놓인 면보다 한 단 밝은 면(`Surface.Raise` — 새 색 토큰 없음), 누르면 0.97배.
- **자가 검사:** 호버 면 한 칸 더함(29칸).
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.5.2 로.

</details>

<details open>
<summary><b>UX 3.5.1 변경 (2026-11-27)</b></summary>

- **창 틀 3.5 추가(추가만):** `WindowFrame35`(창 판 · 몸 · 머리 · 시리즈 전환 칸 · 닫기) · `Chip35`(상태 칩) · `CSCommonDesign35` 창 머리 · 닫기 · 시리즈 칸 · 칩 치수. 3.0 `WindowHead` · `Panel` · `Segmented` 와 3.1 툴바는 그대로라 다른 모드 화면은 바뀌지 않음.
- **자가 검사:** 창 틀 몸 칸 · 툴바 안전 영역 한 칸 더함(28칸).
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.5.1 로.

</details>

<details open>
<summary><b>UX 3.5 변경 (2026-11-27)</b></summary>

- **3.5 토큰 · 부품 추가(추가만):** 위 「3.5 토큰 · 부품」 절. 새 파일만 더하고 `Pal` · `Icons` 선언에 `partial` 한 단어씩, `CSCommon.projitems` 에 새 파일 줄만 더함 — 3.0 · 3.1 부품 · 툴바는 그대로라 모드는 서브모듈을 올려도 화면이 바뀌지 않음.
- **판:** 설정 패널 머리 · 켜짐 로그의 CSCommonUX 판을 3.5 로.

</details>

<details open>
<summary><b>UX 3.0 변경 (2026-11-15)</b></summary>

- **상세 화면 뒤로 FAB:** `Toolbar.BackFab` — 탭 메인에서 들어가는 상세 화면의 하단 툴바 왼쪽 뒤로가기 원 버튼(올림픽에서 쓰던 계산을 공용으로). 툴팁은 돌아갈 탭 이름.
- **곡선 그리기:** `Draw.Curve` + `CSCommonDesign.CurveSteps` — 점 사이 가운데를 조절점으로 쓰는 부드러운 선 그래프.
- **입력 칸 단축키 막기:** `Draw.Field` · `InputBlocker` — 글 칸에 초점이 있으면 게임 단축키 · 카메라 키를 막음.
- **야구 토큰:** `CSCommonPalette.Green`(라이트 · 야구 초록) · 팀 색 `Pal.Ball*` · 볼카운트 색 · 화면 치수 토큰. 추가만 — 기존 이름 · 값은 그대로.

</details>

<details>
<summary><b>UX 3.0 변경 (2026-11-11)</b></summary>

- **성능:** `Draw.TextWidth` · `TextHeight` 캐시(`widthCache` · `heightCache`), 아이콘 · 말줄임 캐시 키를 `TextKey` 로, `Draw.Field` GUIStyle 캐시(`fieldStyles`). 모드 사본 9곳에 같이 반영.
- **툴바:** `DockTool` 툴팁 문자열을 마우스를 올렸을 때만 조립. `Fab` · `SubChip` · `IconGroup` 애니메이션 키를 자리와 무관하게 바꿔 `slots` · `presses` 가 계속 커지지 않게 함. 네임스페이스 `CSCommon.PillBar` → `CSCommonUX.PillBar`.
- **Section:** 제목 칩과 본문 사이 `HeadGap` 6 → 8, 칩 오른쪽 안쪽 `ChipPadR` 14 → 16. 옵션 패널의 부연 설명(`desc`)은 제목 줄 맨 오른쪽 회색 보조 알약으로 옮김(제목이 없을 때만 본문에 그림).
- **입력:** 마우스 뗌 판정 한 프레임 늦춤(`releaseFrame`), `Hover` 가 잘린 영역(`visible`)까지 봄.
- **토큰 추가(2026-11-13, F1 3.0 보드):** `Look.HeroLine`(히어로 1px 선) · `Look.SeriesYellow*` · `Look.SeriesBlue*`(Fill · Ink · Hero · HeroLine — 팔레트와 상관없는 노랑 · 파랑 파스텔, 모드가 고름) · `Look.OkSubFill` · `OkSubLine`(잘됨 옅은 판, 늘 청록) · `Look.SkySubFill`(하늘 옅은 면), `Button.HCompact` 36, `Chip.View`(보기 칩 28 · 흰 면 변형, 치수 `CSCommonDesign.ViewChip*`), `Badge.Pair`(파스텔 짝을 직접 주는 상태 알약). 추가만 — 기존 이름 · 값은 그대로.
- **토큰 추가(2026-11-13, F1 4.0 레이스 · 레이더 판):** `Look.WarnSubFill` · `WarnSubLine`(경고 옅은 판 면 · 1px 선, 늘 주황 — 코션 판) · `Look.SkyHeroFill`(하늘 히어로 면, 선은 `SkySubFill` — 레이더 도착 예측) · `Look.PastelRowFill`(파스텔 줄 강조 면 — 타이밍 표 선두 줄). 추가만 — 기존 이름 · 값은 그대로.
- **토큰 추가(2026-11-13, F1 4.0 방송 연출 · 팬 · 팀 · 설정):** `Pal.Fixed*` 방송 고정색(`FixedSectorRed` · `Blue` · `Yellow` · `FixedOvertake` · `FixedBroadcastInk` · `Panel` · `Card` · `Track` · `Grid` · `GridGlow`, 지구 `FixedGlobeSeaDeep` · `Sea` · `Land` · `Space` · `SpaceGlow` · `Halo` — 테마와 상관없음) · `Pal.CatRed` · `CatViolet` · `CatBlue` · `CatTeal`(분류 색 넷, 라이트 값 따로) · `Look.PastelPickFill` · `PastelPickLine`(파스텔 고른 칸 면 · 선) · `Look.MeterTrack`(값 막대 홈) · `CSCommonDesign.ChartDimAlpha` 0.75(차트 선 흐림). 추가만 — 기존 이름 · 값은 그대로.
- **글 넘침 안전망(2026-11-14):** 한 줄 글(`Draw.Text` · `TextFit` · `TextBrand` · `TextWide`)이 칸보다 길면 칸 밖으로 넘치거나 잘리지 않게 `CSCommonDesign.FontSqueezeMin` 9 까지 줄임(예전엔 `TextFit` 하한에서 칸 밖으로 넘쳐 그림). 하한(`FontMin`) 아래로 줄면 자세한 로그에 칸 · 문구를 고칠 곳으로 남김. 설정 패널 정보 줄은 배지 몫만큼 이름 글 폭을 줄여 값이 이름과 겹치지 않음.
- **허브 공유(2026-11-12):** 모드 허브가 AppDomain 데이터(`CSCommonUX.Hub.v1`)에 표를 올리면 `InputBlocker` 패널을 허브가 한 벌만 깔고(`Host` · `HostFrame`, 모드는 판 칸만 올림), `Draw.Begin` 이 그린 순서를 남겨 위에 그려진 다른 모드 칸 안에서는 `Hover` · `UnderOverlay` 가 받지 않음. 허브가 없으면 예전처럼 모드 혼자.
- **서브 툴바 다시 나타남 고침(2026-11-12):** 한 틀이 길어 0.25초 넘게 안 불렸어도 바로 앞 틀에 불렸으면 뜯어져 나오기 · 등장을 처음부터 다시 하지 않음.
- **Stepper · Badge(2026-11-12):** `Stepper.In` 에 `enabled`(잠금) · `canMinus` · `canPlus`(끝값), `Badge.At` 에 `dot`(상태 점 6) · `minW`(최소 폭). 기본값 = 예전 동작.
- **설정 패널 진행 막대(2026-11-13):** `CSCommonSection.Progress` — 막대 + 오른쪽 글, 일하는 동안 앞에 스피너, 다른 스레드가 올리는 값도 그릴 때마다 읽음.
- **코드 칩 국기 · 지도 표식(2026-11-14):** `Section.CodeFlag`(코드 → 국기 그림)를 주면 [국기 + 코드] 칩, 폭은 가장 넓은 코드 기준(`Section.CodeSpan`). `Pal.MapTag` · `MapTagInk` · `MapTagSub` · `MapTagShadow` — 게임 화면 위 흰 표식. 확장점이 없으면 예전 그대로.
- **공통 부품:** `InputBlocker`(모드 7벌 → 1벌, `Begin(모드 이름)` · 값 바뀔 때만 대입 · 맨 앞은 보일 때와 30틀마다 · `At`), `FontPatch`(F1에서 옮김, 글꼴 재빌드 알림 스택 넘침 · 프리징 방지, 여러 모드가 켜져도 한 번만 붙음), `PerfWatch`(할당 없는 계측, N초 평균 · 최대, 50ms 즉시, 로그 함수 `PerfWatch.Log` 바꿔 끼움), `Scan`(건물 전수 스캔 공유 · 프레임 분할 · 구독, 모드 컨트롤러 Update 에서 `Scan.Tick()`, 자가 검사 포함).

</details>

<details>
<summary><b>UX 1.3 변경 (2026-11-10)</b></summary>

Dockbar 정리 · Section 접기 제거 · TextPill · RoundBottom · Draw.Block · Select 닫힘 애니메이션 · 눌림 되튐 · SubDockBar 정렬. 세부는 커밋 본문 참고.

</details>

<details>
<summary><b>UX 1.1 (B안 선명 대비)</b></summary>

- 라이트: 보조 글 8.1:1 · 흐린 글 띠 위 4.9:1, 헤어라인 #D3D7DC · 띠 #E4E7EB, 입력 칸 · 떠 있는 판 테두리 #B9BFC7
- 다크: 보조 글 9.4:1 · 흐린 글 6.6:1, 헤어라인 #343A44, 입력 칸 · 떠 있는 판 테두리 #4A515D
- 주 단추는 주 색(청록 · F1 빨강)으로 꽉 채우고 OnPrimary 글
- 단추 문구(아이콘 + 글 묶음)는 늘 칸 정가운데

</details>
