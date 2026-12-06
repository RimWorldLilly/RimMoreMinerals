# AI_WORK_GUIDE.md — RimMoreMinerals

> **작업 시작 전 필독:** 이 문서와 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 모두 읽는다.
>
> 공통 환경·경로·빌드·버전·커밋·CHANGELOG 규칙은 베이스 README가 원본이다. 이 문서에 공통 규칙을 복사하지 않는다.

## 1. 프로젝트 정보

- 모드: RimMoreMinerals
- PackageId: `Antonio.MineraisEMeteoros` — 변경 금지
- 어셈블리: `MineraisEMeteoros`
- 네임스페이스: `MineraisEMeteoros`
- Harmony ID: `antonio.mineraisemeteoros`
- Harmony 의존성: `brrainz.harmony`
- 저장소: https://github.com/RimWorldLilly/RimMoreMinerals
- 소스 빌드 기준: RimWorld 1.7, .NET 10
- About 지원 버전 표기: 1.6, 1.7 (각 버전의 실제 빌드·게임 테스트 상태를 별도로 확인할 것)

## 2. 주요 파일

| 파일 | 책임 |
|---|---|
| `Source/MineraisMod.cs` | 설정 저장/로드, 옵션 UI |
| `Source/OreWeightSettings.cs` | 광산물 Def 목록, 원본/사용자 가중치 조회 |
| `Source/HarmonyPatches.cs` | 광맥 개수, 광석 선택, 운석 Def/형태 패치 |
| `Source/MeteoroAgendado.cs` | GameComponent 단위 운석 타이머 |
| `Languages/<언어>/Keyed/MineralsAndMeteorites.xml` | 10개 언어 설정 번역 |
| `About/About.xml` | PackageId, 지원 버전, 플레이어용 소개 |
| `README.md` | 플레이어용 상세 설명 |
| `CHANGELOG.txt`, `CHANGELOG.md` | 변경 이력 |
| `PUBLISHING.md` | 배포 체크리스트 |

## 3. 지도 광맥 개수 배율

- `Patch_QuantidadeDeMinerio`가 `GenStep_RocksFromGrid.GetResourceBlotchesPer10KCellsForMap(Map)`의 반환값에 `MineraisSettings.MultiplicadorMinerio`를 곱한다.
- 설정 범위는 1~11배, 기본값은 1.25배. UI 표시는 `(배율 - 1) * 100`이므로 11배는 +1000%다.
- 이 값은 광맥 배치 횟수의 기준인 10,000셀당 광맥 수를 조정한다. 광맥 하나의 크기나 채굴량을 직접 바꾸지 않는다.
- 지형별 기본값(평지 4, 작은 언덕 8, 큰 언덕 11, 산악 15, 험준한 산악 16)을 바탕으로 동작한다.
- 새로 생성하는 지도에만 반영된다. `GenStep_RocksFromGrid`의 `overrideBlotchesPer10kCells`를 다른 코드가 지정하면 그 override가 반환값 배율 적용 뒤 생성 단계에서 덮어쓸 수 있으므로 별도 호환성 검토가 필요하다.

## 4. 광석별 출현 가중치

- 바닐라 `GenStep_ScatterLumpsMineable.ChooseThingDef()`는 `DefDatabase<ThingDef>.AllDefs`를 순회한다.
- 광산물 후보의 정의 판별은 `ThingDef.building != null && ThingDef.building.mineableThing != null`이다.
- `OreWeightSettings`는 해당 Def들의 `building.mineableScatterCommonality` 원본값을 읽고, 사용자가 실제 수정한 DefName별 값만 설정 딕셔너리에 저장한다.
- 원본값 캡처는 `LongEventHandler.ExecuteWhenFinished`에 등록하여 Def 로딩이 끝난 뒤 실행한다. 빈 Def 목록은 캐시하지 않고 다시 시도한다.
- `Patch_PesoIndividualDosMinerios`는 바닐라 `ChooseThingDef`의 핵심 선택 과정을 재현한다.
  - `forcedDefToScatter`가 있으면 즉시 그 Def를 반환한다.
  - `building == null`인 후보는 가중치 0.
  - `mineableThing.BaseMarketValue > maxValue`면 가중치 0.
  - 그 외 광산물은 `OreWeightSettings.GetWeight(defName, vanillaWeight)`를 사용한다.
  - 비광산물 후보의 원래 `mineableScatterCommonality` 값은 유지한다.
  - 마지막 선택은 바닐라와 같이 `RandomElementByWeightWithFallback(..., null)`을 사용한다.
- 이 메서드 자체에는 별도의 바이옴 후보 필터가 없다. 후보 순회나 가중치 선택을 임의로 다른 목록으로 대체하지 않는다.
- 사용자 가중치는 퍼센트가 아닌 상대 가중치다. 0은 일반 지도 광맥 생성의 해당 후보 선택을 막는다.
- 최상단 개수 배율은 배치 횟수를 바꾸고, 광석별 가중치는 각 배치의 광산물 선택 비율을 바꾼다.
- `ThingDef` 필드는 변경하지 않는다. 운석 광석 선택은 원본 가중치를 사용하므로 별개다.

### 설정 저장

- 기존 PackageId와 기존 Scribe 키를 유지한다.
- 가중치 저장 키는 `oreWeightDefNames`, `oreWeightValues`이며 DefName과 float 값의 병렬 목록이다.
- `LoadSaveMode.Saving`일 때 Scribe 목록 직렬화 전에 병렬 목록을 생성한다.
- 로드 후 `oreWeights` 딕셔너리를 재구성한다.
- 미설정 Def는 현재 Def의 원래 가중치를 사용한다. 새 모드 광석이 추가돼도 기본값으로 동작해야 한다.
- 개별 복원은 저장 딕셔너리를 비우고 UI 입력 버퍼도 비운다.

## 5. 운석 동작

- `MineraisStartup`은 `MeteoriteImpact` IncidentDef의 원래 baseChance 값을 보존한다.
- 고정 간격 옵션이 켜지면 IncidentDef의 사건 가중치를 0으로 두고 `MeteoroAgendado`가 GameComponent 단위 타이머로 15~30일 간격(기본값) 운석을 호출한다.
- 항상 광석 옵션은 바닐라 운석 추첨 결과가 일반 돌이면 `ThingSetMaker_Meteorite.nonSmoothedMineables` 안의 `isResourceRock && mineableThing != null` 후보에서 원본 `mineableScatterCommonality`로 광석을 선택한다.
- 운석의 광석 선택은 `oreWeights` 딕셔너리를 사용하지 않는다.
- 형태 패치는 5/9/13개로 수량을 조정한다. 기본 매칭 확률 90%, 나머지 10%는 다른 두 형태로 나눠 추첨한다.
- 기본 분류: 우라늄/플라스틸/금=5, 산업용 부품/은/옥=9, 강철=13. 기타 모드 광석은 mineableThing 시장 가치로 분류한다.

## 6. 번역 및 문서 유지

- 10개 언어 파일 모두 동일한 키 집합을 유지한다.
- 필수 광석 관련 키: `MEM_IndividualOreWeightsTitle`, `MEM_IndividualOreWeightsDesc`, `MEM_RestoreOreWeights`, `MEM_NoMineableDefsFound`.
- 기능·설정 설명이 바뀌면 `About/About.xml`, `README.md`, `CHANGELOG.txt`, `CHANGELOG.md`, 필요 시 `PUBLISHING.md`를 함께 갱신한다.
- 코드의 `Translate()` 키와 언어 XML 키를 정확히 일치시킨다.
- README와 About의 기능 설명은 실제 구현과 일치해야 한다. 특히 광맥 개수와 광석별 가중치를 혼동하지 않는다.

## 7. 검증 상태 및 주의사항

- RimWorld 1.7 소스와 `ChooseThingDef` 구현을 대조했다. 실제 빌드·게임 테스트 여부는 각 변경 작업에서 확인해 문서에 기록한다.
- 실제 컴파일 및 새 지도 생성 테스트 전까지 빌드 성공이나 게임 동작을 검증했다고 표현하지 않는다.
- 기존 DLL이 남아 있어도 최신 소스로 빌드된 결과라고 가정하지 않는다.
- 공통 경로 및 참조 규칙은 반드시 RimWorldModBase README를 따른다. 특히 `Assembly-CSharp.dll`은 게임 루트 기준이며 `_Data/Managed`로 경로를 바꾸지 않는다.
