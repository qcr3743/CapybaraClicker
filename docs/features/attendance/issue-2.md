# 이슈 2. 오늘 받을 칸 표시

> 근거 문서: [issues.md](issues.md#이슈-2-오늘-받을-칸-표시), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

- 이번 이슈는 받은 칸 수 0~6만 다룬다. 생성자는 0~7을 받아들이지만, 받은 칸 수가 7일 때의 `GetTodayDay`·`GetSlotState` 분기는 이슈 4에서 더한다.
- 한 바퀴의 칸 수는 새 상수를 만들지 않고 이슈 1의 `AttendanceRewardTableSO.DayCount`(7)를 쓴다.
- 날짜 비교는 spec-fixed.md '출석 규칙' 절의 "하루의 경계는 기기 현지 시각 자정"에 따라 시각을 빼고 날짜(`.Date`)끼리 한다.

### AttendanceSlotState

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceSlotState.cs` (새 파일)
- 테스트: EditMode (`Attendance.GetSlotState`의 결과로 확인)
- 멤버 이름은 spec-fixed.md '화면 흐름' 절의 칸 상태(받음 / 오늘 받을 칸 / 아직 아님)와 프리팹 자식 이름(`ReadyBg`, `ReadyGlow`)에서 가져온다.

```csharp
// 칸 하나의 표시 상태
public enum AttendanceSlotState
{
    NotYet,  // 아직 아님
    Ready,   // 오늘 받을 칸
    Claimed  // 받음
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 없음 | — | — |

### IReadOnlyAttendance

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` (새 파일)
- 테스트: EditMode (`Attendance`로 확인)
- `IReadOnlyUpgrade`처럼 `get`만 내보낸다. 오늘 날짜를 받아 계산하는 읽기 메서드도 상태를 바꾸지 않으므로 함께 둔다. `TryClaim`은 이슈 3에서 엔티티에만 더한다.

```csharp
public interface IReadOnlyAttendance
{
    // 이번 바퀴에서 받은 칸 수 (0~7)
    int ClaimedCount { get; }

    // 마지막으로 받은 날짜. 받은 적 없으면 null
    DateTime? LastClaimedDate { get; }

    // 오늘 받을 수 있는지
    bool CanClaim(DateTime today);

    // 오늘 받을 칸 (1~7일차)
    int GetTodayDay(DateTime today);

    // day일차 칸의 상태
    AttendanceSlotState GetSlotState(int day, DateTime today);
}
```

### Attendance

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` (새 파일)
- 테스트: EditMode
- `Upgrade`와 달리 `IEquatable<T>`를 구현하지 않는다. 계정마다 하나뿐이라 구별 키가 없고, 이번 이슈의 완료 조건에도 필요 없다.

```csharp
public class Attendance : IReadOnlyAttendance
{
    public int ClaimedCount { get; private set; }

    public DateTime? LastClaimedDate { get; private set; }

    // 받은 칸 수 0~DayCount를 검사하고 담는다
    public Attendance(int claimedCount, DateTime? lastClaimedDate);

    // 받은 적 없거나 오늘 날짜가 마지막 수령일보다 엄격히 뒤면 true (spec-fixed.md '출석 규칙' 절)
    public bool CanClaim(DateTime today);

    // 받은 칸 수 + 1 (spec-fixed.md '출석 규칙' 절의 '오늘 받을 칸'. 7이면 1일차인 분기는 이슈 4)
    public int GetTodayDay(DateTime today);

    // day ≤ 받은 칸 수면 Claimed, day가 오늘 받을 칸이고 오늘 받을 수 있으면 Ready, 그 밖은 NotYet
    public AttendanceSlotState GetSlotState(int day, DateTime today);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | `claimedCount`가 0~`DayCount`(7) 밖 | `ArgumentOutOfRangeException` (`claimedCount`, 메시지에 허용 범위) |
| 생성자 | 받은 칸 수와 마지막 수령일이 어긋남(예: 3과 `null`) | 없음. 저장 값이 손상돼도 게임이 멈추지 않도록 그대로 받는다(spec-fixed.md '엣지 케이스' 절) |
| `CanClaim` | 오늘 < 마지막 수령일 (시계를 뒤로 돌림) | `false`. 기록은 바꾸지 않는다 |
| `GetTodayDay` | 없음 | — |
| `GetSlotState` | `day`가 1~`DayCount`(7) 밖 | `ArgumentOutOfRangeException` (`day`) |

### IAttendanceRepository

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` (새 파일)
- 테스트: Play로 확인 (구현이 PlayerPrefs를 쓴다)
- `IUpgradeRepository`처럼 키별로 읽는다. 값이 둘이고 타입이 달라 값마다 메서드를 둔다. `Save…`는 수령이 생기는 이슈 3에서 더한다.

```csharp
public interface IAttendanceRepository
{
    // 받은 칸 수를 읽는다. 없으면 0
    int LoadClaimedCount();

    // 마지막 수령일을 읽는다. 없거나 읽을 수 없으면 null
    DateTime? LoadLastClaimedDate();
}
```

### PlayerPrefsAttendanceRepository

- 파일: `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` (새 파일)
- 테스트: Play로 확인
- 키 앞에 `{이메일}_Attendance_`. 날짜 형식은 spec-fixed.md '저장' 절(`yyyy-MM-dd`, InvariantCulture). 범위 맞추기는 하지 않는다(매니저가 한다).

```csharp
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public PlayerPrefsAttendanceRepository(string email);

    public int LoadClaimedCount();

    public DateTime? LoadLastClaimedDate();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | `email`이 `null`이거나 빈 문자열 | `ArgumentException` (`email`) |
| `LoadClaimedCount` | 값이 없음 | `0` |
| `LoadLastClaimedDate` | 값이 없거나 `yyyy-MM-dd`로 읽을 수 없음 | `null` |

### AttendanceManager

- 파일: `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (기존 파일에 더함)
- 테스트: Play로 확인

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 더함: 기록을 읽어 오는 곳. 구현은 Awake 한 곳에서만 만든다
    private IAttendanceRepository _repository;

    // 더함: 출석 기록 엔티티. 이 매니저만 들고 있다
    private Attendance _attendance;

    // 더함: 기존 순서 뒤에 저장소 만들기 → 받은 칸 수를 0~DayCount로 맞춰 Attendance 만들기. 이메일이 없으면 (0, null)
    protected override void Awake();

    // 더함: 출석 기록을 읽기 전용으로 내보낸다
    public IReadOnlyAttendance Get();

    // 더함: 오늘 날짜(DateTime.Now.Date)를 정하는 유일한 곳
    public DateTime GetToday();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Awake` | 저장된 받은 칸 수가 0~7 밖 | 예외 없이 범위 안으로 맞춘다 |
| `Awake` | 로그인한 이메일이 없음 | 기존처럼 경고 후 LoginScene. 저장소 없이 `Attendance(0, null)` |
| `Get`, `GetToday` | 없음 | — |

### UI_AttendanceSlot

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` (기존 파일에 더함), `Slot1`~`Slot7`
- 테스트: Play로 확인
- 이슈 1의 `_stateObjects` 하나로는 상태별로 켤 자식을 나눌 수 없어 두 묶음으로 바꾼다. `SetReward`는 보상만 그리고 상태 자식은 `SetState`가 맡는다.

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    // 바꿈: _stateObjects 대신
    // 받음일 때 켠다: Check, CheckIcon, DoneCover
    [SerializeField] private GameObject[] _claimedObjects;

    // 오늘 받을 칸일 때 켠다: Highlight, ReadyBg (Slot7은 Highlight, ReadyGlow)
    [SerializeField] private GameObject[] _readyObjects;

    // 더함: 상태에 맞는 자식만 켜고 나머지는 끈다
    public void SetState(AttendanceSlotState state);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `SetState` | 없음 | — |

### UI_AttendancePopup

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- 누르는 동작은 이슈 3에서 만든다. 이번 이슈에서는 `interactable`만 정한다.

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    // 더함: ClaimButton
    [SerializeField] private Button _claimButton;

    // 바꿈: 보상을 그린 뒤 GetToday()로 칸마다 SetState, _claimButton.interactable = CanClaim(today)
    public void Open();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Open` | 기존과 같음 (`_slots`가 7칸이 아님) | `Debug.LogError` |

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (대상: `Attendance`, `AttendanceSlotState`)
- "오늘"은 테스트에서 고정한 날짜이고, 어제·내일·5일 전은 그 날짜에서 센다.

### Attendance 생성자

- [x] [정상] Attendance 생성자 — 받은 칸 수 3, 마지막 수령일 어제를 넣으면 `ClaimedCount`는 3이다
- [x] [정상] Attendance 생성자 — 받은 칸 수 3, 마지막 수령일 어제를 넣으면 `LastClaimedDate`는 어제다
- [x] [정상] Attendance 생성자 — 마지막 수령일에 null을 넣으면 `LastClaimedDate`는 null이다
- [x] [경계] Attendance 생성자 — 받은 칸 수 0이면 예외를 던지지 않는다
- [x] [경계] Attendance 생성자 — 받은 칸 수 7이면 예외를 던지지 않는다
- [x] [예외] Attendance 생성자 — 받은 칸 수 -1이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance 생성자 — 받은 칸 수 8이면 ArgumentOutOfRangeException을 던진다

### Attendance.CanClaim

- [x] [정상] Attendance.CanClaim — 받은 적 없는 기록(0, null)이면 true를 돌려준다
- [x] [정상] Attendance.CanClaim — 받은 칸 수 3, 마지막 수령일이 어제면 true를 돌려준다
- [x] [경계] Attendance.CanClaim — 받은 칸 수 3, 마지막 수령일이 오늘이면 false를 돌려준다
- [x] [경계] Attendance.CanClaim — 받은 칸 수 3, 마지막 수령일이 5일 전이면 true를 돌려준다
- [x] [경계] Attendance.CanClaim — 받은 칸 수 3, 마지막 수령일이 내일이면 false를 돌려준다
- [x] [경계] Attendance.CanClaim — 마지막 수령일이 내일인 기록에 물은 뒤에도 `ClaimedCount`는 3 그대로다
- [x] [경계] Attendance.CanClaim — 마지막 수령일이 내일인 기록에 물은 뒤에도 `LastClaimedDate`는 내일 그대로다
- [x] [경계] Attendance.CanClaim — 마지막 수령일이 오늘 00:00이고 오늘이 같은 날 23:59면 false를 돌려준다
- [x] [경계] Attendance.CanClaim — 마지막 수령일이 어제 23:59이고 오늘이 00:00이면 true를 돌려준다

### Attendance.GetTodayDay

- [x] [정상] Attendance.GetTodayDay — 받은 적 없는 기록(0, null)이면 1을 돌려준다
- [x] [정상] Attendance.GetTodayDay — 받은 칸 수 3, 마지막 수령일이 어제면 4를 돌려준다
- [x] [경계] Attendance.GetTodayDay — 받은 칸 수 3, 마지막 수령일이 5일 전이면 4를 돌려준다
- [x] [경계] Attendance.GetTodayDay — 받은 칸 수 6, 마지막 수령일이 어제면 7을 돌려준다

### Attendance.GetSlotState

- [x] [정상] Attendance.GetSlotState — 받은 칸 수 3, 마지막 수령일이 어제면 1~3일차는 Claimed다
- [x] [정상] Attendance.GetSlotState — 받은 칸 수 3, 마지막 수령일이 어제면 4일차는 Ready다
- [x] [정상] Attendance.GetSlotState — 받은 칸 수 3, 마지막 수령일이 어제면 5~7일차는 NotYet이다
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 3, 마지막 수령일이 오늘이면 1~3일차는 Claimed다
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 3, 마지막 수령일이 오늘이면 4~7일차는 NotYet이다
- [x] [경계] Attendance.GetSlotState — 받은 적 없는 기록(0, null)이면 1일차는 Ready다
- [x] [경계] Attendance.GetSlotState — 받은 적 없는 기록(0, null)이면 2~7일차는 NotYet이다
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 6, 마지막 수령일이 어제면 7일차는 Ready다
- [x] [경계] Attendance.GetSlotState — 받은 칸 수 3, 마지막 수령일이 내일이면 4일차는 NotYet이다
- [x] [예외] Attendance.GetSlotState — day가 0이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance.GetSlotState — day가 8이면 ArgumentOutOfRangeException을 던진다

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given 받은 적 없는 기록 / When 오늘 받을 수 있는지 물으면 / Then 받을 수 있고 오늘 받을 칸은 1일차다. | `[정상] CanClaim — 받은 적 없는 기록(0, null)이면 true`, `[정상] GetTodayDay — 받은 적 없는 기록(0, null)이면 1` |
| Given 받은 칸 수 3, 마지막 수령일이 오늘인 기록 / When 오늘 받을 수 있는지 물으면 / Then 받을 수 없다. | `[경계] CanClaim — 받은 칸 수 3, 마지막 수령일이 오늘이면 false` |
| Given 받은 칸 수 3, 마지막 수령일이 어제인 기록 / When 오늘 받을 수 있는지 물으면 / Then 받을 수 있고 오늘 받을 칸은 4일차다. | `[정상] CanClaim — 받은 칸 수 3, 마지막 수령일이 어제면 true`, `[정상] GetTodayDay — 받은 칸 수 3, 마지막 수령일이 어제면 4` |
| Given 받은 칸 수 3, 마지막 수령일이 5일 전인 기록 / When 오늘 받을 수 있는지 물으면 / Then 받을 수 있고 오늘 받을 칸은 4일차다(빠진 날이 있어도 다음 칸). | `[경계] CanClaim — 받은 칸 수 3, 마지막 수령일이 5일 전이면 true`, `[경계] GetTodayDay — 받은 칸 수 3, 마지막 수령일이 5일 전이면 4` |
| Given 받은 칸 수 3, 마지막 수령일이 내일인 기록(시계를 뒤로 돌림) / When 오늘 받을 수 있는지 물으면 / Then 받을 수 없고 기록은 바뀌지 않는다. | `[경계] CanClaim — 마지막 수령일이 내일이면 false`, `[경계] CanClaim — 물은 뒤에도 ClaimedCount는 3 그대로`, `[경계] CanClaim — 물은 뒤에도 LastClaimedDate는 내일 그대로` |
| Given 받은 칸 수 3, 마지막 수령일이 어제인 기록 / When 칸마다 상태를 물으면 / Then 1~3일차는 받음, 4일차는 오늘 받을 칸, 5~7일차는 아직 아님이다. | `[정상] GetSlotState — 어제면 1~3일차는 Claimed`, `[정상] GetSlotState — 어제면 4일차는 Ready`, `[정상] GetSlotState — 어제면 5~7일차는 NotYet` |
| Given 받은 칸 수 3, 마지막 수령일이 오늘인 기록 / When 칸마다 상태를 물으면 / Then 1~3일차는 받음, 4~7일차는 아직 아님이다. | `[경계] GetSlotState — 오늘이면 1~3일차는 Claimed`, `[경계] GetSlotState — 오늘이면 4~7일차는 NotYet` |
| Given 받은 칸 수 -1 또는 8 / When `Attendance`를 만들면 / Then 예외가 난다. | `[예외] Attendance 생성자 — 받은 칸 수 -1이면 ArgumentOutOfRangeException`, `[예외] Attendance 생성자 — 받은 칸 수 8이면 ArgumentOutOfRangeException` |
| 완료 조건 밖 | `[정상] Attendance 생성자 — ClaimedCount는 3`, `[정상] Attendance 생성자 — LastClaimedDate는 어제`, `[정상] Attendance 생성자 — null이면 LastClaimedDate는 null`, `[경계] Attendance 생성자 — 0이면 예외 없음`, `[경계] Attendance 생성자 — 7이면 예외 없음`, `[경계] CanClaim — 같은 날 00:00과 23:59면 false`, `[경계] CanClaim — 어제 23:59와 오늘 00:00이면 true`, `[경계] GetTodayDay — 받은 칸 수 6이면 7`, `[경계] GetSlotState — 받은 적 없으면 1일차는 Ready`, `[경계] GetSlotState — 받은 적 없으면 2~7일차는 NotYet`, `[경계] GetSlotState — 받은 칸 수 6, 어제면 7일차는 Ready`, `[경계] GetSlotState — 내일이면 4일차는 NotYet`, `[예외] GetSlotState — day 0`, `[예외] GetSlotState — day 8` |

## Play로 확인

- [ ] Given 출석 기록이 없는 새 계정 / When 출석 창을 열면 / Then `Slot1`의 `Highlight`, `ReadyBg`가 켜지고 `ClaimButton`을 누를 수 있게 보인다.
- [ ] Given PlayerPrefs에 받은 칸 수 3, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then `Slot1`~`Slot3`에 `Check`, `CheckIcon`, `DoneCover`가 켜지고 `Slot4`에 `Highlight`, `ReadyBg`가 켜진다.
- [ ] Given PlayerPrefs에 받은 칸 수 6, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then `Slot7`에 `Highlight`, `ReadyGlow`가 켜진다.
- [ ] Given PlayerPrefs에 마지막 수령일 오늘을 넣은 계정 / When 출석 창을 열면 / Then 오늘 받을 칸이 없고 `ClaimButton`을 누를 수 없다.
- [ ] Given PlayerPrefs의 받은 칸 수가 -5, 마지막 수령일이 읽을 수 없는 문자열인 계정 / When GameScene에 들어가 출석 창을 열면 / Then 예외 없이 칸 수 0, 받은 적 없음으로 보고 `Slot1`을 오늘 받을 칸으로 그린다.
- [ ] Given 기록이 다른 두 계정 / When 각 계정으로 로그인해 출석 창을 열면 / Then 계정마다 자기 기록대로 보인다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 10 · 경계 17 · 예외 4, 이미 동작 0 |
| Red | OK | 새 테스트 31개: 구현 없음 31 · 아직 안 함 0 · 이미 동작 0 |
| Green | OK (1번째) | 실패 31개 → 0개, 기존 테스트 41개 통과 |
| 완료 조건 검증 | OK | EditMode ✅ 8 / ⚠️ 0 / ❌ 0 |
| Refactor | OK | 고칠 것 0개, 72개 통과(기준선과 같음) |
| 커밋 | (커밋 뒤 해시는 최종 보고에) | |

### Play로 확인할 것

화면 연결(사이클 4단계)은 하지 않았다. 연결한 뒤 사람이 Play에서 본다.

- [ ] Given 출석 기록이 없는 새 계정 / When 출석 창을 열면 / Then Slot1의 Highlight, ReadyBg가 켜지고 ClaimButton을 누를 수 있게 보인다.
  - 볼 것: 새 이메일로 회원가입하고 로그인한다. HUD의 AttendanceButton을 누른 뒤 UI_AttendancePopup/Window/Days/Slot1의 Highlight와 ReadyBg가 켜졌는지, ClaimButton의 interactable이 true인지 본다.
- [ ] Given PlayerPrefs에 받은 칸 수 3, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then Slot1~Slot3에 Check, CheckIcon, DoneCover가 켜지고 Slot4에 Highlight, ReadyBg가 켜진다.
  - 볼 것: PlayerPrefs의 {이메일}_Attendance_ 키에 받은 칸 수 3과 어제 날짜(yyyy-MM-dd)를 넣고 그 계정으로 로그인해 AttendanceButton을 누른다. Slot1~3의 Check, CheckIcon, DoneCover와 Slot4의 Highlight, ReadyBg가 켜졌는지 본다.
- [ ] Given PlayerPrefs에 받은 칸 수 6, 마지막 수령일 어제를 넣은 계정 / When 출석 창을 열면 / Then Slot7에 Highlight, ReadyGlow가 켜진다.
  - 볼 것: 받은 칸 수 6과 어제 날짜를 넣은 계정으로 창을 열고 Slot7의 Highlight와 ReadyGlow가 켜졌는지 본다.
- [ ] Given PlayerPrefs에 마지막 수령일 오늘을 넣은 계정 / When 출석 창을 열면 / Then 오늘 받을 칸이 없고 ClaimButton을 누를 수 없다.
  - 볼 것: 마지막 수령일에 오늘 날짜를 넣은 계정으로 창을 열고, 어느 칸에도 Highlight, ReadyBg, ReadyGlow가 켜지지 않았는지, ClaimButton의 interactable이 false인지 본다.
- [ ] Given PlayerPrefs의 받은 칸 수가 -5, 마지막 수령일이 읽을 수 없는 문자열인 계정 / When GameScene에 들어가 출석 창을 열면 / Then 예외 없이 칸 수 0, 받은 적 없음으로 보고 Slot1을 오늘 받을 칸으로 그린다.
  - 볼 것: 받은 칸 수 -5와 'abc' 같은 날짜 문자열을 넣고 그 계정으로 로그인해 Console에 예외가 없는지 본다. 창을 열어 Slot1의 Highlight, ReadyBg가 켜졌는지와 ClaimButton을 누를 수 있는지 본다.
- [ ] Given 기록이 다른 두 계정 / When 각 계정으로 로그인해 출석 창을 열면 / Then 계정마다 자기 기록대로 보인다.
  - 볼 것: 계정 A에는 받은 칸 수 3과 어제 날짜를 넣고 계정 B에는 기록을 넣지 않는다. A로 로그인해 Slot4가 오늘 칸인지 보고, Play를 멈춘 뒤 B로 로그인해 Slot1이 오늘 칸인지 본다.

## 자율 루프 STOP

- 단계: 커밋
- 이유: 이번 이슈 밖 파일이 바뀜: docs/harness-flow.excalidraw
- 자세히:
  - `docs/harness-flow.excalidraw`는 루프 시작 때(0단계) 없던 추적되지 않은 파일이다. 루프 도중(15:07)에 생겼고, 1~5단계 어느 서브에이전트의 `files`에도 없다.
- 그때까지의 결과: 시나리오 OK, Red OK, Green OK(1번째), 완료 조건 검증 OK, Refactor OK, 커밋 STOP
- 다시 할 때: 그 파일을 어떻게 할지 정한 뒤(따로 커밋하거나 옮기거나 지운다), 이번 이슈 파일만 경로를 적어 커밋한다
