# 이슈 1. 손 클릭으로 피버 게이지 채우기

> 근거 문서: [issues.md](issues.md#이슈-1-손-클릭으로-피버-게이지-채우기), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

- 지금 코드에 `Outgame/Fever`, `UI/Fever`, `Tests/Editor/Fever` 폴더와 피버 타입이 하나도 없다. 아래는 모두 새로 만든다(`Capybara`만 기존 파일).
- 이번 이슈의 범위만 정한다. `RemainingTime`, `Duration`, `DamageMultiplier`(읽기), `FeverManager.DamageMultiplier`, `UI_FeverGauge`의 `Banner`·스프라이트 처리는 이슈 2, `Tick`은 이슈 3에서 더한다.
- `IsActive`는 issues.md 이슈 2의 Domain 목록에 있지만, 이슈 1의 첫 완료 조건(`IsActive` false)이 읽으므로 이번에 정한다. 이번 이슈에서는 피버를 시작하지 않으므로 늘 false다. ADR-001의 `RemainingTime > 0` 계산은 이슈 2에서 `RemainingTime`과 함께 넣는다.

### IReadOnlyFever

- 파일: `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs` (새 파일)
- 테스트: EditMode (`Fever`를 통해 확인)
- `IReadOnlyUpgrade`·`IReadOnlyAttendance`처럼 `get`만 둔다. `TryAddClick`은 상태를 바꾸므로 넣지 않는다.

```csharp
// 피버 게이지의 누른 횟수·필요 클릭 수·피버 여부·게이지 비율·표시 퍼센트를 읽기만 하는 약속.
public interface IReadOnlyFever
{
    // 필요 클릭 수 (1 이상)
    int RequiredClicks { get; }

    // 피버가 아닐 때 손 클릭으로 맞힌 횟수 (0~RequiredClicks)
    int ClickCount { get; }

    // 피버 중인지
    bool IsActive { get; }

    // 게이지 비율 (0~1). 피버가 아니면 ClickCount ÷ RequiredClicks (float 나눗셈)
    float GaugeRatio { get; }

    // 표시 퍼센트. 피버가 아니면 정수 나눗셈 ClickCount * 100 / RequiredClicks (prd.md ADR-006)
    int DisplayPercent { get; }
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 모든 프로퍼티 | 없음 | — |

### Fever

- 파일: `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` (새 파일)
- 테스트: EditMode
- 생성자 매개변수와 예외 타입은 prd.md ADR-001을 그대로 따른다(`Fever(int requiredClicks, float duration, double damageMultiplier)`, 어기면 `ArgumentException`). `Upgrade`처럼 "0보다 큼"은 `!(x > 0)`으로 검사해 NaN도 막는다. 메시지에 무엇이 잘못됐는지와 그 값을 적고 `paramName`에 매개변수 이름을 넣는다.
- `duration`과 `damageMultiplier`는 이번 이슈에서 생성자 검사에만 쓰고 공개 프로퍼티로 내보내지 않는다(읽기는 이슈 2).
- `Upgrade`는 종류로 구별하려고 `IEquatable<T>`를 구현하지만, `Fever`는 `Attendance`처럼 매니저가 하나만 들고 구별할 키가 없으므로 구현하지 않는다.
- 누른 횟수를 받는 생성자는 두지 않는다. 저장하지 않으므로 늘 0에서 시작한다(ADR-005).

```csharp
// 피버 게이지의 누른 횟수를 들고, 손 클릭으로 채우며 게이지 비율과 표시 퍼센트를 계산하는 엔티티.
public class Fever : IReadOnlyFever
{
    // 필요 클릭 수 1 이상, 지속 시간·대미지 배율 0보다 큼을 검사하고 누른 횟수 0으로 시작한다
    public Fever(int requiredClicks, float duration, double damageMultiplier);

    public int RequiredClicks { get; }

    public int ClickCount { get; private set; }

    // 이번 이슈에서는 피버를 시작하지 않으므로 늘 false
    public bool IsActive { get; }

    // ClickCount ÷ RequiredClicks (float 나눗셈)
    public float GaugeRatio { get; }

    // ClickCount * 100 / RequiredClicks (정수 나눗셈, ADR-006)
    public int DisplayPercent { get; }

    // 누른 횟수가 필요 클릭 수보다 작으면 1 더하고 true, 이미 필요 클릭 수면 바꾸지 않고 false
    public bool TryAddClick();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | `requiredClicks`가 1보다 작음 (0, -1) | `ArgumentException` (`ParamName` = `requiredClicks`) |
| 생성자 | `duration`이 0보다 크지 않음 (0, -1, NaN) | `ArgumentException` (`ParamName` = `duration`) |
| 생성자 | `damageMultiplier`가 0보다 크지 않음 (0, -1, NaN) | `ArgumentException` (`ParamName` = `damageMultiplier`) |
| `TryAddClick` | 누른 횟수가 이미 필요 클릭 수 | `false`, 누른 횟수 그대로 |
| `RequiredClicks`, `ClickCount`, `IsActive`, `GaugeRatio`, `DisplayPercent` | 없음 | — |

### FeverSettingsSO

- 파일: `Assets/01_Script/Outgame/Fever/4.Domain/FeverSettingsSO.cs` (새 파일)
- 에셋: `Assets/07_Data/FeverSettings.asset`. 값은 spec-fixed.md의 '기획 값' 절을 따른다.
- 테스트: Play로 확인 (값을 담기만 한다. 범위 검사는 `Fever` 생성자 한 곳에서 한다, ADR-001)
- `UpgradeSpecTableSO`처럼 이름 끝에 `SO`, `[SerializeField] private` 필드와 읽기 프로퍼티, `CreateAssetMenu`를 둔다. 프로퍼티 타입은 `Fever` 생성자 매개변수 타입과 맞춘다.

```csharp
// 피버의 필요 클릭 수·지속 시간·대미지 배율 기획 값을 담는 ScriptableObject.
[CreateAssetMenu(fileName = "FeverSettings", menuName = "CapybaraClicker/Fever Settings")]
public class FeverSettingsSO : ScriptableObject
{
    [SerializeField] private int _requiredClicks;
    [SerializeField] private float _duration;
    [SerializeField] private double _damageMultiplier;

    // 게이지를 가득 채우는 손 클릭 횟수
    public int RequiredClicks { get; }

    // 피버가 이어지는 게임 시간(초)
    public float Duration { get; }

    // 피버 동안 대미지에 곱하는 값
    public double DamageMultiplier { get; }
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 모든 프로퍼티 | 없음 (값 검사는 `Fever` 생성자가 한다) | — |

### FeverManager

- 파일: `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs` (새 파일)
- 씬: GameScene `--- Manager ---/FeverManager`
- 테스트: Play로 확인
- `AttendanceManager`처럼 `SingletonBehaviour<T>`를 상속하고 `Awake`에서 연결을 확인한다. 저장소와 계정 확인은 없다(ADR-005). `AddClick`은 `Capybara`가 결과를 쓰지 않으므로 `void`다.

```csharp
// 피버 기획 값 연결을 확인해 Fever를 만들어 들고, 손 클릭으로 게이지를 채우면 알리는 매니저. 저장하지 않는다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSettingsSO _settings;

    // 누른 횟수가 바뀌면 알린다. 누가 듣는지는 모른다.
    public event Action OnFeverChanged;

    // 중복 인스턴스면 아무것도 안 함 → _settings 연결 확인 → 그 값으로 new Fever(...)
    protected override void Awake();

    // 피버 상태를 읽기 전용으로 돌려준다
    public IReadOnlyFever Get();

    // Fever.TryAddClick()이 true면 OnFeverChanged를 낸다
    public void AddClick();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Awake` | `_settings`가 연결되지 않음 | `InvalidOperationException` (기획 값이 연결되지 않았다는 메시지) |
| `Awake` | 기획 값이 범위 밖 | `Fever` 생성자의 `ArgumentException`이 그대로 올라간다 |
| `Awake` | 로그인한 이메일이 없음 | 아무것도 하지 않는다(계정을 확인하지 않는다, ADR-005) |
| `AddClick` | 누른 횟수가 이미 필요 클릭 수 | 바꾸지 않고 알리지 않는다 |
| `Get` | 없음 | — |

### Capybara (기존 파일에 더함)

- 파일: `Assets/01_Script/Ingame/Capybara/Capybara.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- 시그니처는 바꾸지 않는다. `Hit`의 맨 마지막(골드·피드백 뒤)에 `clickType == ClickType.Manual`이면 `FeverManager.Instance.AddClick()`을 부른다. 대미지 배율 곱하기는 이슈 2에서 한다. `Clicker`·`AutoClicker`는 고치지 않는다.

```csharp
public class Capybara : MonoBehaviour
{
    // 골드 → 피드백 → (손 클릭이면) FeverManager.Instance.AddClick()
    public void Hit(double damage, Vector2 hitPosition, ClickType clickType);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Hit` | `clickType`이 `ClickType.Auto` | 게이지를 채우지 않는다 |

### UI_FeverGauge

- 파일: `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` (새 파일), `UI_FeverGauge` 프리팹 루트
- 테스트: Play로 확인
- `Update`는 두지 않는다. `Banner`와 `Fill` 스프라이트는 이번 이슈에서 건드리지 않는다(프리팹 기본값: `Banner` 꺼짐, `Main_FeverGaugeFill`).

```csharp
// 피버 변경 알림을 받아 게이지 Fill과 Percent를 다시 그리는 화면.
public class UI_FeverGauge : MonoBehaviour
{
    // Gauge/Fill
    [SerializeField] private Image _fill;

    // Gauge/Percent
    [SerializeField] private TextMeshProUGUI _percent;

    // OnFeverChanged를 구독하고 한 번 그린다
    private void Start();

    // OnFeverChanged 구독을 해제한다
    private void OnDestroy();

    // Get()을 읽어 _fill.fillAmount = GaugeRatio, _percent = DisplayPercent + "%"
    private void Refresh();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `OnDestroy` | `FeverManager.Instance`가 이미 없음 | 해제를 건너뛴다 |
| `Start`, `Refresh` | 없음 | — |

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (대상: `Fever`, `IReadOnlyFever`)
- 기본 값은 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2다(spec-fixed.md의 '기획 값' 절). "누른 횟수 N"은 새 `Fever`에서 `TryAddClick()`을 N번 부른 상태다.

### Fever 생성자

- [x] [정상] Fever 생성자 — 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2로 만들면 `ClickCount`는 0이다
- [x] [정상] Fever 생성자 — 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2로 만들면 `IsActive`는 false다
- [x] [정상] Fever 생성자 — 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2로 만들면 `GaugeRatio`는 0이다
- [x] [정상] Fever 생성자 — 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2로 만들면 `DisplayPercent`는 0이다
- [x] [정상] Fever.RequiredClicks — 필요 클릭 수 30으로 만들면 30이다
- [x] [경계] Fever 생성자 — 필요 클릭 수 1이면 예외를 던지지 않는다
- [x] [경계] Fever 생성자 — 필요 클릭 수 0이면 `ParamName`이 `requiredClicks`인 ArgumentException을 던진다
- [x] [경계] Fever 생성자 — 지속 시간 0이면 `ParamName`이 `duration`인 ArgumentException을 던진다
- [x] [경계] Fever 생성자 — 대미지 배율 0이면 `ParamName`이 `damageMultiplier`인 ArgumentException을 던진다
- [x] [경계] Fever 생성자 — 지속 시간 0.01이면 예외를 던지지 않는다
- [x] [경계] Fever 생성자 — 대미지 배율 0.5이면 예외를 던지지 않는다
- [x] [예외] Fever 생성자 — 필요 클릭 수 -1이면 ArgumentException을 던진다
- [x] [예외] Fever 생성자 — 지속 시간 -1이면 ArgumentException을 던진다
- [x] [예외] Fever 생성자 — 대미지 배율 -1이면 ArgumentException을 던진다
- [x] [예외] Fever 생성자 — 지속 시간이 NaN이면 ArgumentException을 던진다
- [x] [예외] Fever 생성자 — 대미지 배율이 NaN이면 ArgumentException을 던진다

### Fever.TryAddClick

- [x] [정상] Fever.TryAddClick — 필요 클릭 수 30인 새 Fever에서 1번 부르면 true를 돌려준다
- [x] [정상] Fever.TryAddClick — 필요 클릭 수 30인 새 Fever에서 1번 부르면 `ClickCount`는 1이다
- [x] [경계] Fever.TryAddClick — 필요 클릭 수 30, 누른 횟수 28에서 부르면 `ClickCount`는 29다
- [x] [경계] Fever.TryAddClick — 필요 클릭 수 30, 누른 횟수 29에서 부르면 true를 돌려준다
- [x] [경계] Fever.TryAddClick — 필요 클릭 수 30, 누른 횟수 29에서 부르면 `ClickCount`는 30이다
- [x] [경계] Fever.TryAddClick — 필요 클릭 수 1인 새 Fever에서 2번째로 부르면 false를 돌려준다
- [x] [예외] Fever.TryAddClick — 필요 클릭 수 30, 누른 횟수 30에서 부르면 false를 돌려준다
- [x] [예외] Fever.TryAddClick — 필요 클릭 수 30, 누른 횟수 30에서 부르면 `ClickCount`는 30 그대로다

### Fever.GaugeRatio

- [x] [정상] Fever.GaugeRatio — 필요 클릭 수 30, 누른 횟수 15면 0.5다
- [x] [경계] Fever.GaugeRatio — 필요 클릭 수 30, 누른 횟수 29에서 `TryAddClick()`을 부르면 1이다

### Fever.DisplayPercent

- [x] [정상] Fever.DisplayPercent — 필요 클릭 수 30인 새 Fever에서 `TryAddClick()`을 1번 부르면 3이다
- [x] [정상] Fever.DisplayPercent — 필요 클릭 수 100, 누른 횟수 52에서 `TryAddClick()`을 부르면 53이다(ADR-006, 소수로 계산하면 52가 되는 값)
- [x] [정상] Fever.DisplayPercent — 필요 클릭 수 100, 누른 횟수 59면 59다(ADR-006, `float`으로 계산하면 58이 되는 값)
- [x] [경계] Fever.DisplayPercent — 필요 클릭 수 30, 누른 횟수 28에서 `TryAddClick()`을 부르면 96이다
- [x] [경계] Fever.DisplayPercent — 필요 클릭 수 30, 누른 횟수 29에서 `TryAddClick()`을 부르면 100이다

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2 / When `Fever`를 만들면 / Then `ClickCount` 0, `IsActive` false, `GaugeRatio` 0, `DisplayPercent` 0이다. | `[정상] Fever 생성자 — … ClickCount는 0`, `[정상] Fever 생성자 — … IsActive는 false`, `[정상] Fever 생성자 — … GaugeRatio는 0`, `[정상] Fever 생성자 — … DisplayPercent는 0` |
| Given 필요 클릭 수 0 (또는 -1) / When `Fever`를 만들면 / Then 예외가 난다. | `[경계] Fever 생성자 — 필요 클릭 수 0이면 …`, `[예외] Fever 생성자 — 필요 클릭 수 -1이면 …` |
| Given 지속 시간 0 (또는 -1) / When `Fever`를 만들면 / Then 예외가 난다. | `[경계] Fever 생성자 — 지속 시간 0이면 …`, `[예외] Fever 생성자 — 지속 시간 -1이면 …` |
| Given 대미지 배율 0 (또는 -1) / When `Fever`를 만들면 / Then 예외가 난다. | `[경계] Fever 생성자 — 대미지 배율 0이면 …`, `[예외] Fever 생성자 — 대미지 배율 -1이면 …` |
| Given 필요 클릭 수 30인 새 `Fever` / When `TryAddClick()`을 1번 부르면 / Then true를 돌려주고 `ClickCount` 1, `DisplayPercent` 3이다. | `[정상] Fever.TryAddClick — … 1번 부르면 true`, `[정상] Fever.TryAddClick — … ClickCount는 1`, `[정상] Fever.DisplayPercent — … 1번 부르면 3` |
| Given 필요 클릭 수 30, 누른 횟수 28 / When `TryAddClick()`을 부르면 / Then `ClickCount` 29, `DisplayPercent` 96이다. | `[경계] Fever.TryAddClick — 누른 횟수 28에서 … ClickCount는 29`, `[경계] Fever.DisplayPercent — 누른 횟수 28에서 … 96` |
| Given 필요 클릭 수 30, 누른 횟수 29 / When `TryAddClick()`을 부르면 / Then `ClickCount` 30, `GaugeRatio` 1, `DisplayPercent` 100이다. | `[경계] Fever.TryAddClick — 누른 횟수 29에서 … ClickCount는 30`, `[경계] Fever.GaugeRatio — 누른 횟수 29에서 … 1`, `[경계] Fever.DisplayPercent — 누른 횟수 29에서 … 100` |
| Given 필요 클릭 수 30, 누른 횟수 30 / When `TryAddClick()`을 부르면 / Then false를 돌려주고 `ClickCount`는 30 그대로다. | `[예외] Fever.TryAddClick — 누른 횟수 30에서 … false`, `[예외] Fever.TryAddClick — 누른 횟수 30에서 … ClickCount는 30 그대로` |
| Given 필요 클릭 수 100, 누른 횟수 52 / When `TryAddClick()`을 부르면 / Then `DisplayPercent` 53이다(ADR-006, 소수로 계산하면 52가 되는 값). | `[정상] Fever.DisplayPercent — 필요 클릭 수 100, 누른 횟수 52에서 … 53` |
| 완료 조건 밖 | `[정상] Fever.RequiredClicks — 30`, `[경계] Fever 생성자 — 필요 클릭 수 1이면 예외 없음`, `[경계] Fever 생성자 — 지속 시간 0.01이면 예외 없음`, `[경계] Fever 생성자 — 대미지 배율 0.5이면 예외 없음`, `[예외] Fever 생성자 — 지속 시간 NaN`, `[예외] Fever 생성자 — 대미지 배율 NaN`, `[경계] Fever.TryAddClick — 누른 횟수 29에서 true`, `[경계] Fever.TryAddClick — 필요 클릭 수 1에서 2번째 false`, `[정상] Fever.GaugeRatio — 누른 횟수 15면 0.5`, `[정상] Fever.DisplayPercent — 필요 클릭 수 100, 누른 횟수 59면 59` |

## Play로 확인

- [x] Given 로그인해 GameScene에 들어온 직후 / When 화면을 보면 / Then HUD 위쪽에 `Gauge`가 보이고 `Fill`이 비어 있으며 `Percent`는 `0%`, `Banner`는 꺼져 있다.
- [x] Given 게이지 0% / When 카피바라를 손으로 1번 누르면 / Then `Fill`이 1/30만큼 차고 `Percent`가 `3%`가 된다.
- [x] Given 게이지 3% / When 카피바라가 아닌 빈 곳을 누르면 / Then `Fill`과 `Percent`가 그대로다.
- [x] Given 게이지 3% / When 누르지 않고 오리 공격이 5번 지나가도록 기다리면 / Then `Fill`과 `Percent`가 `3%` 그대로다(오리는 채우지 않고 게이지는 줄지 않는다).
- [x] Given 게이지 0% / When 카피바라를 손으로 30번 누르면 / Then `Percent`가 `100%`, `Fill`이 가득 찬다. `Banner`는 꺼져 있다(피버 시작은 이슈 2).
- [x] Given 게이지 100% / When 카피바라를 손으로 1번 더 누르면 / Then `Percent`는 `100%` 그대로다.
- [x] Given `FeverManager`에 `FeverSettings`가 연결되지 않은 상태 / When Play를 시작하면 / Then Console에 기획 값이 연결되지 않았다는 예외가 나온다.
- [x] Given 로그인하지 않은 상태 / When GameScene을 바로 Play하면 / Then 다른 매니저의 경고와 함께 LoginScene이 열리고, `FeverManager` 때문에 생기는 오류는 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 11 · 경계 13 · 예외 7, 이미 동작 0 |
| Red | OK | 새 테스트 31개: 구현 없음 31 · 아직 안 함 0 · 이미 동작 0 |
| Green | OK (1번째) | 실패 31개 → 0개, 기존 테스트 포함 152개 통과 |
| 화면 연결 | OK (1회째) | 컴파일 오류 0, 테스트 152개 통과 |
| Play 확인 | OK (1회째) | 통과 8 · 실패 0 · 사람 확인 0 |
| 완료 조건 검증 | OK | EditMode ✅ 9 / ⚠️ 0 / ❌ 0, Play ✅ 8 / ⚠️ 0 / ❌ 0 |
| Refactor | OK | 2개 찾음, 0개 적용(2개 건너뜀), 152개 통과(기준선과 같음), Play 재확인 필요 없음 |
| 커밋 | (커밋 뒤 해시는 최종 보고에) | |

### 화면 연결에서 정한 것

- FeverManager의 기획 값 미연결 예외 메시지: "FeverManager: 피버 기획 값(FeverSettingsSO)이 연결되지 않았습니다." (AttendanceManager의 메시지 형식을 따름, spec-fixed.md에 문구 없음)
- FeverManager 오브젝트는 `--- Manager ---` 아래 마지막 자식(AttendanceManager 다음)에 Transform 기본값으로 둠 (자리 순서는 spec-fixed.md에 없음)
- UI_FeverGauge 컴포넌트는 프리팹 에셋 루트에 붙이고 _fill=Gauge/Fill, _percent=Gauge/Percent를 연결함 (씬 인스턴스 오버라이드가 아님)
- GameScene UI_FeverGauge 인스턴스에서 m_AnchoredPosition(-540, -1200) 오버라이드만 Revert함. 나머지 루트 RectTransform 기본 오버라이드와 Percent m_TextStyleHashCode 오버라이드는 그대로 둠. 되돌린 뒤 Gauge는 HUD TopBar 바로 아래 화면 위쪽에 있음
- 씬 저장 뒤 EditMode 테스트 실행 중 'Scene(s) Have Been Modified' 모달이 떠 'Don't Save'를 누름. 저장된 변경(FeverManager 연결, UI_FeverGauge 컴포넌트, AnchoredPosition (0,0))이 남아 있음을 다시 열어 확인함
- 폰트 에셋(Assets/06_Font) 변경 없음

### Play 확인 결과

- [x] Given 로그인해 GameScene에 들어온 직후 / When 화면을 보면 / Then HUD 위쪽에 `Gauge`가 보이고 `Fill`이 비어 있으며 `Percent`는 `0%`, `Banner`는 꺼져 있다.
  - 본 값: Gauge 화면 사각형 (31,2127)~(1049,2203), TopBar(y 2212~2385) 바로 아래. Fill.fillAmount=0, Percent='0%', Banner.activeInHierarchy=false, 새 오류 0
- [x] Given 게이지 0% / When 카피바라를 손으로 1번 누르면 / Then `Fill`이 1/30만큼 차고 `Percent`가 `3%`가 된다.
  - 본 값: InputSystem.QueueStateEvent로 Mouse 누름·뗌을 카피바라(571,1531)에 넣어 Clicker를 거침(simulate_pointer는 Mouse 상태를 바꾸지 못함). fillAmount=0.0333333351, Percent='3%', ClickCount=1, 새 오류 0
- [x] Given 게이지 3% / When 카피바라가 아닌 빈 곳을 누르면 / Then `Fill`과 `Percent`가 그대로다.
  - 본 값: 빈 곳 (150,1950)(OverlapPoint=null)에 QueueStateEvent로 누름·뗌. fillAmount=0.0333333351, Percent='3%', ClickCount=1, 새 오류 0
- [x] Given 게이지 3% / When 누르지 않고 오리 공격이 5번 지나가도록 기다리면 / Then `Fill`과 `Percent`가 `3%` 그대로다(오리는 채우지 않고 게이지는 줄지 않는다).
  - 본 값: Time.time 88.14→94.73 동안 골드 81→87(오리 공격 6번). fillAmount=0.0333333351, Percent='3%', ClickCount=1, 새 오류 0
- [x] Given 게이지 0% / When 카피바라를 손으로 30번 누르면 / Then `Percent`가 `100%`, `Fill`이 가득 찬다. `Banner`는 꺼져 있다(피버 시작은 이슈 2).
  - 본 값: Unity가 OS 포커스를 잃어 포인터 흉내가 Clicker에 닿지 않아, 카피바라 위 월드 좌표로 `Capybara.Hit(1, …, ClickType.Manual)`을 직접 30번 부름(Clicker의 입력 처리는 거치지 않음). fillAmount=1, Percent='100%', Banner=false, ClickCount=30/30, 게임 오류 0
- [x] Given 게이지 100% / When 카피바라를 손으로 1번 더 누르면 / Then `Percent`는 `100%` 그대로다.
  - 본 값: 같은 까닭으로 `Capybara.Hit`을 직접 1번 더 부름(골드 46→47). Percent='100%', fillAmount=1, ClickCount=30/30, 새 오류 0
- [x] Given `FeverManager`에 `FeverSettings`가 연결되지 않은 상태 / When Play를 시작하면 / Then Console에 기획 값이 연결되지 않았다는 예외가 나온다.
  - 본 값: Play 전 FeverManager._settings를 null로 바꿈(저장 안 함). Console에 'InvalidOperationException: FeverManager: 피버 기획 값(FeverSettingsSO)이 연결되지 않았습니다.' 다른 오류 없음. 끝난 뒤 연결을 되돌리고 디스크의 씬과 같음을 확인
- [x] Given 로그인하지 않은 상태 / When GameScene을 바로 Play하면 / Then 다른 매니저의 경고와 함께 LoginScene이 열리고, `FeverManager` 때문에 생기는 오류는 없다.
  - 본 값: 활성 씬 LoginScene, Console err=0 warn=3(Currency·Attendance·Upgrade 매니저 경고), FeverManager 오류 없음
