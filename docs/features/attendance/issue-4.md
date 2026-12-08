# 이슈 4. 7일차 뒤 1일차로 순환

> 근거 문서: [issues.md](issues.md#이슈-4-7일차-뒤-1일차로-순환), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

- 새 타입·새 멤버는 없다. 이슈 2·3에서 만든 `Attendance`의 `GetTodayDay`, `GetSlotState`, `TryClaim`에 "받은 칸 수가 7" 분기를 더한다. 선언(이름·매개변수·반환 타입)은 그대로다.
- 규칙은 spec-fixed.md '출석 규칙' 절의 '오늘 받을 칸', '저장' 절의 "7일차를 받으면 받은 칸 수를 7로 둔다. 다음 바퀴의 1일차를 받는 순간 1이 된다", prd.md ADR-005를 따른다.
- 한 바퀴의 칸 수는 이슈 2처럼 `AttendanceRewardTableSO.DayCount`(7)를 쓴다.
- `IReadOnlyAttendance`, `AttendanceManager`, `ClaimAttendanceUseCase`, `UI_AttendancePopup`은 바꾸지 않는다.
  - `AttendanceManager.Awake`는 이슈 2에서 이미 받은 칸 수를 0~7로 맞춘다(PlayerPrefs 99 → 7).
  - `ClaimAttendanceUseCase.Execute`는 이미 `Rewards[GetTodayDay(today) - 1]`로 보상을 고르므로, `GetTodayDay`가 1을 돌려주면 1일차 보상(젬 10)을 준다.
  - `UI_AttendancePopup.Refresh`는 이미 칸마다 `GetSlotState`로 그린다.

### Attendance

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` (기존 파일에 더함)
- 테스트: EditMode

```csharp
public class Attendance : IReadOnlyAttendance
{
    // 바꿈: 받은 칸 수가 DayCount(7)이면 1, 아니면 받은 칸 수 + 1
    public int GetTodayDay(DateTime today);

    // 바꿈: 받은 칸 수가 DayCount(7)이고 오늘 받을 수 있으면 이번 바퀴를 0칸 받은 것으로 보고 그린다
    //       (1일차 Ready, 2~7일차 NotYet). 받을 수 없으면(7일차를 받은 날, 시계를 뒤로 돌림) 7칸 모두 Claimed.
    //       받은 칸 수 0~6일 때는 이슈 2·3과 같다
    public AttendanceSlotState GetSlotState(int day, DateTime today);

    // 바꿈: CanClaim(today)이면 받은 칸 수가 DayCount(7)일 때 1로, 아니면 1 늘리고 마지막 수령일을 today의 날짜로 바꾼 뒤 true.
    //       받을 수 없으면 아무것도 바꾸지 않고 false
    public bool TryClaim(DateTime today);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `GetTodayDay` | 없음 | — |
| `GetSlotState` | `day`가 1~7 밖 (이슈 2와 같다) | `ArgumentOutOfRangeException` |
| `TryClaim` | 받은 칸 수 7, 오늘 이미 받음 (마지막 수령일 = 오늘) | `false`. 기록은 바꾸지 않는다 |
| `TryClaim` | 받은 칸 수 7, 오늘 < 마지막 수령일 (시계를 뒤로 돌림) | `false`. 기록은 바꾸지 않는다 |

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (기존 파일에 더함, 대상: 받은 칸 수 7 분기의 `Attendance.TryClaim`·`Attendance.GetTodayDay`·`Attendance.GetSlotState`·`Attendance.CanClaim`)
- "오늘"은 테스트에서 고정한 날짜이고, 어제·내일·5일 전은 그 날짜에서 센다(이슈 2·3 테스트와 같다).
- "하루씩 날짜를 넘기며 수령"은 오늘부터 하루씩 더한 날짜로 차례대로 `TryClaim`을 부르는 것이다.

### Attendance.TryClaim

- [x] [정상] Attendance.TryClaim — 받은 칸 수 6, 마지막 수령일이 어제인 기록에 오늘 날짜로 수령하면 `ClaimedCount`는 7이 된다 (이미 동작)
- [x] [정상] Attendance.TryClaim — 받은 칸 수 6, 마지막 수령일이 어제인 기록에 오늘 날짜로 수령하면 true를 돌려준다 (이미 동작)
- [x] [정상] Attendance.TryClaim — 받은 칸 수 7, 마지막 수령일이 어제인 기록에 오늘 날짜로 수령하면 `ClaimedCount`는 1이 된다
- [x] [정상] Attendance.TryClaim — 받은 칸 수 7, 마지막 수령일이 어제인 기록에 오늘 날짜로 수령하면 `LastClaimedDate`는 오늘이 된다 (이미 동작)
- [x] [정상] Attendance.TryClaim — 받은 칸 수 7, 마지막 수령일이 어제인 기록에 오늘 날짜로 수령하면 true를 돌려준다 (이미 동작)
- [x] [경계] Attendance.TryClaim — 받은 적 없는 기록(0, null)에 하루씩 날짜를 넘기며 7번 수령하면 `ClaimedCount`는 7이다 (이미 동작)
- [x] [경계] Attendance.TryClaim — 받은 적 없는 기록(0, null)에 하루씩 날짜를 넘기며 8번 수령하면 `ClaimedCount`는 1이다
- [x] [경계] Attendance.TryClaim — 받은 칸 수 7, 마지막 수령일이 5일 전인 기록에 오늘 날짜로 수령하면 `ClaimedCount`는 1이 된다
- [x] [예외] Attendance.TryClaim — 받은 칸 수 7, 마지막 수령일이 오늘인 기록에 오늘 날짜로 수령하면 false를 돌려준다 (이미 동작)
- [x] [예외] Attendance.TryClaim — 받은 칸 수 7, 마지막 수령일이 오늘인 기록에 오늘 날짜로 수령한 뒤에도 `ClaimedCount`는 7 그대로다 (이미 동작)
- [x] [예외] Attendance.TryClaim — 받은 칸 수 7, 마지막 수령일이 내일인 기록에 오늘 날짜로 수령하면 false를 돌려준다 (이미 동작)
- [x] [예외] Attendance.TryClaim — 받은 칸 수 7, 마지막 수령일이 내일인 기록에 오늘 날짜로 수령한 뒤에도 `ClaimedCount`는 7 그대로다 (이미 동작)

### Attendance.GetTodayDay

- [x] [정상] Attendance.GetTodayDay — 받은 칸 수 7, 마지막 수령일이 어제면 1을 돌려준다
- [x] [경계] Attendance.GetTodayDay — 받은 칸 수 7, 마지막 수령일이 오늘이면 1을 돌려준다
- [x] [경계] Attendance.GetTodayDay — 받은 칸 수 7, 마지막 수령일이 5일 전이면 1을 돌려준다

### Attendance.GetSlotState

- [x] [정상] Attendance.GetSlotState — 받은 칸 수 7, 마지막 수령일이 오늘이면 1~7일차는 Claimed다 (이미 동작)
- [x] [정상] Attendance.GetSlotState — 받은 칸 수 7, 마지막 수령일이 어제면 1일차는 Ready다
- [x] [정상] Attendance.GetSlotState — 받은 칸 수 7, 마지막 수령일이 어제면 2~7일차는 NotYet이다
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 6, 마지막 수령일이 어제인 기록에 오늘 수령한 뒤 1~7일차는 Claimed다 (이미 동작)
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 7, 마지막 수령일이 어제인 기록에 오늘 수령한 뒤 1일차는 Claimed다 (이미 동작)
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 7, 마지막 수령일이 어제인 기록에 오늘 수령한 뒤 2~7일차는 NotYet이다
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 7, 마지막 수령일이 어제 23:59이고 오늘이 00:00이면 1일차는 Ready다
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 7, 마지막 수령일이 내일이면(시계를 뒤로 돌림) 1~7일차는 Claimed다 (이미 동작)
- [x] [예외] Attendance.GetSlotState — 받은 칸 수 7, 마지막 수령일이 어제인 기록에 day 8을 물으면 ArgumentOutOfRangeException을 던진다 (이미 동작)

### Attendance.CanClaim

- [x] [정상] Attendance.CanClaim — 받은 칸 수 7, 마지막 수령일이 오늘이면 false를 돌려준다 (이미 동작)
- [x] [정상] Attendance.CanClaim — 받은 칸 수 7, 마지막 수령일이 어제면 true를 돌려준다 (이미 동작)
- [x] [경계] Attendance.CanClaim — 받은 칸 수 6, 마지막 수령일이 어제인 기록에 오늘 수령한 뒤 같은 날 물으면 false를 돌려준다 (이미 동작)

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given 받은 칸 수 6, 마지막 수령일이 어제인 기록 / When 오늘 날짜로 수령하면 / Then 받은 칸 수는 7이 된다. | `[정상] TryClaim — 6, 어제면 ClaimedCount 7` |
| Given 받은 칸 수 7, 마지막 수령일이 오늘인 기록 / When 칸마다 상태를 물으면 / Then 7칸 모두 받음이고 오늘 받을 수 없다. | `[정상] GetSlotState — 7, 오늘이면 1~7일차 Claimed`, `[정상] CanClaim — 7, 오늘이면 false` |
| Given 받은 칸 수 7, 마지막 수령일이 어제인 기록 / When 오늘 받을 칸과 칸마다 상태를 물으면 / Then 오늘 받을 칸은 1일차이고, 1일차는 오늘 받을 칸, 2~7일차는 아직 아님이다. | `[정상] GetTodayDay — 7, 어제면 1`, `[정상] GetSlotState — 7, 어제면 1일차 Ready`, `[정상] GetSlotState — 7, 어제면 2~7일차 NotYet` |
| Given 받은 칸 수 7, 마지막 수령일이 어제인 기록 / When 오늘 날짜로 수령하면 / Then 받은 칸 수는 1, 마지막 수령일은 오늘이 된다. | `[정상] TryClaim — 7, 어제면 ClaimedCount 1`, `[정상] TryClaim — 7, 어제면 LastClaimedDate 오늘` |
| Given 받은 적 없는 기록 / When 하루씩 날짜를 넘기며 8번 수령하면 / Then 7번째 뒤 받은 칸 수는 7, 8번째 뒤 받은 칸 수는 1이다. | `[경계] TryClaim — 7번 수령하면 ClaimedCount 7`, `[경계] TryClaim — 8번 수령하면 ClaimedCount 1` |
| 완료 조건 밖 | `[정상] TryClaim — 6, 어제면 true`, `[정상] TryClaim — 7, 어제면 true`, `[경계] TryClaim — 7, 5일 전이면 ClaimedCount 1`, `[예외] TryClaim — 7, 오늘이면 false`, `[예외] TryClaim — 7, 오늘이면 ClaimedCount 7 그대로`, `[예외] TryClaim — 7, 내일이면 false`, `[예외] TryClaim — 7, 내일이면 ClaimedCount 7 그대로`, `[경계] GetTodayDay — 7, 오늘이면 1`, `[경계] GetTodayDay — 7, 5일 전이면 1`, `[경계] GetSlotState — 6, 어제 수령 뒤 1~7일차 Claimed`, `[경계] GetSlotState — 7, 어제 수령 뒤 1일차 Claimed`, `[경계] GetSlotState — 7, 어제 수령 뒤 2~7일차 NotYet`, `[경계] GetSlotState — 7, 어제 23:59와 오늘 00:00이면 1일차 Ready`, `[경계] GetSlotState — 7, 내일이면 1~7일차 Claimed`, `[예외] GetSlotState — 7, 어제에 day 8이면 ArgumentOutOfRangeException`, `[정상] CanClaim — 7, 어제면 true`, `[경계] CanClaim — 6, 어제 수령 뒤 같은 날 false` |

## Play로 확인

- [x] Given PlayerPrefs에 받은 칸 수 6, 마지막 수령일 어제를 넣은 계정 / When `ClaimButton`을 누르면 / Then 젬이 1000 늘고 7칸 모두 `Check`, `CheckIcon`, `DoneCover`가 켜진다.
- [x] Given PlayerPrefs에 받은 칸 수 7, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then 모든 칸의 체크가 꺼지고 `Slot1`에 `Highlight`, `ReadyBg`가 켜진다.
- [x] Given 위 상태 / When `ClaimButton`을 누르면 / Then 젬이 10 늘고 `Slot1`만 받음으로 보인다.
- [x] Given PlayerPrefs의 받은 칸 수가 99, 마지막 수령일이 어제인 계정 / When 출석 창을 열면 / Then 예외 없이 칸 수 7로 맞춰 `Slot1`을 오늘 받을 칸으로 그린다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 11 · 경계 11 · 예외 5, 이미 동작 17 |
| Red | OK | 새 테스트 27개: 구현 없음 0 · 아직 안 함 10 · 이미 동작 17 |
| Green | OK (1번째) | 실패 10개 → 0개, 기존 테스트 121개 통과 |
| 화면 연결 | OK (1회째) | 바꾼 파일 없음, 컴파일 오류 0, 테스트 121개 통과 |
| Play 확인 | OK (1회째) | 통과 4 · 실패 0 · 사람 확인 0 |
| 완료 조건 검증 | OK | EditMode ✅ 5 / ⚠️ 0 / ❌ 0, Play ✅ 4 / ⚠️ 0 / ❌ 0 |
| Refactor | OK | 1개 중 1개 적용, 121개 통과(기준선과 같음), Play 재확인 없음 |
| 커밋 | (커밋 뒤 해시는 최종 보고에) | |

### 화면 연결에서 정한 것

- 없음

### Play 확인 결과

- [x] Given PlayerPrefs에 받은 칸 수 6, 마지막 수령일 어제를 넣은 계정 / When `ClaimButton`을 누르면 / Then 젬이 1000 늘고 7칸 모두 `Check`, `CheckIcon`, `DoneCover`가 켜진다.
  - 본 값: gem 0→1000, Slot1~Slot7 Check/CheckIcon/DoneCover=True, ClaimedCount=7, LastClaimedDate=2026-12-08, ClaimButton.interactable=False, 새 오류 0
- [x] Given PlayerPrefs에 받은 칸 수 7, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then 모든 칸의 체크가 꺼지고 `Slot1`에 `Highlight`, `ReadyBg`가 켜진다.
  - 본 값: Slot1~Slot7 Check/CheckIcon/DoneCover=False, Slot1 Highlight=True, ReadyBg=True, Slot2~7 Highlight/ReadyBg=False, ClaimButton.interactable=True, 새 오류 0
- [x] Given 위 상태 / When `ClaimButton`을 누르면 / Then 젬이 10 늘고 `Slot1`만 받음으로 보인다.
  - 본 값: gem 0→10, Slot1 Check/CheckIcon/DoneCover=True, Slot2~Slot7 모두 False, ClaimedCount=1, ClaimButton.interactable=False, 새 오류 0
- [x] Given PlayerPrefs의 받은 칸 수가 99, 마지막 수령일이 어제인 계정 / When 출석 창을 열면 / Then 예외 없이 칸 수 7로 맞춰 `Slot1`을 오늘 받을 칸으로 그린다.
  - 본 값: PlayerPrefs ClaimedCount=99에서 AttendanceManager ClaimedCount=7, Slot1 Highlight=True, ReadyBg=True, Slot1~7 Check/CheckIcon/DoneCover=False, ClaimButton.interactable=True, 오류·예외 0
