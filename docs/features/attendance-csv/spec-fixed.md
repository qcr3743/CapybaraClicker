# 출석 보상표 서버 CSV 전환 확정 스펙

출석 보상을 ScriptableObject(`AttendanceRewardTableSO`) 대신 게임 서버의 CSV에서 받아 쓰도록 바꾼다. 사람이 정한 결정과 질의응답으로 정한 내용이다. 구현은 이 문서를 따른다.

> 출석 규칙·저장·화면 흐름은 [../attendance/spec-fixed.md](../attendance/spec-fixed.md)를 그대로 따른다. 이 문서는 보상표를 어디서 어떻게 받는지와, 받기 전·실패 때의 화면만 바꾼다.

## 기능 개요

GameScene에 들어오면 `AttendanceManager`가 서버에서 7일치 출석 보상표(CSV)를 받는다. 받은 보상표를 검사해 통과하면 출석 창 칸 표시와 실제 지급에 쓴다. 받기 전이거나 받기에 실패하면 HUD의 출석 버튼을 비활성화한다.

## 보상표 받기

| 항목 | 정한 내용 |
| --- | --- |
| 주소 | `http://127.0.0.1:8000/tables/attendance_reward` (GET). `AttendanceManager` 인스펙터 필드로 둔다 |
| 언제 | GameScene의 `AttendanceManager.Awake`에서 한 번 시작한다. 로그인한 이메일이 없어 LoginScene으로 가는 경우에는 받지 않는다 |
| 누가 | `AttendanceManager`가 직접 받는다(B안). UseCase나 UI는 받기를 시작하지 않는다 |
| 알림 | 받아서 검사까지 통과하면 `IsRewardsLoaded`를 true로 바꾸고 `OnRewardsLoaded`로 알린다. 실패하면 알리지 않는다 |
| 다시 받기 | 하지 않는다. 실패하면 게임을 다시 시작할 때까지 받기 전 상태로 남는다. 앱 복귀(`OnApplicationPause(false)`)에도 다시 받지 않는다 |
| 기다리는 시간 | 10초. 넘으면 실패로 본다 |
| 실패로 보는 것 | 네트워크 오류, 서버 꺼짐, 200이 아닌 응답, 시간 초과, CSV 형식 오류, 보상표 규칙 위반 |
| 실패 기록 | Console에 무엇이 잘못됐는지 적힌 오류를 남긴다(`Debug.LogError`). 화면에는 문구를 띄우지 않는다 |

## CSV 형식

2026-12-10에 서버가 돌려준 표 (줄바꿈 CRLF, BOM 없음, 마지막 줄바꿈 없음, `content-type: application/vnd.ms-excel`):

```
day,type,amount
1,Gem,999
2,Gem,999
3,Gold,3000
4,Gem,4000
5,Gem,5000
6,Gem,5000
7,Gem,70000
```

- 값은 서버가 정한다. 테스트와 Play 확인은 이 값에 기대지 않고, 그때 서버가 돌려준 표와 화면을 비교한다.

| 칸 | 형식 | 정한 내용 |
| --- | --- | --- |
| 헤더 | 첫 줄 | 반드시 있다. 대소문자는 가리지 않는다(`Day`, `TYPE` 허용). 칸 순서는 상관없고, 세 칸 외의 칸은 무시한다 |
| `day` | 정수 | N일차. 정수로 읽을 수 없으면 오류 |
| `type` | 재화 이름 | `Gold`, `Gem`만 쓴다. 대소문자는 가리지 않는다(`gold`, `GEM` 허용). 숫자(`0`, `1`)와 `Count`는 오류 |
| `amount` | 숫자 | InvariantCulture 숫자(소수점은 `.`). 숫자로 읽을 수 없으면 오류 |

- 헤더에 세 칸 중 하나라도 없거나, 어떤 줄에 칸이 모자라거나, 값을 읽을 수 없으면 오류다. 빈 값도 읽을 수 없는 값으로 본다.
- 빈 줄은 무시한다. 값 앞뒤의 공백은 무시한다. 파일 맨 앞의 BOM은 무시한다.

## 보상표 규칙

CSV를 읽은 뒤 검사한다. 하나라도 어기면 보상표를 쓰지 않고 실패로 본다.

| 규칙 | 정한 내용 |
| --- | --- |
| 줄 수 | 정확히 7줄 |
| day | 1~7이 한 번씩 나온다. 빠진 day, 같은 day 두 번, 1~7 밖의 day는 오류 |
| 순서 | 줄 순서는 상관없다. day로 정렬해 1일차부터 쓴다 |
| 양 | 0보다 큰 유한한 숫자 (0, 음수, NaN, 무한대는 오류) |
| 재화 종류 | 정의된 재화 종류(`Gold`, `Gem`)여야 한다 |

- 오류 메시지에는 몇 일차(또는 몇 번째 줄)가 왜 잘못됐는지 적는다.
- 슬롯 텍스트와 실제 지급 모두 이 보상표를 읽는다. 슬롯에 보이는 수는 지금처럼 `NumberExtension` 표기를 따른다.

## 받기 전·실패 때 화면

| 대상 | 받기 전 / 실패 | 받은 뒤 |
| --- | --- | --- |
| HUD `AttendanceButton` | 비활성화(`interactable = false`). 문구 없음 | 활성화 |
| HUD `RedDot` | 끔 | 지금처럼 오늘 받을 수 있을 때만 켬 |
| 입장 때 출석 창 자동 열기 | 열지 않음 | 받은 그때 한 번, 오늘 받을 수 있으면 연다 |
| 출석 창 | 열 수 없음 | 지금과 같음 |
| `ClaimAttendanceUseCase.CanExecute` | false | 지금과 같음 |

- 자동 열기는 GameScene에 들어온 뒤 한 번뿐이다. `UI_AttendanceButton.Start`에서 바로 열지 않고, 보상표를 받은 뒤로 미룬다. `Start` 때 이미 받아 있으면 그때 판단한다.
- 받기 전에 날짜가 바뀌어 `OnAttendanceChanged`가 와도 `RedDot`은 꺼 둔다.

## 구조 (`.claude/rules/outgame.md`, 실제 폴더 이름 기준)

| 계층 | 위치 | 내용 |
| --- | --- | --- |
| Domain | `Outgame/Attendance/4.Domain` | 도메인 보상 `AttendanceReward`(day, 재화 종류, 양), 7줄·day·양·재화 종류 규칙을 검사하고 day로 정렬해 내보내는 보상표, 보상표 저장소 인터페이스(`IAttendanceRewardRepository`). CsvHelper를 모른다 |
| Repository | `Outgame/Attendance/5.Repository` | CSV 한 줄 그릇 `AttendanceRewardRow`, CsvHelper로 CSV 글을 `AttendanceRewardRow` 목록으로 읽는 파서, `UnityWebRequest`로 받아 파싱하고 `AttendanceReward`로 바꿔 돌려주는 서버 저장소 구현 |
| Manager | `Outgame/Attendance/3.Manager` | `AttendanceManager`가 `Awake`에서 저장소 구현을 만들고(이곳만 구현을 안다) 받기를 시작한다. 보상표 검사, `IsRewardsLoaded`, `OnRewardsLoaded`, `Rewards` |
| UseCase | `Outgame/Attendance/2.UseCase` | `ClaimAttendanceUseCase.CanExecute`가 받기 전이면 false |
| UI | `UI/Attendance` | `UI_AttendanceButton`이 버튼 활성화·`RedDot`·자동 열기를 `IsRewardsLoaded`와 `OnRewardsLoaded`로 정한다 |
| Test | `Tests/Editor/Attendance` | 보상표 규칙, CSV 파싱(헤더 대소문자, 칸 누락, 잘못된 값, type 표기) EditMode 테스트 |

- CSV 그릇(`AttendanceRewardRow`)과 도메인 `AttendanceReward`는 나눈다. CsvHelper 타입과 `AttendanceRewardRow`는 `5.Repository` 밖으로 나가지 않는다.
- 한 바퀴 칸 수 `DayCount`(7)는 SO에서 Domain으로 옮긴다.

## SO 정리

- `AttendanceRewardTableSO.cs`, `Assets/07_Data/AttendanceRewardTable.asset`(각 `.meta` 포함), SO 전용 테스트는 서버 보상표의 Play 확인이 끝난 뒤 **별도 커밋**으로 지운다.
- 그 전까지는 SO 파일이 남아 있어도 `AttendanceManager`는 SO를 읽지 않는다.

## 엣지 케이스

| 상황 | 처리 |
| --- | --- |
| 서버가 꺼져 있음 / 주소가 틀림 | 실패. 오류 기록, 버튼 비활성화 유지 |
| 10초 안에 응답이 없음 | 실패 |
| 200이 아닌 응답(404, 500 등) | 실패 |
| 헤더가 `Day,Type,Amount` | 정상으로 읽는다 |
| `type`이 `gold` | Gold로 읽는다 |
| `type`이 `1` 또는 `Count` 또는 `Diamond` | 실패 |
| `amount`가 빈칸 또는 `abc` | 실패 |
| 줄 순서가 3,1,2,… | day로 정렬해 정상으로 쓴다 |
| day 3이 두 번, day 7이 없음 | 실패 |
| 받는 중에 GameScene을 떠남 | 받은 결과를 쓰지 않는다(매니저가 사라졌으면 아무것도 하지 않는다) |
| 받는 중에 앱을 내렸다 올림 | 날짜 다시 확인만 한다. 받기는 이어서 기다린다 |

## 범위 밖

- 실패 문구·로딩 표시, 다시 받기 버튼, 자동 재시도
- 보상표 캐시(마지막으로 받은 표를 저장해 두고 쓰기)
- 출석 기록의 서버 저장, 서버 시각
- 보상표 외 다른 기획 테이블(업그레이드, 피버, 룰렛)의 서버 전환
- 서버(`127.0.0.1:8000`) 쪽 구현
