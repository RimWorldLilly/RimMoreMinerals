# RimMoreMinerals

**RimWorld 1.7용 빌드 환경으로 관리되는 쉬운 난이도의 편의성 모드**입니다. 지도 생성 시 광석 매장량을 늘리고, 운석 발생 주기와 운석의 광석·형태를 설정할 수 있습니다.

기존 PackageId `Antonio.MineraisEMeteoros`는 설정 호환성을 위해 유지합니다.

## 기능

### 지도 생성 — 새로 생성되는 지도에만 적용

| 기능 | 효과 | 기본값 |
|---|---|---|
| 지도 광석 증가 | 광석 종류별 비율과 지형별 차이는 유지하면서 광맥 수량만 증가 | +25% (최대 +1000%) |

이미 생성된 지도에는 소급 적용되지 않습니다.

### 운석 시스템 — 진행 중인 세이브에도 적용

| 기능 | 효과 | 기본값 |
|---|---|---|
| 고정 간격 | 스토리텔러의 기타 사건 가중치 경쟁에서 운석을 제외하고 독립 타이머로 발생 | 15~30일 |
| 항상 광석 | 일반 돌 운석 대신 게임의 상대 출현 빈도에 따라 광석 운석 발생 | 켜짐 |
| 희귀도별 형태 | 광석 종류에 따라 십자 5개 / 3×3 9개 / 별 모양 13개 중 하나로 생성 | 켜짐, 일치 형태 90% |

설정은 모드 옵션에서 변경할 수 있으며 운석 관련 설정은 진행 중인 게임에도 적용됩니다.

## 한국어 지원

한국어 번역은 `Languages/Korean/Keyed/MineralsAndMeteorites.xml`에 포함되어 있습니다. 설정 화면의 모든 항목과 설명을 한국어로 표시합니다. 다른 언어 파일과 번역 키를 동기화해 주세요.

## 호환성 및 의존성

- Harmony 필요: [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- PackageId: `Antonio.MineraisEMeteoros`
- 기존 저장 설정 키를 유지합니다.
- 게임 버전별 Harmony 패치 대상 메서드의 존재 및 시그니처 확인이 필요합니다.

## 소스 빌드

모드 루트의 `Build.bat`을 실행합니다. .NET SDK 10과 RimWorld 1.7 설치 파일이 필요합니다.

- 프로젝트: `Source/MineraisEMeteoros.csproj`
- 결과물: `Assemblies/MineraisEMeteoros.dll`
- RimWorld 참조: 게임 루트의 `Assembly-CSharp.dll`, `UnityStubs.dll`
- Harmony 참조: Steam Workshop `2009463077/1.7/Assemblies/0Harmony.dll`

경로는 모드 폴더를 기준으로 상대경로 계산하며 개인 PC의 드라이브 문자를 하드코딩하지 않습니다. 자세한 공통 규칙은 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 참고하세요.

## 라이선스

MIT. 자세한 내용은 [LICENSE](LICENSE)를 확인하세요.
