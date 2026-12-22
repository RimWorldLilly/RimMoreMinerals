[AI 작업 가이드](AI_WORK_GUIDE.md) | [공통 개발 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

# RimMoreMinerals

**RimWorld 편의성 모드.** 새로 생성하는 지도의 광맥 개수와 광석별 출현 가중치, 운석 발생 주기·광석·형태를 설정할 수 있습니다.

- PackageId: `Antonio.MineraisEMeteoros` (기존 설정 및 세이브 호환성을 위해 유지)
- Harmony: `brrainz.harmony`
- 설정 위치: **옵션 → 모드 설정 → RimMoreMinerals**

## 원본 및 출처

- 원본 모드: **Rim More Minerals** — 원작자 **Antonio (antoniojmalves)** ([Nexus Mods 원본 페이지](https://www.nexusmods.com/rimworld/mods/787)).
- 이 저장소는 원작을 바탕으로 유지·개선한 버전입니다. 원작자와 원본 모드를 식별할 수 있도록 출처를 명시합니다.
- [Steam Workshop 배포 페이지](https://steamcommunity.com/sharedfiles/filedetails/?l=koreana&id=3797154955)

## 기능

### 1. 지도 광맥 개수

지도 생성 과정에서 지형별 기본 광맥 생성량에 배율을 적용합니다.

| 항목 | 값 |
|---|---:|
| 기본 배율 | 1.25배 (+25%) |
| 최소 | 1배 (바닐라 기준) |
| 최대 | 11배 (+1000%) |

이 설정은 광맥 한 덩어리의 크기나 채굴량을 바꾸는 것이 아니라, 지도에 배치하려는 광맥 수를 조절합니다. 바닐라의 지형별 기본 생성량 차이는 유지됩니다.

**새로 생성하는 지도에만 적용됩니다.** 이미 존재하는 지도에는 소급 적용되지 않습니다.

### 2. 광석별 출현 가중치

게임 및 활성 모드에서 로드된 각 광산물 Def의 원본 `mineableScatterCommonality` 값을 읽어 설정 화면에 표시합니다. 숫자를 직접 편집할 수 있고, 광석별 원래 가중치 복원 버튼으로 초기화할 수 있습니다.

가중치는 **퍼센트가 아닌 상대적인 선택 가중치**입니다. 예를 들어 강철 1.0, 금 0.1이면 같은 후보 조건에서 강철이 금보다 10배의 선택 가중치를 가집니다. 실제 출현 확률이 강철 90%, 금 10%라는 뜻은 아닙니다.

- `0`: 해당 광산물은 일반 지도 광맥 생성의 무작위 후보로 선택되지 않습니다.
- 원래 값: 게임 또는 활성 모드가 지정한 가중치 그대로 사용합니다.
- 수정값: 해당 광산물의 선택 가중치만 교체합니다.
- 다른 후보 Def, 바닐라의 `maxValue` 제한, `forcedDefToScatter` 처리는 유지합니다.
- `ThingDef` 원본 필드는 수정하지 않습니다.

### 두 지도 설정의 상호작용

두 설정은 함께 적용되지만 담당하는 기능은 서로 다릅니다.

| 설정 | 바꾸는 것 | 바꾸지 않는 것 |
|---|---|---|
| 최상단 광맥 개수 배율 | 지도에 배치할 전체 광맥 수 | 광석 종류별 상대 가중치 |
| 광석별 가중치 | 광맥으로 선택될 광석 종류의 상대 비율 | 전체 광맥 배치 횟수 |

따라서 광맥 개수를 11배로 늘린 상태에서 금 가중치를 높이면, 늘어난 광맥 배치 기회 중 금이 선택될 상대적인 비중이 높아집니다. 광석별 가중치만 높인다고 전체 광맥 수가 추가로 늘어나는 것은 아닙니다.

### 3. 운석 시스템

운석 설정은 진행 중인 세이브에도 적용됩니다.

| 설정 | 기본값 | 동작 |
|---|---|---|
| 고정 간격 | 켜짐, 15~30일 | 운석을 스토리텔러의 기타 사건 가중치 경쟁에서 제외하고 독립 타이머로 발생 |
| 운석은 항상 광석 | 켜짐 | 바닐라 추첨에서 일반 돌이 나온 경우 광석으로 교체 |
| 희귀도별 운석 형태 | 켜짐 | 광석 종류에 맞는 형태를 기본 90% 확률로 선택 |

형태 분류는 다음과 같습니다.

- 십자 5개: 우라늄, 플라스틸, 금
- 3×3 9개: 압축된 기계, 은, 옥
- 별 모양 13개: 강철
- 목록에 없는 광석은 채굴물의 기본 시장 가치를 기준으로 형태를 선택합니다.

운석 광석 추첨은 게임의 원래 가중치를 사용합니다. **지도 광석별 가중치 설정은 운석 추첨에 영향을 주지 않습니다.**

## 지원 언어

영어, 독일어, 스페인어, 프랑스어, 이탈리아어, 브라질 포르투갈어, 러시아어, 일본어, 한국어, 중국어 간체.

## 호환성 및 의존성

- Harmony 필수: [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- 기존 PackageId와 기존 설정 저장 키를 유지합니다.
- `About/About.xml`의 지원 버전 표기는 RimWorld 1.6 및 1.7입니다.
- 소스 프로젝트는 RimWorld 1.7 및 .NET 10 빌드 환경을 기준으로 구성되어 있습니다.

## 빌드

모드 루트에서 `Build.bat`을 실행합니다.

- 프로젝트: `Source/MineraisEMeteoros.csproj`
- 출력: `Assemblies/MineraisEMeteoros.dll`
- RimWorld 참조: 게임 루트의 `Assembly-CSharp.dll`, `UnityStubs.dll`
- Harmony 참조: Steam Workshop `2009463077/1.7/Assemblies/0Harmony.dll`

경로는 모드 폴더 기준 상대경로로 구성하며 개인 PC의 드라이브 문자를 하드코딩하지 않습니다. 공통 빌드 규칙은 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 참고하세요.

## 라이선스

MIT. 자세한 내용은 [LICENSE](LICENSE)를 확인하세요.