# VR 회피 시뮬레이션

20221607 이주원 CSE4330 기말 프로젝트입니다.

## 실행 방법

1. 저장소를 받습니다.
   ```bash
   git clone https://github.com/oijwhy/VR.git
   ```
2. Unity Hub에서 **6000.3.15f1** 버전으로 프로젝트 폴더를 엽니다. 처음 열 때는 패키지를 받느라 시간이 걸릴 수 있습니다.
3. `Assets/Scenes/StartMenu.unity`를 열고 재생합니다.
   - Quest에서 실행하려면 **File > Build Profiles**에서 Android로 전환한 뒤 빌드합니다.

## 씬 구성

빌드 순서는 아래와 같습니다.

| 씬 | 역할 |
| --- | --- |
| `StartMenu` | 경고 모드(Fovea / Peripheral)를 고르고 본 게임이나 연습을 시작 |
| `Simulation` | 메인 실험 씬 |
| `ScoreScene` | 피격률과 평균 반응 시간 결과 표시 |

## 게임 모드

| 모드 | 경고 방식 | 사용 스크립트 |
| --- | --- | --- |
| **Fovea** | 시야 중심 근처에 붉은 삼각형 경고가 켜진 채로 표시 | `WarningContrast` |
| **Peripheral** | 주변 시야에 경고가 깜빡이며 표시 | `WarningFlicker` |
| **Practice** | 경고 없이 연습 | - |

## 조작법 (Meta Quest 컨트롤러)

| 위치 | 입력 | 동작 |
| --- | --- | --- |
| 메뉴 | 오른쪽 스틱 위/아래 | 메뉴 이동 |
| 메뉴 | 오른쪽 트리거 | 선택 |
| 시뮬레이션 | 오른쪽 스틱 좌/우 | 몸을 좌우로 기울여 회피 | 총알 회피
| 시뮬레이션 | 오른쪽 그립 | 뒤로 물러나기 | 드론 회피
| 결과 화면 | 오른쪽 A | 시작 메뉴로 돌아가기 |

## 측정 항목

- **총알 피격률**: 맞은 총알 수 / 발사된 총알 수
- **드론 피격률**: 왼쪽, 오른쪽, 전체 각각
- **평균 반응 시간**: 경고가 켜진 뒤 회피 버튼을 누르기까지 걸린 시간. 실제로 회피에 성공한 경우만 평균에 포함.

## 스크립트 구성

모든 스크립트는 `Assets/` 바로 아래에 있습니다.

| 파일 | 설명 |
| --- | --- |
| `GameFlowManager.cs` | 세션 타이머 관리, 시간이 끝나면 결과 씬으로 이동 (싱글턴) |
| `GameModeSelection.cs` | 선택한 모드를 PlayerPrefs에 저장하고 불러오기 |
| `MainMenuController.cs` | 시작 메뉴의 컨트롤러 입력과 버튼 처리 |
| `SimulationModeApplier.cs` | 선택한 모드에 맞춰 `WarningContrast` / `WarningFlicker`를 켜고 끔 |
| `WarningContrast.cs` | 중심 시야 경고 (Fovea 모드) |
| `WarningFlicker.cs` | 주변 시야 깜빡임 경고 (Peripheral 모드) |
| `GunTimeShooter.cs` | 정해진 시간에 총알이나 드론 발사 |
| `Shooter.cs` | 키 입력으로 발사 (테스트용) |
| `Fire.cs` | 발사체 이동과 일정 시간 뒤 삭제 |
| `HitDetection.cs` | 플레이어 피격 판정과 화면 붉은 깜빡임 효과 |
| `PlayerDodge.cs` | 기울이기·뒤로 물러나기 회피 동작 |
| `ScoreManager.cs` | 피격률과 반응 시간 기록 |
| `ScoreSceneUI.cs` | 결과 화면 텍스트 표시 |
| `RestartGame.cs` | 결과 화면에서 시작 메뉴로 이동 |
| `QuitSimulator.cs` | 시뮬레이션 도중 결과 화면으로 이동 |
| `triagleMesh.cs` | 경고 표시용 삼각형 메시 생성 |

## 사용한 외부 에셋

- Desert Buildings
- Sci-fi turrets

> 외부 에셋의 저작권은 각 제작자에게 있습니다.
