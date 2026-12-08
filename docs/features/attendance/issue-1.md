# 이슈 1. 출석 창 열고 닫기와 7일 보상 표시

> 근거 문서: [issues.md](issues.md#이슈-1-출석-창-열고-닫기와-7일-보상-표시), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

### AttendanceReward

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` (새 파일)
- 테스트: EditMode
- `UpgradeSpec`처럼 Inspector에서 넣고 코드에서는 읽기만 하는 보상 한 줄이다.

```csharp
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // 보상 재화 종류
    public CurrencyType CurrencyType { get; }

    // 보상 양
    public double Amount { get; }
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `CurrencyType`, `Amount` | 없음 (값 검사는 `AttendanceRewardTableSO.Validate`가 한다) | — |

### AttendanceRewardTableSO

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` (새 파일)
- 에셋: `Assets/07_Data/AttendanceRewardTable.asset`. 값은 spec-fixed.md의 '보상' 절을 따른다.
- 테스트: EditMode
- `UpgradeManager`는 테이블 검사를 매니저 안에 두지만, 이슈 1의 완료 조건을 EditMode 테스트로 확인하려고 검사를 테이블의 `Validate`로 둔다. 매니저는 부르기만 한다.

```csharp
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    // 1일차부터 차례대로 담긴 보상
    public IReadOnlyList<AttendanceReward> Rewards { get; }

    // 문제가 있으면 무엇이 문제인지 적어 예외를 던진다
    public void Validate();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Validate` | 줄 수가 `DayCount`(7)가 아님 | `InvalidOperationException` (메시지에 에셋 이름과 지금 줄 수) |
| `Validate` | 양이 0 이하, NaN, 무한대 | `InvalidOperationException` (메시지에 몇 일차인지와 그 값) |
| `Validate` | 재화 종류가 정의되지 않음 (`CurrencyType.Count` 등) | `InvalidOperationException` (메시지에 몇 일차인지와 그 값) |
| `Rewards` | 없음 | — |

### AttendanceManager

- 파일: `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (새 파일)
- 씬: GameScene `--- Manager ---/AttendanceManager`
- 테스트: Play로 확인

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 테이블의 7줄을 그대로 내보낸다
    public IReadOnlyList<AttendanceReward> Rewards { get; }

    // 테이블 연결 확인 → Validate → 이메일이 없으면 경고 후 LoginScene
    protected override void Awake();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Awake` | `_rewardTable`이 연결되지 않음 | `InvalidOperationException` |
| `Awake` | 테이블의 `Validate` 실패 | 그 예외가 그대로 올라간다 |
| `Awake` | 로그인한 이메일이 없음 | `Debug.LogWarning` 후 LoginScene을 연다(이미 열려 있으면 다시 열지 않는다) |

### UI_AttendancePopup

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (새 파일), `UI_AttendancePopup` 프리팹 루트
- 테스트: Play로 확인

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    // Slot1~Slot7을 하나씩 연결한다(Slot7은 Window/Days 밖)
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;

    // 7칸에 보상을 그리고 창을 켠다
    public void Open();

    // 창을 끈다
    public void Close();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Open` | `_slots`가 7칸이 아니게 연결됨 | `Debug.LogError` |

### UI_AttendanceSlot

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` (새 파일), `Slot1`~`Slot7` 각각
- 테스트: Play로 확인
- `Coin` 아이콘은 이번 이슈에서 바꾸지 않는다.

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    // Amount
    [SerializeField] private TextMeshProUGUI _amountText;

    // Check, CheckIcon, DoneCover, Highlight, ReadyBg(Slot7은 ReadyGlow)
    [SerializeField] private GameObject[] _stateObjects;

    // 양을 NumberExtension 표기로 쓰고 상태 자식을 모두 끈다
    public void SetReward(AttendanceReward reward);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `SetReward` | 없음 | — |

### UI_AttendanceButton

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` (새 파일), HUD의 `AttendanceButton`
- 테스트: Play로 확인

```csharp
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    // 누르면 _popup.Open()
    [SerializeField] private UI_AttendancePopup _popup;
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 버튼 클릭 | 없음 | — |

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`
- Unity는 목록의 빈 줄을 `null`이 아닌 기본값(양 0)으로 채우므로 `null` 줄은 따로 검사하지 않는다. 빈 줄은 "양이 0 이하"로 걸린다.

### AttendanceReward

- [x] [정상] AttendanceReward — 재화 종류 Gem, 양 10을 넣으면 `CurrencyType`은 Gem, `Amount`는 10이다

### AttendanceRewardTableSO.Rewards

- [x] [정상] AttendanceRewardTableSO.Rewards — spec-fixed.md '보상' 절의 7줄을 넣으면 1일차부터 넣은 순서대로 돌려준다(3일차는 Gold 1,000,000)

### AttendanceRewardTableSO.Validate

- [x] [정상] AttendanceRewardTableSO.Validate — spec-fixed.md '보상' 절의 7줄(양이 모두 0보다 큼)이면 예외를 던지지 않는다
- [x] [경계] AttendanceRewardTableSO.Validate — 6줄이면 InvalidOperationException을 던진다
- [x] [경계] AttendanceRewardTableSO.Validate — 8줄이면 InvalidOperationException을 던진다
- [x] [경계] AttendanceRewardTableSO.Validate — 0줄이면 InvalidOperationException을 던진다
- [x] [경계] AttendanceRewardTableSO.Validate — 줄 수가 6이면 예외 메시지에 지금 줄 수 6이 들어 있다
- [x] [경계] AttendanceRewardTableSO.Validate — 7일차 양만 0이면 InvalidOperationException을 던진다
- [x] [경계] AttendanceRewardTableSO.Validate — 1일차 양만 0이면 InvalidOperationException을 던진다
- [x] [예외] AttendanceRewardTableSO.Validate — 3일차 양이 -10이면 InvalidOperationException을 던진다
- [x] [예외] AttendanceRewardTableSO.Validate — 3일차 양이 -10이면 예외 메시지에 3일차와 값 -10이 들어 있다
- [x] [예외] AttendanceRewardTableSO.Validate — 양이 NaN인 줄이 있으면 InvalidOperationException을 던진다
- [x] [예외] AttendanceRewardTableSO.Validate — 양이 양의 무한대인 줄이 있으면 InvalidOperationException을 던진다
- [x] [예외] AttendanceRewardTableSO.Validate — 재화 종류가 `CurrencyType.Count`인 줄이 있으면 InvalidOperationException을 던진다

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given 7줄이고 양이 모두 0보다 큰 보상 테이블 / When 테이블을 검사하면 / Then 예외가 나지 않는다. | `[정상] Validate — spec-fixed.md '보상' 절의 7줄이면 예외를 던지지 않는다` |
| Given 6줄 또는 8줄인 보상 테이블 / When 테이블을 검사하면 / Then 예외가 난다. | `[경계] Validate — 6줄이면 …`, `[경계] Validate — 8줄이면 …` |
| Given 양이 0 이하인 줄이 있는 보상 테이블 / When 테이블을 검사하면 / Then 예외가 난다. | `[경계] Validate — 7일차 양만 0이면 …`, `[경계] Validate — 1일차 양만 0이면 …`, `[예외] Validate — 3일차 양이 -10이면 …` |
| 완료 조건 밖 | `[정상] AttendanceReward — …`, `[정상] Rewards — …`, `[경계] Validate — 0줄이면 …`, `[경계] Validate — 줄 수 6이면 메시지에 …`, `[예외] Validate — 메시지에 3일차와 값 …`, `[예외] Validate — NaN …`, `[예외] Validate — 무한대 …`, `[예외] Validate — CurrencyType.Count …` |

## Play로 확인

- [ ] Given GameScene에 로그인해 들어온 상태 / When HUD의 `AttendanceButton`을 누르면 / Then `UI_AttendancePopup`이 열린다.
- [ ] Given 출석 창이 열린 상태 / When `CloseButton`을 누르면 / Then 창이 닫힌다.
- [ ] Given 출석 창이 열린 상태 / When 7칸을 보면 / Then `Slot1`~`Slot7`에 1~7일차 보상 양이 `NumberExtension` 표기로 보인다(3일차는 골드 1,000,000을 줄인 표기).
- [ ] Given 출석 창이 열린 상태 / When 칸의 상태 자식을 보면 / Then `Check`, `CheckIcon`, `DoneCover`, `Highlight`, `ReadyBg`, `ReadyGlow`가 모두 꺼져 있다.
- [ ] Given `AttendanceManager`에 테이블이 연결되지 않았거나 테이블이 7줄이 아닌 상태 / When Play를 시작하면 / Then Console에 무엇이 문제인지 적힌 예외가 나온다.
- [ ] Given 로그인하지 않은 상태 / When GameScene을 바로 Play하면 / Then 경고가 남고 LoginScene이 열린다.
