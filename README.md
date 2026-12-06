# RimMoreMinerals

**RimWorld 1.7용 빌드 환경으로 관리되는 쉬운 난이도의 편의성 모드**입니다. 지도 생성 시 광석 매장량과 광석별 출현 가중치를 조절하고, 운석 발생 주기와 운석의 광석·형태를 설정할 수 있습니다.

기존 PackageId \`Antonio.MineraisEMeteoros\`는 설정 호환성을 위해 유지합니다.

## 기능

### 지도 광석 생성 — 새로 생성되는 지도에만 적용

| 기능 | 효과 | 기본값 |
|---|---|---|
| 지도 광석 증가 | 광맥 전체 개수를 늘림. 광석 종류별 상대 비율과 지형별 차이는 유지 | +25% (최대 +1000%) |
| 광석별 가중치 | 각 광석의 원본 \`mineableScatterCommonality\` 값을 불러와 직접 편집 | 게임/활성 모드의 원본값 |

광석별 가중치는 백분율이 아니라 광석 선택에 사용하는 상대 가중치입니다. 예를 들어 강철 1.0, 금 0.1이라면 다른 조건이 같을 때 강철의 선택 가중치가 금의 10배입니다. 0으로 설정하면 해당 광석은 일반 지도 광석 생성에서 선택되지 않습니다.

두 설정은 서로 다른 역할을 합니다.

- **지도 광석 증가**: 전체 광맥 개수를 늘립니다.
- **광석별 가중치**: 늘어난 광맥이 어떤 광석 종류로 구성될지 비율을 바꿉니다.

광석별 값은 게임과 활성 모드에서 로드된 ThingDef의 원래 값으로 초기화됩니다. 설정을 변경해도 ThingDef 자체는 수정하지 않으며, 지도 광석 생성에만 적용됩니다. 따라서 운석의 광석 추첨이나 다른 모드의 Def 사용에는 영향을 주지 않습니다. 이미 생성된 지도에는 소급 적용되지 않습니다.

### 운석 시스템 — 진행 중인 세이브에도 적용

| 기능 | 효과 | 기본값 |
|---|---|---|
| 고정 간격 | 스토리텔러의 기타 사건 가중치 경쟁에서 운석을 제외하고 독립 타이머로 발생 | 15~30일 |
| 항상 광석 | 일반 돌 운석 대신 게임의 상대 출현 빈도에 따라 광석 운석 발생 | 켜짐 |
| 희귀도별 형태 | 광석 종류에 따라 십자 5개 / 3×3 9개 / 별 모양 13개 중 하나로 생성 | 켜짐, 일치 형태 90% |

운석 광석 추첨은 기존 게임 원본 가중치를 사용하며, 광석별 지도 생성 설정과 독립적으로 동작합니다.

## 한국어 지원

한국어 번역은 \`Languages/Korean/Keyed/MineralsAndMeteorites.xml\`에 포함되어 있습니다. 설정 화면의 항목과 설명을 한국어로 표시합니다.

## 호환성 및 의존성

- Harmony 필요: [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- PackageId: \`Antonio.MineraisEMeteoros\`
- 기존 Scribe 저장 키를 유지합니다.
- 지도 광석 선택은 RimWorld 1.7 \`GenStep_ScatterLumpsMineable.ChooseThingDef\`에 패치합니다.

## 소스 빌드

모드 루트의 \`Build.bat\`을 실행합니다. .NET SDK 10과 RimWorld 1.7 설치 파일이 필요합니다.

- 프로젝트: \`Source/MineraisEMeteoros.csproj\`
- 결과물: \`Assemblies/MineraisEMeteoros.dll\`
- RimWorld 참조: 게임 루트의 \`Assembly-CSharp.dll\`, \`UnityStubs.dll\`
- Harmony 참조: Steam Workshop \`2009463077/1.7/Assemblies/0Harmony.dll\`

경로는 모드 폴더를 기준으로 상대경로 계산하며 개인 PC의 드라이브 문자를 하드코딩하지 않습니다. 자세한 공통 규칙은 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 참고하세요.

## 라이선스

MIT. 자세한 내용은 [LICENSE](LICENSE)를 확인하세요.