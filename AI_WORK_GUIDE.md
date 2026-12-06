# AI_WORK_GUIDE.md — RimMoreMinerals

> **작업 시작 전 필독:** 이 문서와 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 모두 읽는다.
>
> 공통 환경·경로·빌드·버전·커밋·CHANGELOG 규칙은 베이스 README가 원본이다. 여기에 복사하거나 별도 규칙으로 중복 관리하지 않는다.

## 1. 프로젝트 개요

- 모드 이름: RimMoreMinerals
- PackageId: \`Antonio.MineraisEMeteoros\` — 기존 설정 및 세이브 호환성을 위해 변경 금지
- 어셈블리 이름: \`MineraisEMeteoros\`
- 네임스페이스: \`MineraisEMeteoros\`
- GitHub: https://github.com/RimWorldLilly/RimMoreMinerals
- 대상 게임: RimWorld 1.7 빌드 환경
- 의존성: Harmony (\`brrainz.harmony\`)
- 주요 기능: 새 지도 광맥 수량 및 광석별 상대 가중치 설정, 운석 발생 주기·광석·형태 설정

## 2. 주요 파일

| 경로 | 역할 |
|---|---|
| \`Source/MineraisMod.cs\` | 설정 저장·로드, 설정 UI |
| \`Source/OreWeightSettings.cs\` | 광석 Def 목록, 원본 가중치 조회, 설정값 조회 |
| \`Source/HarmonyPatches.cs\` | 광맥 수량, 광석 선택, 운석 관련 Harmony 패치 |
| \`Source/MeteoroAgendado.cs\` | 게임 단위 운석 타이머 |
| \`Languages/<언어>/Keyed/MineralsAndMeteorites.xml\` | 설정 번역 |
| \`About/About.xml\` | 모드 메타데이터 및 버전 |

## 3. 지도 광석 설정 동작

- \`Patch_QuantidadeDeMinerio\`는 \`GenStep_RocksFromGrid.GetResourceBlotchesPer10KCellsForMap\` 반환값에 전체 수량 배율을 곱한다. 1~11배이며 기본은 1.25배.
- \`Patch_PesoIndividualDosMinerios\`는 \`GenStep_ScatterLumpsMineable.ChooseThingDef\`의 후보 선택 가중치만 대체한다.
- 원본 후보 풀, \`forcedDefToScatter\`, \`maxValue\` 필터를 유지한다.
- 광석별 기본값은 Def 로드 후 \`ThingDef.building.mineableScatterCommonality\`에서 읽는다. 설정에서 수정한 값만 저장하고 미수정 항목은 원본값을 사용한다.
- 광석별 값은 상대 가중치이며 백분율이 아니다. 0은 해당 광석이 일반 지도 광석 후보에서 선택되지 않음을 뜻한다.
- \`ThingDef\` 필드는 직접 변경하지 않는다. 운석 추첨은 기존 원본 값을 사용하므로 지도 광석 설정과 독립적이다.
- 설정은 새로 생성하는 지도에만 영향을 준다.

## 4. 운석 동작

- \`MineraisStartup.AplicarModoDoMeteoro\`는 고정 주기 모드에서 \`MeteoriteImpact\` 사건 가중치를 0으로 설정한다.
- \`MeteoroAgendado\`는 GameComponent 단위 타이머로 운석을 발생시킨다.
- 항상 광석 옵션은 바닐라 운석 추첨 결과가 일반 돌인 경우 광석으로 교체한다.
- 희귀도별 모양은 십자 5개, 정사각형 9개, 별 모양 13개다.

## 5. 구현상 주의사항

- PackageId \`Antonio.MineraisEMeteoros\`, Harmony ID \`antonio.mineraisemeteoros\`, 기존 Scribe 저장 키를 유지한다.
- 광석별 가중치 저장은 DefName을 키로 한다. 다른 모드가 추가한 광석도 Def에서 동적으로 검색되어야 한다.
- 새로운 번역 키를 추가하면 영어와 한국어 파일을 함께 갱신한다.
- Harmony 패치 대상 메서드의 시그니처는 RimWorld 1.7 소스와 대조한다.
- 실제 컴파일 및 게임 테스트 전까지 호환성 검증 완료로 단정하지 않는다.
- 공통 빌드 경로 및 참조 규칙은 베이스 README를 따른다.

## 6. 현재 확인 상태

- RimWorld 1.7 소스에서 \`GenStep_ScatterLumpsMineable.ChooseThingDef()\`가 보호된 가상 메서드이며 \`forcedDefToScatter\`, \`maxValue\`, \`mineableScatterCommonality\`를 사용함을 확인했다.
- 광석별 가중치는 해당 메서드의 지도 생성 선택에만 적용하도록 구성했다.
- 1.1.3에서 가중치 패치가 원본 후보·제한 조건을 유지하도록 바닐라 메서드 본문을 대조해 수정했다.
- 실제 로컬 빌드와 게임 내 테스트는 아직 수행하지 않았다.

## 7. 이어서 작업할 때

1. 베이스 README.MD의 최신 공통 규칙을 다시 확인한다.
2. 변경 대상 Harmony 패치 메서드가 현재 게임 버전에서도 동일한지 확인한다.
3. 사용자의 RimWorld 설치 환경에서 모드 루트 \`Build.bat\`을 실행한다.
4. 광석별 가중치, 전체 광맥 수량, 운석 선택이 서로 독립적으로 동작하는지 테스트한다.
5. 기능·구조·의존성·검증 상태가 바뀌면 이 문서를 갱신한다.