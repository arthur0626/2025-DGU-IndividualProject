# 2025-DGU-IndividualProject
* Unity UI 행동 데이터 수집 및 머신러닝 기반 UI/UX 피드백 시스템 구현

## 📅 Project Period
* 2025.03 ~ 2025.06 (4개월)

## 💡 프로젝트 개요
Unity로 제작한 멀티 페이지 UI에서 사용자의 행동 데이터(클릭 수, 마우스 움직임, 페이지 체류 시간 등)를 실시간으로 수집하고 JSON으로 저장한 뒤, Python 머신러닝 모델로 사용자가 UI 사용 중 어떤 상태(정상 종료 / 길 잃음 / 오클릭)에 빠졌는지를 분류·예측하는 시스템

## 🗂 Key Features
* **UI Behavior Tracking**: 마우스 이동 시간, 정지 시간, 클릭 수, 클릭 정확도, 페이지별 체류 시간을 매 프레임 실시간 수집
* **Session State Classification**: 세션 종료 시 사용자 상태를 `None` / `Got Lost` / `Misclick` 3가지로 레이블링
* **JSON Data Export**: 세션마다 `session0.json`, `session1.json` ... 형태로 자동 저장 (중복 방지 인덱싱)
* **ML Feedback**: 수집된 JSON 데이터를 RandomForestClassifier로 학습, 신규 세션의 사용자 상태 예측 및 확률 분포 출력
* **Singleton Pattern**: `UITracker`가 싱글턴으로 전역 관리되며, `UIManager`의 모든 페이지 전환 시 자동 호출

## 🛠 Tech Stack
* **Language**: C#, Python
* **Engine**: Unity 2022.3.x
* **ML Library**: scikit-learn (RandomForestClassifier)
* **Data Format**: JSON (`JsonUtility`)
* **AI**: Cursor AI (Claude Sonnet 4.5)

## 📁 Project Structure
```
2025-DGU-IndividualProject/
├── UITracker.cs         # 행동 데이터 수집 싱글턴 (마우스, 클릭, 페이지 체류시간 → JSON 저장)
├── UIManager.cs         # 6개 페이지 전환 관리 + 세션 종료 상태 전달
├── ml.py                # JSON 데이터 로딩 → RandomForest 학습 → 사용자 상태 예측
└── Scenes/
    ├── individual experiment.unity   # 메인 실험 씬
    └── SampleScene.unity             # 샘플 씬
```

## 📊 수집 데이터 (SessionData)
| 변수 | 타입 | 설명 |
|------|------|------|
| `mouseIdleTime` | float | 마우스가 1초 이상 정지한 누적 시간 |
| `mouseMoveTime` | float | 마우스가 0.5px 이상 이동한 누적 시간 |
| `clickCount` | int | 총 클릭 수 (버튼 외 빈 영역 포함) |
| `clickAccuracy` | float | 유효 클릭(버튼 클릭) / 전체 클릭 비율 |
| `totalTime` | float | 세션 총 소요 시간 |
| `clickedButtonList` | List\<string\> | 클릭된 버튼 이름 순서 기록 |
| `buttonClickCounts` | List | 버튼별 클릭 횟수 |
| `pageTimeSpent` | List | 페이지별 체류 시간 |
| `state` | string | 세션 종료 상태 (`None` / `Got Lost` / `Misclick`) |

## 🖥 UI 페이지 구조
```
MainPage
├── StartPage
│   ├── NewGamePage
│   └── ContinuePage
├── SettingsPage
└── UIPage
```
각 페이지 전환 시 `UITracker.SwitchPage()`가 자동 호출되어 이전 페이지 체류 시간이 기록됨

## 🤖 ML Pipeline (ml.py)
```
UserData/session*.json 전체 로딩
          ↓
 버튼별 클릭 수 + 페이지별 체류 시간을 피처로 변환
          ↓
 RandomForestClassifier (n_estimators=100) 학습
          ↓
 테스트 세션의 state 예측 + 확률 분포 출력
```
예측 결과 예시:
```
📌 예측된 state: Got Lost
📊 확률 분포:
  - Got Lost: 72.00%
  - Misclick: 18.00%
  - None: 10.00%
```
