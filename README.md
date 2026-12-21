# Shuttle & Pod Settings

RimWorld 1.7용 셔틀 및 운송 포드 통합 설정 모드입니다. 로드된 모드의 운송 관련 Def를 자동 탐색하고, 모드 옵션에서 적재량·발사 거리·운송선 이동 거리·연료 속성을 일괄 변경합니다.

## 주요 기능

### 적재 용량

- **제국 왕복선:** `ThingDefOf.Shuttle`을 별도로 인식합니다. 기본 옵션 값은 2,000kg입니다.
- **기타 셔틀:** `CompShuttle`을 가진 운송 Def 중 제국 왕복선(`ThingDefOf.Shuttle`)을 제외한 대상을 별도의 적재량으로 지정할 수 있습니다. 제국 왕복선은 전용 설정으로만 제어됩니다.
- **운송 포드 및 기타 운송기:** `CompTransporter`는 있지만 셔틀 컴포넌트가 없는 Def를 대상으로 별도의 적재량을 지정할 수 있습니다.
- **퀘스트/개별 용량:** 기본적으로 퀘스트가 `massCapacityOverride`로 지정한 개별 용량을 존중합니다. '퀘스트·개별 지정 적재량도 전역 설정으로 덮어쓰기'를 켜면 설정한 전역 용량이 해당 값을 무시하고 우선 적용됩니다.

적재량 설정은 Def의 `CompProperties_Transporter.massCapacity`를 변경합니다. 이미 존재하는 객체도 같은 Def 속성을 참조하므로 변경 사항이 반영됩니다. 개별 오버라이드까지 덮어쓰는 경우에는 `CompTransporter.MassCapacity` getter 패치를 사용합니다.

### 발사 및 이동 거리

- `CompProperties_Launchable.fixedLaunchDistanceMax`: 셔틀/포드의 최대 발사 거리
- `CompProperties_Launchable.fuelPerTile`: 타일당 연료 소모
- `CompProperties_Launchable.minFuelCost`: 최소 발사 연료
- `CompProperties_Launchable.cooldownTicks`: 발사 후 재사용 대기시간
- `TransportShipDef.maxLaunchDistance`: 셔틀 운송선의 월드 이동/귀환 거리

두 종류의 거리 값은 서로 다른 게임 로직에서 사용되므로 별도로 설정합니다. 거리 제한 값 `-1`은 제한 없음을 의미합니다. `0`은 사실상 이동을 막는 값이 될 수 있으므로 주의하세요.

### 셔틀 연료통

셔틀 Def에 포함된 `CompProperties_Refuelable`에 대해 다음 값을 변경할 수 있습니다.

- 최대 연료 저장량: `fuelCapacity`
- 연료 소비율: `fuelConsumptionRate`
- 비가 올 때 틱당 소비량: `fuelConsumptionPerTickInRain`
- 자동 보충 기준 비율: `autoRefuelPercent` (0~1)

기존 셔틀의 현재 연료량을 임의로 채우거나 소비하지 않습니다. 최대 저장량과 관련 규칙만 변경합니다.

### 운송 포드 급유 시설

운송 포드는 급유 포트 건물의 연료를 읽어 발사에 사용합니다. 이 모드는 모든 연료 사용 건물을 변경하지 않고, `ThingDef.building.hasFuelingPort == true`인 건물의 `CompProperties_Refuelable`만 대상으로 합니다.

변경 가능한 속성은 최대 연료 저장량, 연료 소비율, 자동 보충 기준입니다. 급유 시설이 아닌 발전기·작업대 등 다른 연료 사용 건물은 변경하지 않습니다.

### 셔틀 하차 시 일괄 하차

모드 옵션의 **셔틀 하차 시 탑승자와 화물을 한 번에 내리기**를 켜면 셔틀 운송선이 착륙한 뒤 하차할 때 가능한 탑승자와 화물을 같은 하차 처리 틱에 연속으로 내립니다. 기본 게임의 60틱 간격으로 한 개씩 내리는 흐름을 줄여, 여러 명과 많은 화물을 실은 셔틀의 하차 시간을 단축합니다.

- 기본값은 비활성화이며, 끄면 바닐라의 순차 하차 동작을 그대로 사용합니다.
- 필수 탑승자 제외 등 `ShipJob_Unload`의 기존 하차 우선순위와 조건을 유지합니다.
- 착륙 지점 주변에 배치할 공간이 부족하면 실제로 배치된 항목까지만 처리하고, 다음 하차 시도에서 이어서 처리합니다.
- 운송 포드는 바닐라에서도 내용물을 한 번의 개방 처리에서 모두 배치하므로 이 옵션의 적용 대상이 아닙니다.

## 사용 방법

1. 모드를 활성화하고 게임을 시작합니다.
2. 옵션 → 모드 설정 → **Shuttle & Pod Settings**를 엽니다.
3. 변경할 속성의 체크박스를 켭니다.
4. 오른쪽/아래 숫자 입력란에 원하는 값을 입력합니다.
5. **변경 사항 적용** 버튼을 누릅니다.

변경 사항 적용 버튼은 입력한 숫자와 체크 상태를 게임 설정 폴더의 모드 설정 파일에 저장하고 현재 로드된 Def에도 적용합니다. 저장된 옵션은 게임을 재실행해도 유지되며 특정 세이브에 종속되지 않습니다. 체크하지 않은 Def 속성은 Def 로드 완료 시 캡처한 초기값으로 복원됩니다.

## 적용 대상과 제한

- Def 자동 검색은 게임의 Def 로드가 끝난 뒤 수행합니다. 모드에서 추가한 호환 운송기에도 적용됩니다.
- 적재량 분류 우선순위는 제국 왕복선 → 기타 `CompShuttle` 셔틀 → 기타 `CompTransporter` 운송기입니다.
- 공통 발사 속성은 `CompTransporter`와 `CompProperties_Launchable`을 함께 가진 Def에 적용합니다.
- TransportShipDef의 최대 거리는 해당 Def 전체에 일괄 적용합니다.
- 셔틀 연료통 속성은 `CompShuttle`과 `CompTransporter`를 가진 Def의 Refuelable 컴포넌트에 적용합니다.
- 포드 급유 시설 설정은 `hasFuelingPort`가 지정된 건물에만 적용합니다.
- 개별 퀘스트 적재량을 덮어쓰면 특정 퀘스트가 의도한 제한이나 보너스 용량이 사라질 수 있습니다. 기본값은 비활성입니다.
- Def 원래 값은 Def 로드가 끝난 시점에 한 번 캡처합니다. 로드 이후 다른 모드가 Def를 동적으로 추가·수정하는 특수 상황은 별도 호환성 검토가 필요합니다.
- 탑승 허용 인원, 퀘스트 필수 탑승자, 파일럿 조건, 도착 연출 등 퀘스트/수송선 고유 동작은 변경하지 않습니다. 셔틀 하차 일괄 처리 옵션도 바닐라의 하차 대상 판정과 우선순위는 변경하지 않습니다.

## 개발 정보

- 대상: RimWorld 1.7
- PackageId: `Lilly.ShuttlePodSettings`
- 프로젝트: `Source/ShuttlePodSettings.csproj`
- 빌드: 저장소 루트의 `Build.bat`
- Harmony: 3.0
- 공통 빌드·경로·버전 규칙: [RimWorldModBase README](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

