# 출석체크 이슈

> 근거 문서: [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

수직 슬라이싱 원칙으로 나눈다. 이슈마다 도메인부터 화면까지 필요한 만큼만 만들어, 이슈 하나를 끝내면 Play에서 보여 줄 수 있는 동작이 생긴다. 이슈는 앞 이슈의 결과를 쓰는 순서로 놓는다.

완료 조건은 Given-When-Then 형식이다. EditMode 테스트로 확인하는 것은 「EditMode 테스트」에, 화면·씬·PlayerPrefs가 필요해 테스트로 확인할 수 없는 것은 「Play로 확인」에 적는다. EditMode 테스트는 `Assets/01_Script/Tests/Editor/Attendance`에 둔다.

| 순서 | 이슈 | 화면에서 보이는 것 | 관련 |
| --- | --- | --- | --- |
| 1 | 출석 창 열고 닫기와 7일 보상 표시 | 출석 버튼으로 창이 열리고 7칸에 보상이 보인다 | US-06 |
| 2 | 오늘 받을 칸 표시 | 저장된 기록에 따라 받은 칸·오늘 받을 칸이 구분되어 보인다 | US-04, US-07, ADR-001·002·003 |
| 3 | 오늘 보상 받기 | 수령 버튼으로 보상을 받고 재화가 늘며 칸에 체크가 생긴다 | US-03, US-04, ADR-004 |
| 4 | 7일차 뒤 1일차로 순환 | 7일차를 받은 날은 7칸 모두 체크, 다음 날은 1일차가 오늘 칸 | US-05, ADR-005 |
| 5 | HUD 빨간 점과 입장 시 자동 열기 | 받을 수 있을 때만 빨간 점이 켜지고, 입장 때 창이 자동으로 열린다 | US-01, US-02 |
| 6 | 날짜가 바뀌면 다시 확인 | 켜 둔 채 날짜가 바뀌면 복귀·창 열기·수령 때 새 날 상태로 바뀐다 | ADR-002 |

---

## 이슈 1. 출석 창 열고 닫기와 7일 보상 표시

### 설명

HUD의 `AttendanceButton`으로 `UI_AttendancePopup`을 열고 `CloseButton`으로 닫는다. 7칸에 기획 테이블의 보상 종류와 양을 그린다. 출석 기록은 아직 없고, 모든 칸은 "아직 아님" 상태로 보인다.

- Domain: `AttendanceReward`(보상 종류 `CurrencyType`, 양), `AttendanceRewardTableSO`
- Data: `Assets/07_Data/AttendanceRewardTable.asset` (1일차 젬 10 ~ 7일차 젬 1000)
- Manager: `AttendanceManager`(`--- Manager ---` 아래). 이번 이슈에서는 테이블 연결·검사와 보상 읽기만 한다. 로그인 없이 GameScene을 실행하면 다른 매니저처럼 경고를 남기고 LoginScene을 연다.
- UI: `UI_AttendancePopup`, `UI_AttendanceSlot`, `UI_AttendanceButton`(HUD). `Slot7`은 `Window/Days` 밖에 있으므로 7칸을 인스펙터에서 하나씩 연결한다.

### 완료 조건

EditMode 테스트

- Given 7줄이고 양이 모두 0보다 큰 보상 테이블 / When 테이블을 검사하면 / Then 예외가 나지 않는다.
- Given 6줄 또는 8줄인 보상 테이블 / When 테이블을 검사하면 / Then 예외가 난다.
- Given 양이 0 이하인 줄이 있는 보상 테이블 / When 테이블을 검사하면 / Then 예외가 난다.

Play로 확인

- Given GameScene에 로그인해 들어온 상태 / When HUD의 `AttendanceButton`을 누르면 / Then `UI_AttendancePopup`이 열린다.
- Given 출석 창이 열린 상태 / When `CloseButton`을 누르면 / Then 창이 닫힌다.
- Given 출석 창이 열린 상태 / When 7칸을 보면 / Then `Slot1`~`Slot7`에 1~7일차 보상 양이 `NumberExtension` 표기로 보인다(3일차는 골드 1,000,000을 줄인 표기).
- Given 출석 창이 열린 상태 / When 칸의 상태 자식을 보면 / Then `Check`, `CheckIcon`, `DoneCover`, `Highlight`, `ReadyBg`, `ReadyGlow`가 모두 꺼져 있다.
- Given `AttendanceManager`에 테이블이 연결되지 않았거나 테이블이 7줄이 아닌 상태 / When Play를 시작하면 / Then Console에 무엇이 문제인지 적힌 예외가 나온다.
- Given 로그인하지 않은 상태 / When GameScene을 바로 Play하면 / Then 경고가 남고 LoginScene이 열린다.

---

## 이슈 2. 오늘 받을 칸 표시

### 설명

저장된 출석 기록(받은 칸 수, 마지막 수령일)을 불러와, 오늘 날짜로 칸마다 "받음 / 오늘 받을 칸 / 아직 아님"을 계산해 그린다. `ClaimButton`은 오늘 받을 수 있을 때만 누를 수 있게 보이지만, 누르는 동작은 이슈 3에서 만든다. 이번 이슈에서는 받은 칸 수가 0~6인 경우만 다룬다(7은 이슈 4).

- Domain: `Attendance` 엔티티와 `IReadOnlyAttendance`, `AttendanceSlotState`, `IAttendanceRepository`. `CanClaim(today)`, `GetTodayDay(today)`, `GetSlotState(day, today)`. 생성자에서 받은 칸 수 0~7을 검사한다.
- Repository: `PlayerPrefsAttendanceRepository`. 키 앞에 `{이메일}_Attendance_`. 값이 없으면 0, 날짜를 읽을 수 없으면 받은 적 없음.
- Manager: `AttendanceManager.Awake`에서 저장소를 만들고 기록을 불러와 칸 수를 0~7로 맞춘다. `GetToday()`(`DateTime.Now.Date`)만 오늘 날짜를 정한다. `Get()`으로 `IReadOnlyAttendance`를 내보낸다.
- UI: 칸 상태 자식 켜고 끄기(`Slot1`~`Slot6`은 `ReadyBg`, `Slot7`은 `ReadyGlow`), `ClaimButton`의 `interactable`.

### 완료 조건

EditMode 테스트

- Given 받은 적 없는 기록 / When 오늘 받을 수 있는지 물으면 / Then 받을 수 있고 오늘 받을 칸은 1일차다.
- Given 받은 칸 수 3, 마지막 수령일이 오늘인 기록 / When 오늘 받을 수 있는지 물으면 / Then 받을 수 없다.
- Given 받은 칸 수 3, 마지막 수령일이 어제인 기록 / When 오늘 받을 수 있는지 물으면 / Then 받을 수 있고 오늘 받을 칸은 4일차다.
- Given 받은 칸 수 3, 마지막 수령일이 5일 전인 기록 / When 오늘 받을 수 있는지 물으면 / Then 받을 수 있고 오늘 받을 칸은 4일차다(빠진 날이 있어도 다음 칸).
- Given 받은 칸 수 3, 마지막 수령일이 내일인 기록(시계를 뒤로 돌림) / When 오늘 받을 수 있는지 물으면 / Then 받을 수 없고 기록은 바뀌지 않는다.
- Given 받은 칸 수 3, 마지막 수령일이 어제인 기록 / When 칸마다 상태를 물으면 / Then 1~3일차는 받음, 4일차는 오늘 받을 칸, 5~7일차는 아직 아님이다.
- Given 받은 칸 수 3, 마지막 수령일이 오늘인 기록 / When 칸마다 상태를 물으면 / Then 1~3일차는 받음, 4~7일차는 아직 아님이다.
- Given 받은 칸 수 -1 또는 8 / When `Attendance`를 만들면 / Then 예외가 난다.

Play로 확인

- Given 출석 기록이 없는 새 계정 / When 출석 창을 열면 / Then `Slot1`의 `Highlight`, `ReadyBg`가 켜지고 `ClaimButton`을 누를 수 있게 보인다.
- Given PlayerPrefs에 받은 칸 수 3, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then `Slot1`~`Slot3`에 `Check`, `CheckIcon`, `DoneCover`가 켜지고 `Slot4`에 `Highlight`, `ReadyBg`가 켜진다.
- Given PlayerPrefs에 받은 칸 수 6, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then `Slot7`에 `Highlight`, `ReadyGlow`가 켜진다.
- Given PlayerPrefs에 마지막 수령일 오늘을 넣은 계정 / When 출석 창을 열면 / Then 오늘 받을 칸이 없고 `ClaimButton`을 누를 수 없다.
- Given PlayerPrefs의 받은 칸 수가 -5, 마지막 수령일이 읽을 수 없는 문자열인 계정 / When GameScene에 들어가 출석 창을 열면 / Then 예외 없이 칸 수 0, 받은 적 없음으로 보고 `Slot1`을 오늘 받을 칸으로 그린다.
- Given 기록이 다른 두 계정 / When 각 계정으로 로그인해 출석 창을 열면 / Then 계정마다 자기 기록대로 보인다.

---

## 이슈 3. 오늘 보상 받기

### 설명

`ClaimButton`을 누르면 오늘 칸의 보상을 받는다. 기록을 먼저 저장하고 그다음 재화를 지급한다. 받은 뒤 창은 닫지 않고, 칸에 체크를 표시하고 버튼을 비활성화하고 `MessageText` 문구를 바꾼다. 이번 이슈에서는 받은 칸 수가 0~6일 때의 수령만 다룬다(7은 이슈 4).

- Domain: `Attendance.TryClaim(today)`
- Manager: `AttendanceManager.TryClaim`. 엔티티를 바꾼 뒤 저장하고 `OnAttendanceChanged`로 알린다.
- UseCase: `ClaimAttendanceUseCase`. `CanExecute`로 버튼 상태를 정하고, `Execute`는 다시 확인한 뒤 `AttendanceManager.TryClaim` → `CurrencyManager.Add` 순서로 부른다.
- UI: `ClaimButton` 클릭, `OnAttendanceChanged` 구독으로 다시 그리기, `MessageText` 문구 바꾸기. 구독은 오브젝트가 사라질 때 해제한다.

### 완료 조건

EditMode 테스트

- Given 받은 칸 수 3, 마지막 수령일이 어제인 기록 / When 오늘 날짜로 수령하면 / Then 성공하고 받은 칸 수는 4, 마지막 수령일은 오늘이 된다.
- Given 받은 적 없는 기록 / When 오늘 날짜로 수령하면 / Then 성공하고 받은 칸 수는 1, 마지막 수령일은 오늘이 된다.
- Given 오늘 이미 받은 기록 / When 오늘 날짜로 다시 수령하면 / Then 실패하고 기록은 바뀌지 않는다.
- Given 마지막 수령일이 내일인 기록 / When 오늘 날짜로 수령하면 / Then 실패하고 기록은 바뀌지 않는다.
- Given 받은 칸 수 3, 마지막 수령일이 어제인 기록 / When 수령한 뒤 칸마다 상태를 물으면 / Then 1~4일차는 받음, 5~7일차는 아직 아님이다.

Play로 확인

- Given 1일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 젬이 10 늘고 HUD 재화 표시가 바뀐다.
- Given 3일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 골드가 1,000,000 는다.
- Given 보상을 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 창은 열린 채로 그 칸에 `Check`, `CheckIcon`, `DoneCover`가 켜지고 `ClaimButton`을 누를 수 없게 되며 `MessageText` 문구가 바뀐다.
- Given 보상을 받을 수 있는 계정 / When `ClaimButton`을 빠르게 두 번 누르면 / Then 보상은 한 번만 지급된다.
- Given 오늘 보상을 받은 계정 / When Play를 멈췄다가 다시 로그인해 출석 창을 열면 / Then 받은 칸은 받음으로 보이고 다시 받을 수 없다.

---

## 이슈 4. 7일차 뒤 1일차로 순환

### 설명

7일차를 받으면 받은 칸 수를 7로 둔다. 7일차를 받은 날에는 7칸이 모두 받음으로 보이고, 다음 날부터는 빈 7칸에 1일차가 오늘 받을 칸으로 보인다. 다음 바퀴의 1일차를 받는 순간 받은 칸 수는 1이 된다(ADR-005). 바퀴마다 같은 보상을 준다.

- Domain: `GetTodayDay`, `GetSlotState`, `TryClaim`에 "받은 칸 수가 7" 분기를 더한다.
- UI: 바꿀 것이 없으면 그대로 둔다. 이슈 2·3의 그리기가 새 상태를 그대로 보여 주는지 확인한다.

### 완료 조건

EditMode 테스트

- Given 받은 칸 수 6, 마지막 수령일이 어제인 기록 / When 오늘 날짜로 수령하면 / Then 받은 칸 수는 7이 된다.
- Given 받은 칸 수 7, 마지막 수령일이 오늘인 기록 / When 칸마다 상태를 물으면 / Then 7칸 모두 받음이고 오늘 받을 수 없다.
- Given 받은 칸 수 7, 마지막 수령일이 어제인 기록 / When 오늘 받을 칸과 칸마다 상태를 물으면 / Then 오늘 받을 칸은 1일차이고, 1일차는 오늘 받을 칸, 2~7일차는 아직 아님이다.
- Given 받은 칸 수 7, 마지막 수령일이 어제인 기록 / When 오늘 날짜로 수령하면 / Then 받은 칸 수는 1, 마지막 수령일은 오늘이 된다.
- Given 받은 적 없는 기록 / When 하루씩 날짜를 넘기며 8번 수령하면 / Then 7번째 뒤 받은 칸 수는 7, 8번째 뒤 받은 칸 수는 1이다.

Play로 확인

- Given PlayerPrefs에 받은 칸 수 6, 마지막 수령일 어제를 넣은 계정 / When `ClaimButton`을 누르면 / Then 젬이 1000 늘고 7칸 모두 `Check`, `CheckIcon`, `DoneCover`가 켜진다.
- Given PlayerPrefs에 받은 칸 수 7, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then 모든 칸의 체크가 꺼지고 `Slot1`에 `Highlight`, `ReadyBg`가 켜진다.
- Given 위 상태 / When `ClaimButton`을 누르면 / Then 젬이 10 늘고 `Slot1`만 받음으로 보인다.
- Given PlayerPrefs의 받은 칸 수가 99, 마지막 수령일이 어제인 계정 / When 출석 창을 열면 / Then 예외 없이 칸 수 7로 맞춰 `Slot1`을 오늘 받을 칸으로 그린다.

---

## 이슈 5. HUD 빨간 점과 입장 시 자동 열기

### 설명

HUD의 `RedDot`은 오늘 받을 수 있을 때만 켠다. 로그인 후 GameScene에 들어온 순간 오늘 받을 수 있으면 출석 창을 자동으로 연다. 이미 받았으면 열지 않는다. 앱 복귀 때는 자동으로 열지 않는다.

- UI: `UI_AttendanceButton`이 `OnAttendanceChanged`를 구독해 `RedDot`을 켜고 끈다. 입장 때 한 번만 `CanClaim`을 보고 창을 연다.

### 완료 조건

EditMode 테스트

- 없음. 판정은 이슈 2의 `CanClaim` 테스트로 확인한다.

Play로 확인

- Given 오늘 받을 수 있는 계정 / When 로그인해 GameScene에 들어가면 / Then 출석 창이 자동으로 열리고 `RedDot`이 켜져 있다.
- Given 오늘 이미 받은 계정 / When 로그인해 GameScene에 들어가면 / Then 출석 창이 열리지 않고 `RedDot`이 꺼져 있다.
- Given 자동으로 열린 출석 창 / When `ClaimButton`을 누르면 / Then `RedDot`이 바로 꺼진다.
- Given 오늘 받을 수 있는 상태로 창을 닫은 뒤 / When 앱을 내렸다가 다시 올리면 / Then 출석 창은 자동으로 열리지 않고 `RedDot`은 켜진 채다.

---

## 이슈 6. 날짜가 바뀌면 다시 확인

### 설명

자정은 실시간으로 감지하지 않는다. 창을 열 때, 앱에 복귀할 때(`OnApplicationPause(false)`), 수령 버튼을 누를 때 매니저가 오늘 날짜를 다시 확인하고, 마지막으로 확인한 날짜와 다르면 `OnAttendanceChanged`로 알린다. 화면과 `RedDot`은 그 알림으로 새 날 상태를 그린다.

- Manager: 마지막으로 확인한 날짜를 들고 `CheckDateChanged()`로 비교한다. `OnApplicationPause(false)`에서 부른다.
- UseCase: `Execute`가 수령 전에 날짜를 다시 확인한다.
- UI: 창을 열 때 매니저에 날짜 확인을 요청한다.

### 완료 조건

EditMode 테스트

- 없음. 날짜 경계 판정은 이슈 2·3·4의 테스트로 확인한다. 날짜 바뀜 감지는 매니저(MonoBehaviour)에 있어 Play로 확인한다.

Play로 확인

- Given 오늘 보상을 받고 창을 닫은 상태 / When 기기 날짜를 다음 날로 바꾸고 앱을 내렸다가 다시 올리면 / Then `RedDot`이 켜진다(창은 자동으로 열리지 않는다).
- Given 오늘 보상을 받고 창을 닫은 상태 / When 기기 날짜를 다음 날로 바꾸고 `AttendanceButton`으로 창을 열면 / Then 다음 칸이 오늘 받을 칸으로 보이고 `ClaimButton`을 누를 수 있다.
- Given 오늘 보상을 아직 받지 않고 창을 연 채 기기 날짜를 다음 날로 바꾼 상태 / When `ClaimButton`을 누르면 / Then 새 날짜로 판정해 다음 칸의 보상을 받는다.
- Given 기기 날짜를 앞으로 돌려 받은 뒤 원래 날짜로 되돌린 상태 / When 출석 창을 열면 / Then 받을 수 없고, 앞으로 돌렸던 날짜가 지나야 다시 받을 수 있다.
