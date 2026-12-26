# Lilly - Infinite Storage

RimWorld 1.7용 1×1 무한 저장고 모드입니다. [Adaptive Storage Framework](https://github.com/bbradson/Adaptive-Storage-Framework)의 저장 시스템을 그대로 사용합니다.

## 기능

- **크기:** 1×1
- **허용 아이템:** 게임에서 저장 가능한 모든 아이템. 음식, 의약품, 원자재, 무기, 의류, 신체 부위 등 카테고리를 제한하지 않습니다.
- **부패 방지:** ASF의 저장 온도 확장으로 보관 아이템의 주변 온도를 -20°C 이하로 낮춥니다.
- **외부 환경 열화 방지:** 저장고의 preventDeteriorationOnTop을 활성화합니다.
- **전력 및 연료:** 필요하지 않습니다.
- **저장 UI:** ASF Contents 탭과 기본 아이템 회수 기능을 사용합니다.
- **표시:** 저장된 아이템의 맵 렌더링을 숨기고 저장고 그래픽만 표시합니다. 아이템 목록과 회수는 Contents 탭에서 할 수 있습니다.

## 용량에 관한 정확한 설명

저장 셀의 maxItemsInCell을 2147483647로 설정합니다. 이는 셀당 허용 스택 수를 32비트 부호 있는 정수의 최대값으로 설정한다는 뜻입니다. 수학적으로 무한한 값은 아니며, 실제 한계는 메모리와 게임 엔진의 자료구조에 의해 결정됩니다. 각 아이템의 개별 스택 크기는 해당 ThingDef의 stackLimit을 따릅니다.

## 연구와 제작

- 연구: 무한 저장 기술 (Spacer, 기본 연구 비용 1,000, Multi-Analyzer 필요)
- 제작 재료: 금속 재료 20개, 강철 80개, 우주선 부품 4개
- 작업량: 2,000

## 필수 모드

- [Adaptive Storage Framework](https://github.com/bbradson/Adaptive-Storage-Framework) - RimWorld 1.7 호환 버전 필요
- Harmony - ASF의 필수 의존성

## 구현 방식

건물은 AdaptiveStorageMinifiableBase를 상속하고 AdaptiveStorage.ThingClass를 사용합니다. 저장 목록, 등록, 회수, Contents 탭을 별도 구현하거나 Harmony로 대체하지 않습니다.

ASF AdaptiveStorage.Extension.temperature를 사용합니다.

- coolingOffset = 1000
- coolingMin = -20
- requiresPower = false
- requiresSwitchOn = false
- requiresFuel = false

시각적으로 많은 아이템을 한 칸에 겹쳐 그리지 않도록 AdaptiveStorage.GraphicsDef의 showContainedItems를 끕니다. 저장 데이터나 Contents 탭에는 영향을 주지 않습니다.

## 제한 및 주의

- '모든 아이템'은 게임에서 저장 가능한 아이템을 의미합니다. Pawn, 건물, 지형 등 저장 대상으로 설계되지 않은 Thing까지 저장하는 기능은 아닙니다.
- 저장 용량은 사실상 매우 크지만 실제 무한은 아닙니다. 수많은 개별 Thing을 보관하면 세이브 크기와 메모리 사용량이 증가합니다.
- 이 저장고의 온도 제어는 저장된 Thing의 AmbientTemperature를 ASF 방식으로 낮춥니다. 별도의 게임 내 환경 효과나 모드별 자체 부패 로직까지 모두 비활성화한다고 보장하지는 않습니다.
- 게임 내 런타임 배치, 저장/불러오기, 음식 부패 검증은 실제 1.7 및 ASF 조합에서 확인해야 합니다.

## 개발 및 검증

이 저장고는 XML/Def 기반으로 ASF 클래스를 사용하는 모드이므로 별도 C# 어셈블리를 빌드하지 않습니다.

Validate.bat는 XML 파싱과 필수 Def 설정만 검사하며 빌드나 파일 수정을 수행하지 않습니다.
