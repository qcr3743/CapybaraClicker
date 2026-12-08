# 이슈 6. 날짜가 바뀌면 다시 확인

> 근거 문서: [issues.md](issues.md#이슈-6-날짜가-바뀌면-다시-확인), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

- 규칙은 spec-fixed.md '엣지 케이스' 절의 "게임을 켜 둔 채 자정이 지남" 줄과 prd.md ADR-002를 따른다. 자정은 실시간으로 감지하지 않고, 창 열기·앱 복귀(`OnApplicationPause(false)`)·수령 버튼 세 시점에만 오늘 날짜를 다시 확인한다.
- 오늘 날짜는 지금처럼 `AttendanceManager.GetToday()` 한 곳만 정한다. 매니저가 마지막으로 확인한 날짜를 들고, `CheckDateChanged()`가 `GetToday()`와 비교해 다르면 그 날짜로 바꾸고 `OnAttendanceChanged`로 알린다. "다르면"이므로 시계를 뒤로 돌린 경우도 알린다. 받을 수 있는지 판정은 이슈 2~4의 `Attendance.CanClaim`·`GetTodayDay`·`GetSlotState`가 그대로 맡는다.
- `CheckDateChanged()`는 `void`로 정한다. 부르는 쪽(UseCase, UI)은 날짜가 바뀌었는지 알 필요가 없고, 바뀐 뒤 할 일은 `OnAttendanceChanged` 구독자가 한다. 상태를 바꿀 수 없는 경우가 없으므로 `bool Try…()` 패턴을 쓰지 않는다.
- 새 타입과 새 도메인 멤버는 없다. 기존 `AttendanceManager`에 멤버를 더하고, 기존 `ClaimAttendanceUseCase.Execute`와 `UI_AttendancePopup.Open`의 본문에 날짜 확인 호출을 더한다. 두 메서드의 시그니처는 바뀌지 않는다.
- `UI_AttendanceButton`은 바꾸지 않는다. 이미 `OnAttendanceChanged`를 구독해 `RedDot`을 다시 그리고(이슈 5), 버튼을 누르면 `UI_AttendancePopup.Open`을 부르므로 창 열기 때의 날짜 확인도 `Open`을 거친다. 앱 복귀 때 자동으로 열지 않는 동작(이슈 5)도 그대로다.
- `Attendance`, `IReadOnlyAttendance`, 저장소는 바꾸지 않는다. 마지막으로 확인한 날짜는 저장하지 않는다(ADR-003: 저장 값은 받은 칸 수와 마지막 수령일 두 개뿐).

### AttendanceManager

- 파일: `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (기존 파일에 더함)
- 테스트: Play로 확인 (MonoBehaviour 매니저, `SingletonBehaviour<T>`)

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 기존
    public event Action OnAttendanceChanged;
    public IReadOnlyList<AttendanceReward> Rewards { get; }
    protected override void Awake();
    public IReadOnlyAttendance Get();
    public bool TryClaim(DateTime today);
    public DateTime GetToday();

    // 더함: 마지막으로 확인한 오늘 날짜. Awake에서 GetToday()로 정한다. 저장하지 않는다.
    private DateTime _lastCheckedDate;

    // 바꿈: 기존 동작 끝에 _lastCheckedDate를 GetToday()로 정한다.
    // protected override void Awake();

    // 더함: GetToday()가 _lastCheckedDate와 다르면 _lastCheckedDate를 바꾸고 OnAttendanceChanged로 알린다. 같으면 아무것도 하지 않는다.
    public void CheckDateChanged();

    // 더함: 앱에 복귀할 때(pauseStatus가 false) CheckDateChanged를 부른다. 내릴 때(true)는 아무것도 하지 않는다.
    private void OnApplicationPause(bool pauseStatus);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `CheckDateChanged` | 없음 (날짜가 같으면 알리지 않는다) | — |
| `OnApplicationPause` | 없음 | — |

### ClaimAttendanceUseCase

- 파일: `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` (기존 파일, 본문만 바꿈)
- 테스트: Play로 확인 (`AttendanceManager.Instance`, `CurrencyManager.Instance`가 씬에 있어야 한다)

```csharp
public class ClaimAttendanceUseCase
{
    // 기존, 그대로
    public bool CanExecute();

    // 바꿈(시그니처 그대로): 맨 앞에서 AttendanceManager.Instance.CheckDateChanged()로 날짜를 다시 확인한 뒤
    // 기존 순서(다시 확인 → 오늘 칸의 보상 고름 → 출석 기록 저장 → 재화 지급)대로 처리한다.
    public bool Execute();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Execute` | 날짜를 다시 확인한 뒤에도 오늘 받을 수 없음 (기존과 같다) | `false`, 재화를 지급하지 않는다 |

### UI_AttendancePopup

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (기존 파일, 본문만 바꿈)
- 테스트: Play로 확인 (MonoBehaviour UI, 프리팹 연결)

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    // 바꿈(시그니처 그대로): 그리기 전에 AttendanceManager.Instance.CheckDateChanged()로 날짜 확인을 요청한다.
    public void Open();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Open` | 없음 | — |

## 테스트 시나리오

- 테스트 파일: 없음
- 이번 이슈의 「EditMode 테스트」 완료 조건은 "없음. 날짜 경계 판정은 이슈 2·3·4의 테스트로 확인한다. 날짜 바뀜 감지는 매니저(MonoBehaviour)에 있어 Play로 확인한다"이다. 더하거나 바꾸는 멤버가 모두 MonoBehaviour 매니저·UI이거나 씬의 매니저 싱글톤을 부르는 UseCase라 EditMode 테스트로 부를 수 있는 멤버가 없으므로 시나리오를 만들지 않는다.

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| 없음. 날짜 경계 판정은 이슈 2·3·4의 테스트로 확인한다. 날짜 바뀜 감지는 매니저(MonoBehaviour)에 있어 Play로 확인한다. | 없음 (이슈 2·3·4의 `Attendance.CanClaim`·`GetTodayDay`·`GetSlotState`·`TryClaim` 시나리오가 덮는다) |

## Play로 확인

- [ ] Given 오늘 보상을 받고 창을 닫은 상태 / When 기기 날짜를 다음 날로 바꾸고 앱을 내렸다가 다시 올리면 / Then `RedDot`이 켜진다(창은 자동으로 열리지 않는다).
- [ ] Given 오늘 보상을 받고 창을 닫은 상태 / When 기기 날짜를 다음 날로 바꾸고 `AttendanceButton`으로 창을 열면 / Then 다음 칸이 오늘 받을 칸으로 보이고 `ClaimButton`을 누를 수 있다.
- [ ] Given 오늘 보상을 아직 받지 않고 창을 연 채 기기 날짜를 다음 날로 바꾼 상태 / When `ClaimButton`을 누르면 / Then 새 날짜로 판정해 다음 칸의 보상을 받는다.
- [ ] Given 기기 날짜를 앞으로 돌려 받은 뒤 원래 날짜로 되돌린 상태 / When 출석 창을 열면 / Then 받을 수 없고, 앞으로 돌렸던 날짜가 지나야 다시 받을 수 있다.

## 자율 루프 STOP (1번째 실행)

- 단계: 완료 조건 검증
- 이유: 「Play로 확인」 세 번째 조건의 Given이 모호해 ⚠️(부분 충족) 1개
- 자세히:
  - gap: `Given 창이 열린 채 기기 날짜를 다음 날로 바꾼 상태 / When ClaimButton을 누르면 / Then 새 날짜로 판정해 다음 칸의 보상을 받는다 :: Given이 오늘 보상을 이미 받았는지 정하지 않았다. 받은 상태라면 창을 열 때 Refresh가 _claimButton.interactable을 false로 둔다. 창이 열려 있는 동안 날짜를 다시 확인하는 지점(창 열기, 앱 복귀, 수령 버튼) 가운데 실행되는 것이 없다. 수령 버튼은 꺼져 있어 눌러도 반응이 없으므로 '새 날짜로 판정해 다음 칸을 받는다'에 닿지 못한다. 받지 않은 상태라면 Execute 맨 앞의 CheckDateChanged와 GetToday로 새 날짜를 써서 받는다(충족). 어느 경우를 확인하는지 정해야 한다 :: Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs:94-95, Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs:18, Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs:83-93, docs/features/attendance/issues.md:187`
  - 더할 시나리오: `Play에서 확인할 것: 오늘 보상을 받은 뒤 출석 창을 연 채로 기기 날짜를 다음 날로 바꾼다. 이때 ClaimButton이 꺼진 채 남는지 보고, 그 상태에서 기대 동작이 무엇인지(버튼이 꺼져 있어도 된다 / 눌러서 다음 칸을 받아야 한다) issues.md 이슈 6의 세 번째 Play 조건에 적어 정한다. EditMode로 확인할 수 있는 빈 곳은 없다. Attendance.CanClaim 날짜 판정은 AttendanceTests가 이미 확인한다.`
  - Play 확인(1회째)에서도 같은 점이 보였다: 오늘 받은 뒤 창을 연 채 날짜를 하루 당긴 흉내 상태에서 ClaimButton.interactable=False가 남아 포인터 클릭으로는 아무 일도 없었다. `Button.onClick.Invoke()`로 누르면 새 날짜로 3일차를 받았다.
- 그때까지의 결과: 시나리오 OK(EditMode 완료 조건 없음), Red·Green SKIP, 화면 연결 OK(1회째, 테스트 121개 통과), Play 확인 OK(1회째, 통과 0 · 실패 0 · 사람 확인 4), 완료 조건 검증 STOP
- 다시 할 때: issues.md 이슈 6의 세 번째 Play 조건의 Given(오늘 이미 받았는지)과 기대 동작을 정한 뒤, 필요하면 화면 연결(4단계)부터 사람이 직접 다시 부른다

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | EditMode 완료 조건 없음, 시나리오 0 |
| Red | SKIP | EditMode 완료 조건 없음 |
| Green | SKIP | EditMode 완료 조건 없음 |
| 화면 연결 | OK (1회째) | 컴파일 오류 0, 테스트 121개 통과 |
| Play 확인 | OK (2회째) | 통과 0 · 실패 0 · 사람 확인 4. 1번째 실행이 검증에서 STOP한 뒤 세 번째 조건의 Given을 "오늘 보상을 아직 받지 않고"로 정해(커밋 716ff46) 다시 확인함 |
| 완료 조건 검증 | OK | EditMode ✅ 0 / ⚠️ 0 / ❌ 0, Play ✅ 4 / ⚠️ 0 / ❌ 0 |
| Refactor | OK | 고칠 것 0개, 121개 통과(기준선과 같음) |
| 커밋 | (커밋 뒤 해시는 최종 보고에) | |

### 화면 연결에서 정한 것

- 씬·프리팹 연결은 바꾸지 않음: 새 SerializeField가 없고, AttendanceManager는 이미 GameScene에 있으며 UI_AttendanceButton은 이미 Open과 OnAttendanceChanged에 연결돼 있음 (issue-6.md 시그니처대로)

### Play 확인 결과

모든 조건이 기기 날짜를 바꿔야 해 Editor에서 확인하지 못했다. PC 시계는 바꾸지 않았고, 저장된 날짜를 하루 당겨 흉내 낸 결과는 네 조건 모두 조건과 맞았다.

- [ ] (사람 확인) Given 오늘 보상을 받고 창을 닫은 상태 / When 기기 날짜를 다음 날로 바꾸고 앱을 내렸다가 다시 올리면 / Then `RedDot`이 켜진다(창은 자동으로 열리지 않는다).
  - Editor에서 못 한 이유: 기기 날짜 변경과 앱 백그라운드·복귀가 필요함 (흉내: OnApplicationPause(false) 뒤 RedDot=True, popup=False, 새 오류 0)
  - 볼 것: 기기에서 오늘 보상을 받고 출석 창을 닫는다. 기기 날짜를 다음 날로 바꾼 뒤 앱을 내렸다가 다시 올린다. HUD/TopBar/AttendanceButton/RedDot이 켜지고 UI_AttendancePopup이 저절로 열리지 않는지 본다.
- [ ] (사람 확인) Given 오늘 보상을 받고 창을 닫은 상태 / When 기기 날짜를 다음 날로 바꾸고 `AttendanceButton`으로 창을 열면 / Then 다음 칸이 오늘 받을 칸으로 보이고 `ClaimButton`을 누를 수 있다.
  - Editor에서 못 한 이유: 기기 날짜 변경이 필요함 (흉내: Slot2/Highlight=True, ReadyBg=True, ClaimButton.interactable=True, RedDot=True, 새 오류 0)
  - 볼 것: 기기에서 오늘 보상을 받고 창을 닫는다. 기기 날짜를 다음 날로 바꾸고 HUD의 AttendanceButton을 누른다. 다음 칸(예: 1일차를 받았다면 Slot2)의 Highlight가 켜져 오늘 받을 칸으로 보이는지, ClaimButton을 누를 수 있는지 본다.
- [ ] (사람 확인) Given 오늘 보상을 아직 받지 않고 창을 연 채 기기 날짜를 다음 날로 바꾼 상태 / When `ClaimButton`을 누르면 / Then 새 날짜로 판정해 다음 칸의 보상을 받는다.
  - Editor에서 못 한 이유: 창을 연 채 기기 날짜를 바꿔야 함 (흉내: 포인터 클릭 뒤 claimed=2, LastClaimedDate=새 날짜, Gem 10→30, Slot2/Check=True, 새 오류 0)
  - 볼 것: 기기에서 오늘 보상을 받지 않은 채 출석 창을 열어 둔다. 창을 연 채로 기기 날짜를 다음 날로 바꾸고 ClaimButton을 누른다. 받은 칸 다음 칸의 보상이 재화에 더해지는지, 그 칸에 Check가 켜지는지, 다시 열었을 때 그날 다시 받을 수 없는지 본다.
- [ ] (사람 확인) Given 기기 날짜를 앞으로 돌려 받은 뒤 원래 날짜로 되돌린 상태 / When 출석 창을 열면 / Then 받을 수 없고, 앞으로 돌렸던 날짜가 지나야 다시 받을 수 있다.
  - Editor에서 못 한 이유: 기기 날짜를 앞으로 돌렸다가 되돌려야 함 (흉내: ClaimButton.interactable=False, RedDot=False, CanClaim은 돌렸던 날짜까지 False·다음 날 True, 새 오류 0)
  - 볼 것: 기기 날짜를 며칠 앞으로 돌려 보상을 받는다. 원래 날짜로 되돌린 뒤 출석 창을 열어 ClaimButton이 꺼져 있는지 본다. 그다음 날짜를 하루씩 넘기며, 앞으로 돌렸던 날짜까지는 받을 수 없고 그 다음 날부터 받을 수 있는지 본다.
