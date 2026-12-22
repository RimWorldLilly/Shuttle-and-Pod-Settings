# AI_WORK_GUIDE.md — Shuttle & Pod Settings

> 작업 시작 전 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 처음부터 끝까지 읽는다. 공통 빌드·경로·버전·CHANGELOG 규칙을 이 문서에 복사하지 않는다.

## 1. 프로젝트 개요

- 모드 이름: Shuttle & Pod Settings
- PackageId: `Lilly.ShuttlePodSettings`
- 저장소: https://github.com/RimWorldLilly/Shuttle-and-Pod-Settings
- 지원 버전: RimWorld 1.7
- 의존성: Harmony 3.0
- 목적: 로드된 모든 호환 셔틀·운송 포드 Def의 적재량, 발사/이동 거리, 연료 관련 수치를 변경하고 셔틀 발사 날씨 제한 우회 및 하차 일괄 처리 옵션을 제공한다.

## 2. 현재 구현

- 제국 왕복선(ThingDefOf.Shuttle), 기타 CompShuttle 셔틀, 그 외 CompTransporter 운송기를 분류한다.
- 제국 왕복선 적재량은 기본 설정값 2,000kg이며 옵션에서 변경할 수 있다.
- 일반 셔틀(제국 왕복선 제외)과 비셔틀 운송기의 적재량은 별도 체크박스 및 수치로 관리한다.
- CompProperties_Launchable의 fixedLaunchDistanceMax, fuelPerTile, minFuelCost, cooldownTicks를 체크된 경우 일괄 변경한다.
- `CompLaunchable.CompGetGizmosExtra` Harmony postfix가 직접 목적지 발사 명령을 추가한다. 목적지 목록은 플레이어 소유 Settlement와 현재 월드의 Site를 구분해 표시하며, 1.7의 `TransportersArrivalAction_LandInSpecificCell` 및 `TransportersArrivalAction_VisitSite`로 발사·도착을 처리한다.
- `ignoreShuttleWeatherLaunchRestrictions` 옵션이 켜지면 `CompShuttle.CanLaunch`의 결과 중 현재 날씨(`WeatherDef.preventsShuttleLaunch`) 또는 활성 GameCondition(`GameConditionDef.preventShuttleLaunch`)이 직접 만든 차단만 우회한다. 조종사·적재·지붕·연료·중량·거리·쿨다운 검사는 유지한다.
- TransportShipDef.maxLaunchDistance는 별도 설정으로 관리한다. 이 값은 셔틀 운송선의 월드 이동/귀환 경로에 사용되므로 CompLaunchable의 발사 거리와 별개다.
- 셔틀 Def의 CompProperties_Refuelable에서 fuelCapacity, fuelConsumptionRate, fuelConsumptionPerTickInRain, autoRefuelPercent를 변경한다.
- 운송 포드의 외부 급유 시설은 ThingDef.building.hasFuelingPort가 true인 건물만 대상으로 fuelCapacity, fuelConsumptionRate, autoRefuelPercent를 변경한다.
- 체크 해제된 값은 Def 로드 완료 후 최초 캡처한 원래 값으로 복원한다.
- Harmony getter 패치는 사용자가 '퀘스트·개별 지정 적재량도 전역 설정으로 덮어쓰기'를 켠 경우에만 CompTransporter.massCapacityOverride보다 전역 용량을 우선시한다.
- `unloadShuttleContentsAtOnce`가 활성화되면 `ShipJob_Unload.TickInterval`의 바닐라 하차가 실제로 하나 이상의 항목을 성공적으로 내린 직후, 같은 처리 틱에서 private `Drop()`을 반복 실행해 가능한 대상들을 연속 하차한다. 필수 탑승자 제외와 하차 우선순위는 바닐라 `Drop()`에 맡긴다.
- 하차 일괄 옵션은 기본 비활성이다. `ActiveTransporter`의 드롭 포드 `PodOpen()`은 이미 한 번의 루프에서 내용물을 배치하므로 이 패치의 대상이 아니다.

## 3. 핵심 파일

| 경로 | 역할 |
|---|---|
| `Source/ModSettingsData.cs` | 옵션 값 저장과 Scribe 직렬화 |
| `Source/ShuttlePodSettingsMod.cs` | 모드 등록, Harmony 시작, 설정 UI |
| `Source/DefSettingsController.cs` | Def 탐색, 원래 값 캡처/복원, 설정 적용 및 적재량 분류 |
| `Source/HarmonyPatches.cs` | CompTransporter.MassCapacity getter 패치 |
| `Source/ShipJobUnloadPatch.cs` | 셔틀 하차 시 동일 틱 내 일괄 하차 처리 |
| `Source/LaunchDestinationPatch.cs` | 소유 정착지 및 퀘스트 지역 목적지 목록과 직접 발사 |
| `Source/ShuttleWeatherRestrictionsPatch.cs` | 선택적 셔틀 발사 날씨·환경 제한 우회 |
| `Languages/Korean/Keyed/ShuttlePodSettings.xml` | 한국어 설정 UI |
| `Languages/English/Keyed/ShuttlePodSettings.xml` | 영어 설정 UI |
| `About/About.xml` | 메타데이터 및 기능 설명 |

## 4. 호환성 및 주의사항

- 일반 포드 적재량은 CompTransporter를 가진 모든 비셔틀 Def를 대상으로 한다. 향후 특수 운송기가 CompTransporter를 사용하지만 포드 설정에서 제외되어야 한다는 요구가 확인되면 분류 조건을 추가한다.
- 제국 왕복선은 ThingDefOf.Shuttle을 별도 분류한다. 기타 셔틀은 CompShuttle 컴포넌트로 검색한다.
- CompProperties_Launchable 설정은 CompTransporter를 가진 Def에만 적용한다.
- 하차 일괄 패치는 플레이어 셔틀의 `ShipJob_Unload`만 대상으로 한다. 드롭 포드의 `ActiveTransporter.PodOpen()`은 원래 모든 내용물을 같은 개방 처리에서 배치한다.
- 일괄 하차는 바닐라 `Drop()`의 우선순위와 제한을 유지하고, 한 번의 `Drop()`에서 실제 컨테이너 수가 줄어든 경우에만 후속 하차를 시도한다. 장소가 막혀 배치에 실패하면 루프를 중단해 무한 반복을 방지한다.
- 급유 시설 설정은 hasFuelingPort 플래그로 제한한다. 다른 Refuelable 건물 전체를 변경하지 않는다.
- 개별 퀘스트 질량 설정을 전역 값으로 덮어쓰는 기능은 기본 비활성이다. 퀘스트가 지정한 특별 용량을 유지하려면 끈 상태로 둔다.
- Def 원본 값은 LongEventHandler.ExecuteWhenFinished 시점에 한 번 캡처한다. 다른 모드가 Def 값을 더 늦게 동적으로 변경하는 경우에는 적용 순서 확인이 필요하다.
- 직접 목적지 발사는 선택 시점에도 `CanLaunch`, 그룹 최소 연료/도달 거리, 목적지 진입 조건을 다시 확인한다. 정착지는 기존 맵으로 직접 착륙하고, Site는 `PawnsArrivalModeDefOf.EdgeDrop`으로 방문한다.
- 날씨 우회 패치는 `CompShuttle.CanLaunch` getter의 반환 사유가 현재 날씨 또는 `preventShuttleLaunch` GameCondition의 라벨과 일치할 때만 성공으로 바꾼다. 그 밖의 실패 사유는 변경하지 않는다. 기본값은 비활성이다.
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
- 하차 처리 코드를 수정할 때는 `ShipJob_Unload.Drop()`의 바닐라 하차 우선순위, `droppedThings`, `dropMode`, 공간 부족 시 재시도 동작을 보존한다.


## 설정 저장 및 숫자 입력 UI

- `ModSettingsData.ExposeData()`는 숫자값과 체크 상태를 모두 `Scribe_Values.Look`로 저장한다.
- `ShuttlePodSettingsMod` 생성자에서 `GetSettings<ModSettingsData>()` 호출 직후 숫자 입력 버퍼를 반드시 Data의 로드된 값으로 초기화한다. 버퍼가 코드의 기본 문자열(예: "2000")로 남으면 저장된 숫자값이 있어도 설정창에 기본값처럼 표시되며, 사용자가 필드를 편집할 때 저장값을 덮어쓸 수 있다.
- 숫자 입력 또는 체크 상태를 변경한 뒤 '변경 사항 적용'을 누르면 `DefSettingsController.ApplyCurrentSettings()` 다음에 반드시 `WriteSettings()`를 호출해 설정 파일에 기록한다.
- RimWorld의 `Mod.GetSettings<T>()` 설정은 세이브별 저장이 아니라 게임의 모드 설정 파일에 저장된다. 문서에서 세이브별이라고 설명하지 않는다.
- 모드 목록 아이콘은 `About/About.xml`의 `<modIconPath>Lilly_64</modIconPath>`를 사용한다. 실제 텍스처는 `Textures/Lilly_64.png`에 포함하고, `Textures/` 접두사나 `.png` 확장자를 `modIconPath`에 붙이지 않는다. `Lilly-Custom-Gene`의 About 설정을 기준으로 유지한다.