# Lilly - Infinite Storage

RimWorld 1.7용 1×1 무한 저장고 모드입니다. [Adaptive Storage Framework](https://github.com/bbradson/Adaptive-Storage-Framework)의 저장 시스템을 사용합니다.

## 기능

- **크기:** 1×1
- **허용 아이템:** 게임에서 저장 가능한 모든 아이템. 음식, 의약품, 원자재, 무기, 의류, 신체 부위 등 카테고리를 제한하지 않습니다.
- **부패 방지:** ASF의 저장 온도 확장으로 보관 아이템의 주변 온도를 -20°C 이하로 낮춥니다.
- **외부 환경 열화 방지:** 저장고의 preventDeteriorationOnTop을 활성화합니다.
- **전력 및 연료:** 필요하지 않습니다.
- **저장 UI:** ASF Contents 탭과 기본 아이템 회수 기능을 사용합니다.
- **표시:** 저장된 아이템의 맵 렌더링을 숨기고 저장고 그래픽만 표시합니다. 아이템 목록과 회수는 Contents 탭에서 할 수 있습니다.

## 보관 필터 설정

### 보관 필터 전체 자동 선택

기본값은 켜짐입니다.

- 저장고의 보관 필터가 비어 있으면 게임에서 저장 가능하다고 판단하는 모든 아이템 Def를 자동으로 허용합니다.
- 이미 아이템을 직접 선택한 필터는 덮어쓰지 않습니다.
- 기존 세이브의 필터가 비어 있는 저장고도 해당 건물이 로드될 때 자동으로 설정됩니다.
- 게임 중 옵션을 켜면 현재 맵에 있는 비어 있는 저장고 필터에도 즉시 적용됩니다.
- 옵션을 끄면 이후의 자동 전체 선택이 중단됩니다. 이미 적용된 전체 허용 상태를 자동으로 해제하지는 않습니다.

### 모드 변경 시 새 아이템 자동 추가

기본값은 켜짐입니다.

- 새 모드 또는 DLC를 활성화하거나 기존 모드를 업데이트해 새로운 저장 가능 ThingDef가 추가되면 이를 감지합니다.
- 기존 무한 저장고의 필터에 새로 추가된 아이템 Def와 설정 가능한 특수 필터만 허용합니다.
- 이전부터 있던 아이템 선택 및 거부 설정은 그대로 유지합니다.
- 모드를 비활성화해 사라진 아이템을 저장고 필터에서 자동으로 제거하지는 않습니다.
- 새 Def 목록은 설정 파일에 저장되며, 저장고가 로드되거나 새 저장고가 배치될 때 반영됩니다.

## 용량에 관한 정확한 설명

저장 셀의 maxItemsInCell을 2147483647로 설정합니다. 이는 셀당 허용 스택 수를 32비트 부호 있는 정수의 최대값으로 설정한다는 뜻입니다. 수학적으로 무한한 값은 아니며, 실제 한계는 메모리와 게임 엔진의 자료구조에 의해 결정됩니다. 각 아이템의 개별 스택 크기는 해당 ThingDef의 stackLimit을 따릅니다.

## 건설

- **연구:** 필요하지 않음
- **재료:** 강철 1개, 우주 부품 1개
- **작업량:** 1,000

## 필수 모드

- [Adaptive Storage Framework](https://github.com/bbradson/Adaptive-Storage-Framework) - RimWorld 1.7 호환 버전 필요
- Harmony - ASF 및 필터 초기화 패치의 필수 의존성

## 구현 방식

건물은 AdaptiveStorageMinifiableBase를 상속하고 AdaptiveStorage.ThingClass를 사용합니다. 저장 목록, 등록, 회수, Contents 탭을 별도 구현하거나 대체하지 않습니다.

ASF AdaptiveStorage.Extension.temperature를 사용합니다.

- coolingOffset = 1000
- coolingMin = -20
- requiresPower = false
- requiresSwitchOn = false
- requiresFuel = false

전체 필터 자동 선택은 게임의 ThingFilter.SetAllowAll(null, false)를 사용합니다. 새 아이템 자동 추가 기능은 저장 가능 ThingDef 및 설정 가능한 SpecialThingFilterDef의 DefName과 소속 모드 ID를 기록해 이전 실행과 비교합니다.

시각적으로 많은 아이템을 한 칸에 겹쳐 그리지 않도록 AdaptiveStorage.GraphicsDef의 showContainedItems를 끕니다. 저장 데이터나 Contents 탭에는 영향을 주지 않습니다.

## 제한 및 주의

- '모든 아이템'은 게임에서 저장 가능한 아이템을 의미합니다. Pawn, 건물, 지형 등 저장 대상으로 설계되지 않은 Thing까지 저장하는 기능은 아닙니다.
- 저장 용량은 사실상 매우 크지만 실제 무한은 아닙니다. 수많은 개별 Thing을 보관하면 세이브 크기와 메모리 사용량이 증가합니다.
- 이 저장고의 온도 제어는 저장된 Thing의 AmbientTemperature를 ASF 방식으로 낮춥니다. 별도의 게임 내 환경 효과나 모드별 자체 부패 로직까지 모두 비활성화한다고 보장하지는 않습니다.
- 실제 게임에서 새 저장고 배치, 모드 업데이트 후 새 아이템 자동 추가, 저장/불러오기 및 음식 부패를 검증해야 합니다.

## 개발 및 검증

- Source/Mod.csproj는 RimWorld 1.7 참조 DLL과 Harmony를 사용해 Assemblies/Lilly.InfiniteStorage.dll을 생성합니다.
- Build.bat는 로컬 RimWorld 설치 경로를 기준으로 Release 빌드를 수행합니다.
- GitHub Actions는 RimWorldModBase/dll 참조 DLL을 사용해 Windows에서 빌드하고 생성된 어셈블리를 Assemblies/에 커밋합니다.
- Validate.bat는 XML 및 필수 소스 설정만 검사하며 빌드나 파일 수정을 수행하지 않습니다.
