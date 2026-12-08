# 이슈 3. 오늘 보상 받기

> 근거 문서: [issues.md](issues.md#이슈-3-오늘-보상-받기), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

- 이번 이슈는 받은 칸 수 0~6일 때의 수령만 다룬다. 받은 칸 수가 7일 때 `TryClaim`의 "다음 바퀴 1일차에서 1로" 분기는 이슈 4에서 더한다.
- 이슈 2에서 만든 `Attendance`, `IReadOnlyAttendance`, `IAttendanceRepository`, `PlayerPrefsAttendanceRepository`, `AttendanceManager`, `UI_AttendancePopup`에 더한다. 새 파일은 `ClaimAttendanceUseCase` 하나다.
- 순서는 spec-fixed.md '수령 처리' 절과 prd.md ADR-004를 따른다: 다시 확인 → 출석 기록 저장 → 재화 지급.
- 오늘 날짜는 prd.md ADR-002대로 `AttendanceManager.GetToday()` 한 곳에서 정해 넘긴다.

### Attendance

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` (기존 파일에 더함)
- 테스트: EditMode
- `Upgrade.TryLevelUp`처럼 상태는 자기 메서드로만 바꾸고, 바꿀 수 없으면 예외 대신 `false`를 돌려준다.
- 이슈 2에서 정한 대로 `TryClaim`은 엔티티에만 더하고 `IReadOnlyAttendance`에는 넣지 않는다(밖에서는 매니저를 거쳐서만 바꾼다).

```csharp
public class Attendance : IReadOnlyAttendance
{
    // 더함: CanClaim(today)이면 받은 칸 수를 1 늘리고 마지막 수령일을 today의 날짜(.Date)로 바꾼 뒤 true.
    //       받을 수 없으면 아무것도 바꾸지 않고 false. (받은 칸 수가 7일 때의 분기는 이슈 4)
    public bool TryClaim(DateTime today);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `TryClaim` | 오늘 이미 받음 (마지막 수령일 = 오늘) | `false`. 기록은 바꾸지 않는다 |
| `TryClaim` | 오늘 < 마지막 수령일 (시계를 뒤로 돌림) | `false`. 기록은 바꾸지 않는다 |
| `TryClaim` | 받은 칸 수 7 | 이번 이슈에서 다루지 않는다(이슈 4) |

### IAttendanceRepository

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` (기존 파일에 더함)
- 테스트: Play로 확인 (구현이 PlayerPrefs를 쓴다)
- 이슈 2에서 "`Save…`는 이슈 3에서 더한다"고 한 것이다. `.claude/rules/outgame.md`의 "키별 Load·Save"와 이미 있는 `LoadClaimedCount`·`LoadLastClaimedDate`에 짝을 맞춰 값마다 `Save`를 둔다. 수령 뒤에는 늘 날짜가 있으므로 날짜는 `DateTime`으로 받는다.

```csharp
public interface IAttendanceRepository
{
    // 더함: 받은 칸 수를 적는다
    void SaveClaimedCount(int claimedCount);

    // 더함: 마지막 수령일을 적는다
    void SaveLastClaimedDate(DateTime lastClaimedDate);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `SaveClaimedCount`, `SaveLastClaimedDate` | 없음 | — |

### PlayerPrefsAttendanceRepository

- 파일: `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- 키는 이슈 2와 같다(`{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimedDate`). 날짜는 spec-fixed.md '저장' 절의 `yyyy-MM-dd`(InvariantCulture)로 적는다. `PlayerPrefsUpgradeRepository.Save`처럼 적은 뒤 `PlayerPrefs.Save()`로 바로 디스크에 쓴다.

```csharp
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 더함: 받은 칸 수를 정수로 적고 디스크에 쓴다
    public void SaveClaimedCount(int claimedCount);

    // 더함: 마지막 수령일을 yyyy-MM-dd 문자열로 적고 디스크에 쓴다
    public void SaveLastClaimedDate(DateTime lastClaimedDate);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `SaveClaimedCount`, `SaveLastClaimedDate` | 없음 | — |

### AttendanceManager

- 파일: `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- `UpgradeManager.TryLevelUp(type)`처럼 엔티티 메서드와 같은 이름·매개변수로 둔다. `today`를 받는 것은 UseCase가 오늘 받을 칸(지급할 보상)을 고른 날짜와 수령 판정 날짜를 같게 하려는 것이다. 날짜는 UseCase가 이 매니저의 `GetToday()`로 받아 넘긴다.
- 출석 기록은 하나뿐이라 알릴 때 구별 키가 없다. 그래서 `OnUpgradeChanged(IReadOnlyUpgrade)`, `OnCurrencyChanged(CurrencyType)`와 달리 인자 없는 `Action`으로 알리고, 구독자는 `Get()`으로 읽는다.

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 더함: 출석 기록이 바뀌면 알린다. 누가 듣는지는 모른다
    public event Action OnAttendanceChanged;

    // 더함: 엔티티의 TryClaim(today)이 성공하면 받은 칸 수·마지막 수령일을 저장하고 OnAttendanceChanged로 알린 뒤 true
    public bool TryClaim(DateTime today);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `TryClaim` | 엔티티의 `TryClaim`이 `false` | `false`. 저장하지 않고 알리지 않는다 |
| `TryClaim` | 저장소가 없음(로그인하지 않음) | 다루지 않는다. 씬이 LoginScene으로 바뀐다(`UpgradeManager.TryLevelUp`과 같다) |

### ClaimAttendanceUseCase

- 파일: `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` (새 파일, 새 폴더 `2.UseCase`)
- 테스트: Play로 확인 (`AttendanceManager`·`CurrencyManager` 싱글톤을 부른다. `PurchaseUpgradeUseCase`도 EditMode 테스트가 없다)
- `PurchaseUpgradeUseCase`처럼 MonoBehaviour가 아닌 일반 클래스이고 상태를 들지 않는다. 알림은 매니저 이벤트에 맡긴다.

```csharp
public class ClaimAttendanceUseCase
{
    // AttendanceManager.GetToday()로 오늘 받을 수 있는지 돌려준다. 버튼 상태를 정한다
    public bool CanExecute();

    // 다시 확인 → 오늘 받을 칸의 보상(AttendanceManager.Rewards[GetTodayDay(today) - 1])을 고름
    // → AttendanceManager.TryClaim(today) → 성공했을 때만 CurrencyManager.Add(new Currency(종류, 양)). 지급했으면 true
    public bool Execute();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `CanExecute` | 오늘 받을 수 없음 | `false` |
| `Execute` | `CanExecute`가 `false` (빠르게 두 번 누른 두 번째 포함) | `false`. 기록도 재화도 바꾸지 않는다 |
| `Execute` | `AttendanceManager.TryClaim`이 `false` | `false`. 재화를 지급하지 않는다 |

### UI_AttendancePopup

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- `UI_UpgradeItem`처럼 버튼은 UseCase를 부르기만 하고, 다시 그리기는 매니저 이벤트(`OnAttendanceChanged`)를 받아 한다. 구독은 `OnDestroy`에서 매니저가 남아 있는지 확인하고 해제한다.
- `MessageText` 문구는 spec-fixed.md '화면 흐름' 절의 `MessageText` 문구 표를 따른다. 창을 열 때와 받은 직후 모두 같은 규칙(오늘 받을 수 있는지)으로 정한다.
- 창이 꺼진 채 `Open`이 먼저 불리면 `Awake`보다 그리기가 먼저 돌므로, 유스케이스는 필드 초기화로 만든다.

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    // 더함: MessageText
    [SerializeField] private TextMeshProUGUI _messageText;

    // 더함: 수령 유스케이스. 필드 초기화로 만든다
    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    // 바꿈: _claimButton 클릭 연결과 AttendanceManager.OnAttendanceChanged 구독을 더한다
    private void Awake();

    // 바꿈: _claimButton 클릭 연결 해제와 OnAttendanceChanged 구독 해제를 더한다
    private void OnDestroy();

    // 바꿈: Refresh()로 그린 뒤 창을 켠다
    public void Open();

    // 더함: 7칸 보상·상태, _claimButton.interactable = _claimUseCase.CanExecute(), MessageText 문구를 그린다
    private void Refresh();

    // 더함: _claimUseCase.Execute()를 부른다. 다시 그리기는 OnAttendanceChanged가 맡는다
    private void OnClaimButtonClicked();

    // 더함: 출석 기록이 바뀌면 Refresh()로 다시 그린다
    private void OnAttendanceChanged();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Open`, `Refresh` | 기존과 같음 (`_slots`가 7칸이 아님) | `Debug.LogError` |
| `OnClaimButtonClicked` | `Execute`가 `false` | 아무것도 하지 않는다 |
| `OnDestroy` | 매니저가 먼저 사라짐 | 구독 해제를 건너뛴다 |

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (기존 파일에 더함, 대상: `Attendance.TryClaim`과 수령 뒤의 `Attendance.GetSlotState`·`Attendance.CanClaim`)
- "오늘"은 테스트에서 고정한 날짜이고, 어제·내일·5일 전은 그 날짜에서 센다(이슈 2 테스트와 같다).

### Attendance.TryClaim

- [x] [정상] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 어제인 기록에 오늘 날짜로 수령하면 true를 돌려준다
- [x] [정상] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 어제인 기록에 오늘 날짜로 수령하면 `ClaimedCount`는 4가 된다
- [x] [정상] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 어제인 기록에 오늘 날짜로 수령하면 `LastClaimedDate`는 오늘이 된다
- [x] [정상] Attendance.TryClaim — 받은 적 없는 기록(0, null)에 오늘 날짜로 수령하면 true를 돌려준다
- [x] [정상] Attendance.TryClaim — 받은 적 없는 기록(0, null)에 오늘 날짜로 수령하면 `ClaimedCount`는 1이 된다
- [x] [정상] Attendance.TryClaim — 받은 적 없는 기록(0, null)에 오늘 날짜로 수령하면 `LastClaimedDate`는 오늘이 된다
- [x] [경계] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 5일 전인 기록에 오늘 날짜로 수령하면 `ClaimedCount`는 4가 된다
- [x] [경계] Attendance.TryClaim — 마지막 수령일이 어제 23:59인 기록에 오늘 00:00으로 수령하면 true를 돌려준다
- [x] [경계] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 어제인 기록에 오늘 15:30으로 수령하면 `LastClaimedDate`는 시각 없는 오늘 날짜(00:00)가 된다
- [x] [예외] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 오늘인 기록에 오늘 날짜로 수령하면 false를 돌려준다
- [x] [예외] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 오늘인 기록에 오늘 날짜로 수령한 뒤에도 `ClaimedCount`는 3 그대로다
- [x] [예외] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 오늘인 기록에 오늘 날짜로 수령한 뒤에도 `LastClaimedDate`는 오늘 그대로다
- [x] [예외] Attendance.TryClaim — 받은 적 없는 기록에 오늘 날짜로 수령한 뒤 같은 날 다시 수령하면 두 번째는 false를 돌려준다
- [x] [예외] Attendance.TryClaim — 받은 적 없는 기록에 오늘 날짜로 두 번 수령해도 `ClaimedCount`는 1이다
- [x] [예외] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 내일인 기록에 오늘 날짜로 수령하면 false를 돌려준다
- [x] [예외] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 내일인 기록에 오늘 날짜로 수령한 뒤에도 `ClaimedCount`는 3 그대로다
- [x] [예외] Attendance.TryClaim — 받은 칸 수 3, 마지막 수령일이 내일인 기록에 오늘 날짜로 수령한 뒤에도 `LastClaimedDate`는 내일 그대로다

### Attendance.GetSlotState (수령 뒤)

- [x] [정상] Attendance.GetSlotState — 받은 칸 수 3, 마지막 수령일이 어제인 기록에 오늘 수령한 뒤 1~4일차는 Claimed다
- [x] [정상] Attendance.GetSlotState — 받은 칸 수 3, 마지막 수령일이 어제인 기록에 오늘 수령한 뒤 5~7일차는 NotYet이다
- [x] [경계] Attendance.GetSlotState — 받은 적 없는 기록에 오늘 수령한 뒤 1일차는 Claimed다
- [x] [경계] Attendance.GetSlotState — 받은 적 없는 기록에 오늘 수령한 뒤 2~7일차는 NotYet이다

### Attendance.CanClaim (수령 뒤)

- [x] [경계] Attendance.CanClaim — 받은 칸 수 3, 마지막 수령일이 어제인 기록에 오늘 수령한 뒤 같은 날 물으면 false를 돌려준다

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given 받은 칸 수 3, 마지막 수령일이 어제인 기록 / When 오늘 날짜로 수령하면 / Then 성공하고 받은 칸 수는 4, 마지막 수령일은 오늘이 된다. | `[정상] TryClaim — 3, 어제면 true`, `[정상] TryClaim — 3, 어제면 ClaimedCount 4`, `[정상] TryClaim — 3, 어제면 LastClaimedDate 오늘` |
| Given 받은 적 없는 기록 / When 오늘 날짜로 수령하면 / Then 성공하고 받은 칸 수는 1, 마지막 수령일은 오늘이 된다. | `[정상] TryClaim — (0, null)이면 true`, `[정상] TryClaim — (0, null)이면 ClaimedCount 1`, `[정상] TryClaim — (0, null)이면 LastClaimedDate 오늘` |
| Given 오늘 이미 받은 기록 / When 오늘 날짜로 다시 수령하면 / Then 실패하고 기록은 바뀌지 않는다. | `[예외] TryClaim — 3, 오늘이면 false`, `[예외] TryClaim — 3, 오늘이면 ClaimedCount 3 그대로`, `[예외] TryClaim — 3, 오늘이면 LastClaimedDate 오늘 그대로`, `[예외] TryClaim — 같은 날 두 번째는 false`, `[예외] TryClaim — 같은 날 두 번 수령해도 ClaimedCount 1` |
| Given 마지막 수령일이 내일인 기록 / When 오늘 날짜로 수령하면 / Then 실패하고 기록은 바뀌지 않는다. | `[예외] TryClaim — 3, 내일이면 false`, `[예외] TryClaim — 3, 내일이면 ClaimedCount 3 그대로`, `[예외] TryClaim — 3, 내일이면 LastClaimedDate 내일 그대로` |
| Given 받은 칸 수 3, 마지막 수령일이 어제인 기록 / When 수령한 뒤 칸마다 상태를 물으면 / Then 1~4일차는 받음, 5~7일차는 아직 아님이다. | `[정상] GetSlotState — 3, 어제 수령 뒤 1~4일차 Claimed`, `[정상] GetSlotState — 3, 어제 수령 뒤 5~7일차 NotYet` |
| 완료 조건 밖 | `[경계] TryClaim — 3, 5일 전이면 ClaimedCount 4`, `[경계] TryClaim — 어제 23:59와 오늘 00:00이면 true`, `[경계] TryClaim — 오늘 15:30으로 수령하면 LastClaimedDate는 오늘 00:00`, `[경계] GetSlotState — 받은 적 없는 기록 수령 뒤 1일차 Claimed`, `[경계] GetSlotState — 받은 적 없는 기록 수령 뒤 2~7일차 NotYet`, `[경계] CanClaim — 수령 뒤 같은 날 false` |

## Play로 확인

- [x] Given 1일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 젬이 10 늘고 HUD 재화 표시가 바뀐다.
- [x] Given 3일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 골드가 1,000,000 는다.
- [x] Given 보상을 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 창은 열린 채로 그 칸에 `Check`, `CheckIcon`, `DoneCover`가 켜지고 `ClaimButton`을 누를 수 없게 되며 `MessageText` 문구가 바뀐다.
- [x] Given 보상을 받을 수 있는 계정 / When `ClaimButton`을 빠르게 두 번 누르면 / Then 보상은 한 번만 지급된다.
- [x] Given 오늘 보상을 받은 계정 / When Play를 멈췄다가 다시 로그인해 출석 창을 열면 / Then 받은 칸은 받음으로 보이고 다시 받을 수 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 8 · 경계 6 · 예외 8, 이미 동작 0 |
| Red | OK | 새 테스트 22개: 구현 없음 22 · 아직 안 함 0 · 이미 동작 0 |
| Green | OK (1번째) | 실패 22개 → 0개, 기존 테스트 94개 통과 |
| 화면 연결 | OK (1회째) | 컴파일 오류 0, 테스트 94개 통과 |
| Play 확인 | OK (1회째) | 통과 5 · 실패 0 · 사람 확인 0 |
| 완료 조건 검증 | OK | EditMode ✅ 5 / ⚠️ 0 / ❌ 0, Play ✅ 5 / ⚠️ 0 / ❌ 0 |
| Refactor | OK | 고칠 것 0개, 94개 통과(기준선과 같음), Play 재확인 없음 |
| 커밋 | (커밋 뒤 해시는 최종 보고에) | |

### 화면 연결에서 정한 것

- 없음

### Play 확인 결과

- [x] Given 1일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 젬이 10 늘고 HUD 재화 표시가 바뀐다.
  - 본 값: ClaimButton 포인터 클릭 전 gem=0, gemText='0' → 뒤 gem=10, HUD gemText='10', claimed=1, 새 오류 0
- [x] Given 3일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 골드가 1,000,000 는다.
  - 본 값: PlayerPrefs에 ClaimedCount=2, LastClaimedDate=어제를 넣고 로그인. Slot3 HL·ReadyBg=true, gold=1 → 클릭 뒤 gold=1000003, goldText='1.00M', Slot3 Check=true, claimed=3(차이 중 2는 오리 자동 공격), 새 오류 0
- [x] Given 보상을 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 창은 열린 채로 그 칸에 `Check`, `CheckIcon`, `DoneCover`가 켜지고 `ClaimButton`을 누를 수 없게 되며 `MessageText` 문구가 바뀐다.
  - 본 값: 팝업 activeInHierarchy=true, Slot1 Check/CheckIcon/DoneCover=true, HL=false, ClaimButton.interactable=false, MessageText '오늘 출석 보상을 받으세요.' → '오늘 출석 보상을 받았어요. 내일 또 오세요!', 새 오류 0
- [x] Given 보상을 받을 수 있는 계정 / When `ClaimButton`을 빠르게 두 번 누르면 / Then 보상은 한 번만 지급된다.
  - 본 값: 포인터 클릭 두 번 연달아 보낸 뒤 gem=10, claimed=1, PlayerPrefs Gem='10', ClaimedCount=1, ClaimButton.interactable=false, 새 오류 0
- [x] Given 오늘 보상을 받은 계정 / When Play를 멈췄다가 다시 로그인해 출석 창을 열면 / Then 받은 칸은 받음으로 보이고 다시 받을 수 없다.
  - 본 값: Play 재시작 후 같은 계정 로그인, Slot1 Check/CheckIcon/DoneCover=true, ClaimButton.interactable=false, 다시 눌러도 gem=10, claimed=1, 새 오류 0
