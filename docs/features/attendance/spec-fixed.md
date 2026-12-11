# 출석체크 확정 스펙

출석체크 기능 정의서를 바탕으로 질의응답을 거쳐 정한 내용이다. 구현은 이 문서를 따른다.

## 기능 개요

하루에 한 번 출석하면 보상을 받는다. 7칸이 한 바퀴이고, 7일차 다음은 다시 1일차다.

## 출석 규칙

| 항목 | 정한 내용 |
| --- | --- |
| 진행 방식 | 누적형. 빠진 날이 있어도 다음 접속 때 다음 칸을 받는다. 연속 출석 조건이나 리셋은 없다. |
| 순환 | 7일차를 받으면 다음 날부터 1일차로 돌아간다. 바퀴마다 같은 보상을 준다. |
| 하루의 경계 | 기기 현지 시각 자정(00:00). |
| 받을 수 있는 조건 | 오늘 날짜가 마지막으로 받은 날짜보다 엄격히 뒤일 때만 받는다. 받은 적이 없으면 받을 수 있다. |
| 오늘 받을 칸 | 받은 칸 수가 7이면 1일차, 아니면 (받은 칸 수 + 1)일차. |

- 도메인 규칙은 `DateTime.Now`를 직접 부르지 않고 오늘 날짜를 매개변수로 받는다. 오늘 날짜는 매니저가 정해 넘긴다.

## 보상

보상표는 게임 서버의 CSV(`/tables/attendance_reward`)에서 받는다. 슬롯 텍스트와 실제 지급 모두 이 표를 읽는다. 받는 방법과 규칙은 [../attendance-csv/spec-fixed.md](../attendance-csv/spec-fixed.md)를 따른다. 아래 표는 처음 기획 값이고, 실제 값은 서버 표가 정한다.

| 1일차 | 2일차 | 3일차 | 4일차 | 5일차 | 6일차 | 7일차 |
| --- | --- | --- | --- | --- | --- | --- |
| 젬 10 | 젬 20 | 골드 1,000,000 | 젬 50 | 젬 100 | 젬 500 | 젬 1000 |

- 시작할 때 테이블이 정확히 7줄인지, 양이 0보다 큰지 검사하고 어기면 예외를 던진다.
- 슬롯에 보이는 수는 `NumberExtension` 표기를 따른다.

## 저장

- 기존 재화·업그레이드와 같이 계정(이메일)별 PlayerPrefs에 저장한다. 키 앞에 `{이메일}_Attendance_`를 붙인다.
- 매니저는 `IAttendanceRepository` 인터페이스만 알고, 구현(`PlayerPrefsAttendanceRepository`)은 매니저 `Awake` 한 곳에서만 만든다.

| 값 | 형식 | 없거나 읽을 수 없을 때 |
| --- | --- | --- |
| 받은 칸 수 (이번 바퀴) | int, 0~7. 범위를 벗어나면 범위 안으로 맞춘다 | 0 |
| 마지막으로 받은 날짜 | `yyyy-MM-dd` 문자열 (InvariantCulture) | 받은 적 없음 |

- "오늘 받을 수 있나", "오늘 받을 칸" 같은 값은 저장하지 않고 위 두 값과 오늘 날짜로 읽을 때마다 계산한다.
- 7일차를 받으면 받은 칸 수를 7로 둔다. 다음 바퀴의 1일차를 받는 순간 1이 된다.

## 화면 흐름

- HUD의 `AttendanceButton`을 누르면 `UI_AttendancePopup`이 열린다.
- 로그인 후 GameScene에 들어온 순간 오늘 받을 수 있는 상태면 출석 창을 자동으로 연다. 이미 받았으면 열지 않는다. 앱 복귀 때는 자동으로 열지 않는다.
- HUD의 `RedDot`은 오늘 받을 수 있을 때만 켠다.
- `ClaimButton`(보상 수령)을 누르면 보상을 받는다. 받은 뒤 창은 닫지 않고, 칸에 체크를 표시하고 버튼을 비활성화하고 `MessageText` 문구를 바꾼다. 닫기는 `CloseButton`으로 유저가 한다.

`MessageText` 문구 (오늘 받을 수 있는지로 정한다. 창을 열 때와 받은 직후 모두 이 표대로 쓴다):

| 상태 | 문구 |
| --- | --- |
| 오늘 받을 수 있음 | `오늘 출석 보상을 받으세요.` (프리팹 기본 글과 같다) |
| 오늘 이미 받음 | `오늘 출석 보상을 받았어요. 내일 또 오세요!` |

- 7일차를 받은 날도 "오늘 이미 받음" 문구를 쓴다. 바퀴가 끝났다는 문구는 따로 두지 않는다.
- 7일차를 받은 날에는 7칸이 모두 체크로 보인다. 다음 날 창을 열면 빈 7칸에 1일차가 오늘 받을 칸으로 보인다.

칸 상태 표시 (프리팹 자식 이름 그대로 사용):

| 상태 | 켜는 자식 |
| --- | --- |
| 받음 | `Check`, `CheckIcon`, `DoneCover` |
| 오늘 받을 칸 | `Highlight`, `ReadyBg` (7일차는 `ReadyBg`가 없고 `Highlight`, `ReadyGlow`) |
| 아직 아님 | 위 자식 모두 끔 |

- 칸은 `Slot1`~`Slot7`이다. `Slot1`~`Slot6`은 `Window/Days` 아래에, `Slot7`은 `Window` 바로 아래에 있다. 그래서 `Days`의 자식을 돌며 모으지 않고, 출석 창 스크립트의 인스펙터에서 7칸을 하나씩 연결한다.

- `Confetti`, `Sparkle`, `Fx*` 같은 연출 자식은 이번 작업에서 건드리지 않는다.

## 수령 처리

- `ClaimAttendanceUseCase`가 `AttendanceManager`와 `CurrencyManager`를 차례로 부른다. 매니저끼리는 참조하지 않는다.
- `CanExecute`로 UI 버튼 상태를 정하고, `Execute`는 현재 날짜로 다시 확인한 뒤 실행한다. 빠르게 두 번 눌러도 한 번만 지급된다.
- 순서는 출석 기록 저장 → 재화 지급이다. 그 사이에 앱이 꺼지면 보상을 잃는 쪽을 감수하고, 중복 지급은 막는다.

## 엣지 케이스

| 상황 | 처리 |
| --- | --- |
| 기기 시계를 뒤로 돌림 | 오늘 < 마지막 수령일이면 받을 수 없다. 기록을 리셋하거나 처벌하지 않는다. |
| 기기 시계를 앞으로 돌려 미리 받음 | 막지 않는다. 되돌린 뒤에는 그 날짜가 지나야 다시 받는다(총량은 늘지 않는다). 완전한 방지는 서버 시각 도입 때 다룬다. |
| 게임을 켜 둔 채 자정이 지남 | 실시간 감지는 하지 않는다. 창 열기, 앱 복귀(`OnApplicationPause(false)`), 수령 버튼 때 오늘 날짜를 다시 확인하고, 바뀌었으면 매니저가 이벤트로 알린다. |
| 계정 전환 | 이메일별 키로 기록이 나뉜다. |
| 로그인 없이 GameScene 실행 | 다른 매니저처럼 경고를 남기고 LoginScene을 연다. |
| 저장 값 손상 | 받은 칸 수는 0~7로 맞추고, 날짜를 읽을 수 없으면 받은 적 없음으로 본다. |

## 구조 (`.claude/rules/outgame.md`, 실제 폴더 이름 기준)

| 계층 | 위치 | 내용 |
| --- | --- | --- |
| Domain | `Assets/01_Script/Outgame/Attendance/4.Domain` | `Attendance` 엔티티와 읽기 전용 인터페이스, 칸 상태 enum `AttendanceSlotState`, `AttendanceReward`, `AttendanceRewardTableSO`, `IAttendanceRepository` |
| Repository | `Assets/01_Script/Outgame/Attendance/5.Repository` | `PlayerPrefsAttendanceRepository` |
| Manager | `Assets/01_Script/Outgame/Attendance/3.Manager` | `AttendanceManager` (`--- Manager ---` 아래), `OnAttendanceChanged` 이벤트 |
| UseCase | `Assets/01_Script/Outgame/Attendance/2.UseCase` | `ClaimAttendanceUseCase` |
| UI | `Assets/01_Script/UI/Attendance` | 출석 창, 슬롯, HUD 출석 버튼·`RedDot` |
| Test | `Assets/01_Script/Tests/Editor/Attendance` | 날짜 경계(같은 날·하루 뒤·하루 앞·며칠 뒤), 7일 순환, 7일차 받은 날 표시, 저장 값 범위 EditMode 테스트 |

## 범위 밖

- 연속 출석 리셋, 바퀴별 다른 보상, 자정 실시간 갱신, 시계 조작 감지·처벌, 서버 저장·서버 시각
