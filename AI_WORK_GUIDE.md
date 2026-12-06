# AI_WORK_GUIDE.md — RimMoreMinerals

> **작업 시작 전 필독:** 이 문서와 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 모두 읽는다.
>
> 공통 환경·경로·빌드·버전·커밋·CHANGELOG 규칙은 베이스 README가 원본이다. 여기에 복사하거나 별도 규칙으로 중복 관리하지 않는다.

## 1. 프로젝트 개요

- 모드 이름: RimMoreMinerals
- PackageId: `Antonio.MineraisEMeteoros` — 기존 설정 및 세이브 호환성을 위해 변경 금지
- 어셈블리 이름: `MineraisEMeteoros`
- 네임스페이스: `MineraisEMeteoros`
- GitHub: https://github.com/RimWorldLilly/RimMoreMinerals
- 대상 게임: RimWorld 1.7 빌드 환경
- 의존성: Harmony (`brrainz.harmony`)
- 주요 기능: 새로 생성하는 지도에서 광맥 생성량 조절(기본 +25%, 최대 +1000%), 운석 발생 주기 및 운석의 광석·형태 설정

## 2. 주요 파일

| 경로 | 역할 |
|---|---|
| `Source/MineraisMod.cs` | 모드 설정 저장·로드, 설정 UI, 설정 접근자 |
| `Source/HarmonyPatches.cs` | 시작 시 Harmony 패치, 광석 생성량·운석 광석·운석 형태 패치 |
| `Source/MeteoroAgendado.cs` | 게임 단위 운석 타이머 및 운석 사건 실행 |
| `Source/MineraisEMeteoros.csproj` | .NET 10 프로젝트와 RimWorld/Harmony 참조 |
| `Build.bat` | 모드 루트에서 실행하는 Release 빌드 |
| `Languages/<언어>/Keyed/MineralsAndMeteorites.xml` | 설정 화면 번역 |
| `About/About.xml` | 모드 메타데이터, PackageId, 버전, 지원 게임 버전 |
| `Assemblies/MineraisEMeteoros.dll` | 게임에서 로드하는 빌드 결과물 |

## 3. 기능 동작

### 지도 광석 생성량

- `Patch_QuantidadeDeMinerio`가 `GenStep_RocksFromGrid.GetResourceBlotchesPer10KCellsForMap` 반환값에 설정 배율을 곱한다.
- 이미 생성된 지도에는 적용되지 않는다.
- 기본 배율은 1.25배(+25%)이며 설정 UI에서 1~11배 범위로 조절한다. 최댓값 11배는 바닐라 기준 광석 생성량 +1000%를 의미한다.

### 운석 발생 주기

- `MineraisStartup.AplicarModoDoMeteoro`가 주기 모드에서 `MeteoriteImpact`의 기본 사건 가중치를 0으로 설정한다.
- `MeteoroAgendado`는 GameComponent 단위 타이머로 운석을 발생시킨다. 여러 정착지가 있어도 게임 전체에서 하나의 타이머를 사용한다.
- 기본 간격은 15~30일이며 설정 변경 시 진행 중인 타이머를 조정한다.
- 주기 모드를 끄면 원래 사건 가중치로 복원한다.

### 운석 광석 및 형태

- 항상 광석 옵션이 켜져 있으면 바닐라 추첨 결과가 일반 돌인 경우 광석을 다시 추첨한다.
- 광석은 게임의 `nonSmoothedMineables` 후보에서 `mineableScatterCommonality` 가중치로 선택한다.
- 희귀도별 모양은 십자 5개, 정사각형 9개, 별 모양 13개다. 설정으로 끌 수 있으며 일치 모양 확률도 조절할 수 있다.

## 4. 번역

- 영어 원본 키 파일: `Languages/English/Keyed/MineralsAndMeteorites.xml`
- 한국어 번역: `Languages/Korean/Keyed/MineralsAndMeteorites.xml`
- 현재 한국어 파일은 설정 화면의 15개 키를 포함한다. C#에서 사용하는 `MEM_*` 키와 번역 파일을 함께 유지한다.
- 설정 항목을 추가·삭제·변경하면 영어와 한국어 키를 대조하고, 다른 기존 언어 파일도 누락 키가 없는지 확인한다.
- 번역 키 이름은 임의로 바꾸지 않는다. 코드의 `Translate()` 호출과 XML 키가 정확히 일치해야 한다.

## 5. 구현상 주의사항

- PackageId `Antonio.MineraisEMeteoros`, Harmony ID `antonio.mineraisemeteoros`, 기존 Scribe 저장 키는 호환성을 위해 변경하지 않는다.
- 기능을 수정하기 전에 기존 저장 데이터와 진행 중인 세이브에서의 동작을 보존한다.
- 운석은 바닐라 Incident Worker를 호출한다. 운석 생성 자체를 별도 구현으로 대체하지 않는다.
- Harmony 패치 대상 메서드의 시그니처는 게임 버전 변경 시 반드시 확인한다.
- 저장소에 포함된 DLL은 기존 릴리스 산출물일 수 있다. 소스 변경 후에는 1.7 게임 DLL을 사용해 실제 빌드하고 게임에서 로드 테스트하기 전까지 1.7 호환을 검증 완료로 단정하지 않는다.
- 로컬 RimWorld 경로를 추측하거나 개인 드라이브 문자로 하드코딩하지 않는다. 공통 경로 규칙은 베이스 README를 따른다.

## 6. 현재 확인 상태

- 한국어 번역 파일이 이미 존재하며 설정 키와 대응한다.
- C# 소스는 세 파일로 구성되어 있다.
- 저장소에는 기존 `Assemblies/MineraisEMeteoros.dll`이 포함되어 있다.
- 1.7용 프로젝트 파일과 Build.bat은 베이스 템플릿 규칙에 맞춰 구성했다.
- 이 변경 작업에서는 로컬 게임 DLL에 접근할 수 없어 실제 컴파일 및 게임 내 테스트는 수행하지 않았다.

## 7. 이어서 작업할 때

1. 베이스 README.MD의 최신 공통 규칙을 다시 확인한다.
2. 변경 대상 Harmony 패치 메서드가 RimWorld 1.7에서도 동일한지 확인한다.
3. 사용자의 RimWorld 1.7 설치 환경에서 루트 `Build.bat`을 실행한다.
4. 빌드 성공 후 모드 옵션, 지도 생성, 운석 주기, 운석 광석 및 형태를 각각 테스트한다.
5. 기능·구조·의존성·검증 상태가 바뀌면 이 문서를 갱신한다.
