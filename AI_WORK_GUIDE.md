# AI_WORK_GUIDE.md — Shuttle & Pod Settings

> 작업 시작 전 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 처음부터 끝까지 읽는다. 공통 빌드·경로·버전·CHANGELOG 규칙을 이 문서에 복사하지 않는다.

## 1. 프로젝트 개요

- 모드 이름: Shuttle & Pod Settings
- PackageId: `Lilly.ShuttlePodSettings`
- 저장소: https://github.com/RimWorldLilly/Shuttle-and-Pod-Settings
- 지원 버전: RimWorld 1.7
- 의존성: Harmony 3.0
- 목적: 로드된 모든 호환 셔틀·운송 포드 Def의 적재량, 발사/이동 거리, 연료 관련 수치를 모드 옵션에서 일괄 변경한다.

## 2. 현재 구현

- 제국 왕복선(ThingDefOf.Shuttle), 기타 CompShuttle 셔틀, 그 외 CompTransporter 운송기를 분류한다.
- 제국 왕복선 적재량은 기본 설정값 2,000kg이며 옵션에서 변경할 수 있다.
- 일반 셔틀(제국 왕복선 제외)과 비셔틀 운송기의 적재량은 별도 체크박스 및 수치로 관리한다.
- CompProperties_Launchable의 fixedLaunchDistanceMax, fuelPerTile, minFuelCost, cooldownTicks를 체크된 경우 일괄 변경한다.
- TransportShipDef.maxLaunchDistance는 별도 설정으로 관리한다. 이 값은 셔틀 운송선의 월드 이동/귀환 경로에 사용되므로 CompLaunchable의 발사 거리와 별개다.
- 셔틀 Def의 CompProperties_Refuelable에서 fuelCapacity, fuelConsumptionRate, fuelConsumptionPerTickInRain, autoRefuelPercent를 변경한다.
- 운송 포드의 외부 급유 시설은 ThingDef.building.hasFuelingPort가 true인 건물만 대상으로 fuelCapacity, fuelConsumptionRate, autoRefuelPercent를 변경한다.
- 체크 해제된 값은 Def 로드 완료 후 최초 캡처한 원래 값으로 복원한다.
- Harmony getter 패치는 사용자가 '퀘스트·개별 지정 적재량도 전역 설정으로 덮어쓰기'를 켠 경우에만 CompTransporter.massCapacityOverride보다 전역 용량을 우선시한다.

## 3. 핵심 파일

| 경로 | 역할 |
|---|---|
| `Source/ModSettingsData.cs` | 옵션 값 저장과 Scribe 직렬화 |
| `Source/ShuttlePodSettingsMod.cs` | 모드 등록, Harmony 시작, 설정 UI |
| `Source/DefSettingsController.cs` | Def 탐색, 원래 값 캡처/복원, 설정 적용 및 적재량 분류 |
| `Source/HarmonyPatches.cs` | CompTransporter.MassCapacity getter 패치 |
| `Languages/Korean/Keyed/ShuttlePodSettings.xml` | 한국어 설정 UI |
| `Languages/English/Keyed/ShuttlePodSettings.xml` | 영어 설정 UI |
| `About/About.xml` | 메타데이터 및 기능 설명 |

## 4. 호환성 및 주의사항

- 일반 포드 적재량은 CompTransporter를 가진 모든 비셔틀 Def를 대상으로 한다. 향후 특수 운송기가 CompTransporter를 사용하지만 포드 설정에서 제외되어야 한다는 요구가 확인되면 분류 조건을 추가한다.
- 제국 왕복선은 ThingDefOf.Shuttle을 별도 분류한다. 기타 셔틀은 CompShuttle 컴포넌트로 검색한다.
- CompProperties_Launchable 설정은 CompTransporter를 가진 Def에만 적용한다.
- 급유 시설 설정은 hasFuelingPort 플래그로 제한한다. 다른 Refuelable 건물 전체를 변경하지 않는다.
- 개별 퀘스트 질량 설정을 전역 값으로 덮어쓰는 기능은 기본 비활성이다. 퀘스트가 지정한 특별 용량을 유지하려면 끈 상태로 둔다.
- Def 원본 값은 LongEventHandler.ExecuteWhenFinished 시점에 한 번 캡처한다. 다른 모드가 Def 값을 더 늦게 동적으로 변경하는 경우에는 적용 순서 확인이 필요하다.
- 실제 게임에서 제국 왕복선 호출, 맵 셔틀, 운송 포드, 모드 추가 수송기, 퀘스트 생성 셔틀을 각각 테스트해야 한다.
- 아직 로컬 RimWorld 설치 DLL로 컴파일하거나 게임에서 실행 검증한 것은 아니다. 빌드와 플레이 테스트를 실제 수행한 후 이 문장을 갱신한다.

## 5. 최근 컴파일 수정

- `ShuttlePodSettingsMod.cs`에서 `MessageTypeDefOf`를 사용하므로 `using RimWorld;`가 필요하다. 해당 타입의 1.7 소스 네임스페이스는 `RimWorld`다.

## 6. 수정 시 확인 항목

- RimWorld 1.7의 `Assembly-CSharp.dll` API와 실제 참조 DLL을 대조한다.
- CompTransporter.MassCapacity getter 패치가 Harmony에서 정상 적용되는지 확인한다.
- Def 원본 복원 시 다른 모드의 런타임 변경을 덮는 부작용이 있는지 확인한다.
- 숫자 입력 후 적용 버튼을 누르지 않으면 현재 Def에 반영되지 않는다는 안내를 유지한다.
- 새 설정 필드를 추가하면 ModSettingsData.ExposeData, 한국어/영어 번역, UI, README, CHANGELOG를 함께 갱신한다.
