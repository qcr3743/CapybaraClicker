# 이슈 2. 가득 차면 피버 시작과 두 배 대미지

> 근거 문서: [issues.md](issues.md#이슈-2-가득-차면-피버-시작과-두-배-대미지), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

- 이슈 1에서 만든 `Fever`, `IReadOnlyFever`, `FeverSettingsSO`, `FeverManager`, `UI_FeverGauge`, `Capybara`에 더하거나 바꾼다. 새 파일은 없다. `FeverSettingsSO`는 고치지 않는다.
- 이번 이슈의 범위만 정한다. `Tick`과 피버 끝(남은 시간·누른 횟수를 0으로 두기), `FeverManager.Update`는 이슈 3에서 더한다. 이번 이슈에서는 시간이 흐르지 않으므로 피버 중 `RemainingTime`은 늘 `Duration`이다.
- 읽기 멤버는 prd.md ADR-001의 목록(`RequiredClicks`, `Duration`, `ClickCount`, `RemainingTime`, `IsActive`, `GaugeRatio`, `DisplayPercent`, `DamageMultiplier`)을 따른다. 이번에 `Duration`, `RemainingTime`, `DamageMultiplier`를 더하면 ADR-001의 읽기 목록이 모두 채워진다.
- spec-fixed.md '구조' 표는 `IReadOnlyFever`에 `TryAddClick`, `Tick`을 적었지만, 실제 코드(이슈 1)는 상태를 바꾸는 메서드를 `IReadOnlyFever`에 넣지 않았다(`IReadOnlyUpgrade`와 같은 모양). 실제 코드를 따라 `TryAddClick`은 `Fever`에만 둔다.
- `DisplayPercent`의 피버 중 계산(`Mathf.FloorToInt`, ADR-006) 때문에 `Fever.cs`가 `UnityEngine`을 쓴다. 같은 `4.Domain`의 `FeverSettingsSO`, `UpgradeSpec`도 `UnityEngine`을 쓰므로 계층 규칙과 맞다.

### IReadOnlyFever (기존 파일에 더함)

- 파일: `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs` (기존 파일에 더함)
- 테스트: EditMode (`Fever`를 통해 확인)
- `Duration`, `RemainingTime`, `DamageMultiplier`를 더하고, `GaugeRatio`·`DisplayPercent` 설명에 피버 중 계산을 더한다.

```csharp
// 피버 게이지의 누른 횟수·필요 클릭 수·지속 시간·남은 시간·피버 여부·게이지 비율·표시 퍼센트·지금 대미지 배율을 읽기만 하는 약속.
public interface IReadOnlyFever
{
    // 필요 클릭 수 (1 이상)
    int RequiredClicks { get; }

    // 지속 시간(초, 0보다 큼). 더함
    float Duration { get; }

    // 피버가 아닐 때 손 클릭으로 맞힌 횟수 (0~RequiredClicks)
    int ClickCount { get; }

    // 피버가 끝날 때까지 남은 게임 시간(초). 피버가 아니면 0. 더함
    float RemainingTime { get; }

    // 피버 중인지 (RemainingTime > 0)
    bool IsActive { get; }

    // 게이지 비율 (0~1). 피버가 아니면 ClickCount ÷ RequiredClicks, 피버 중이면 RemainingTime ÷ Duration (float 나눗셈)
    float GaugeRatio { get; }

    // 표시 퍼센트. 피버가 아니면 정수 나눗셈 ClickCount * 100 / RequiredClicks,
    // 피버 중이면 Mathf.FloorToInt(RemainingTime * 100f / Duration) (prd.md ADR-006)
    int DisplayPercent { get; }

    // 지금 대미지 배율. 피버 중이면 기획 값의 배율, 아니면 1. 더함
    double DamageMultiplier { get; }
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 모든 프로퍼티 | 없음 | — |

### Fever (기존 파일에 더함)

- 파일: `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` (기존 파일에 더함)
- 테스트: EditMode
- 생성자 시그니처와 검사는 그대로다. 이번에 생성자가 `duration`을 `Duration`에, `damageMultiplier`를 private 필드(`_damageMultiplier`)에 담는다. `DamageMultiplier` 프로퍼티는 피버 여부에 따라 그 값 또는 1을 계산해 돌려주므로, 기획 값의 배율은 필드로 들고 있는다(`Upgrade`처럼 계산 값은 저장하지 않는다).
- `IsActive`는 이슈 1의 "늘 false"에서 ADR-001의 `RemainingTime > 0` 계산으로 바꾼다.
- `TryAddClick`은 피버 중이면 바꾸지 않고 `false`를 돌려준다. 피버가 아니면 누른 횟수를 1 더하고, 필요 클릭 수에 닿으면 `RemainingTime`을 `Duration`으로 두어 피버를 시작한다. 이번 이슈에서는 피버를 끝내지 않으므로 "누른 횟수가 필요 클릭 수인데 피버가 아닌" 상태는 생기지 않는다.

```csharp
// 피버 게이지의 누른 횟수와 남은 시간을 들고, 손 클릭으로 채워 가득 차면 피버를 시작하며 게이지 비율·표시 퍼센트·대미지 배율을 계산하는 엔티티.
public class Fever : IReadOnlyFever
{
    // 필요 클릭 수 1 이상, 지속 시간·대미지 배율 0보다 큼을 검사하고 누른 횟수 0, 남은 시간 0(피버 아님)으로 시작한다 (시그니처 변경 없음)
    public Fever(int requiredClicks, float duration, double damageMultiplier);

    public int RequiredClicks { get; }

    // 더함
    public float Duration { get; }

    public int ClickCount { get; private set; }

    // 더함. 피버를 시작하면 Duration, 아니면 0
    public float RemainingTime { get; private set; }

    // 바꿈: RemainingTime > 0
    public bool IsActive { get; }

    // 바꿈: 피버 중이면 RemainingTime ÷ Duration, 아니면 ClickCount ÷ RequiredClicks (float 나눗셈)
    public float GaugeRatio { get; }

    // 바꿈: 피버 중이면 Mathf.FloorToInt(RemainingTime * 100f / Duration), 아니면 ClickCount * 100 / RequiredClicks (정수 나눗셈, ADR-006)
    public int DisplayPercent { get; }

    // 더함. 피버 중이면 생성자에서 받은 대미지 배율, 아니면 1
    public double DamageMultiplier { get; }

    // 바꿈: 피버 중이면 바꾸지 않고 false. 아니면 누른 횟수를 1 더하고, 필요 클릭 수에 닿으면 RemainingTime = Duration으로 피버를 시작하고 true
    public bool TryAddClick();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | 이슈 1과 같음 (`requiredClicks` 1 미만, `duration`·`damageMultiplier`가 0보다 크지 않음) | `ArgumentException` (바뀌지 않음) |
| `TryAddClick` | 피버 중 | `false`, 누른 횟수·남은 시간 그대로 |
| `Duration`, `RemainingTime`, `IsActive`, `GaugeRatio`, `DisplayPercent`, `DamageMultiplier` | 없음 | — |

### FeverManager (기존 파일에 더함)

- 파일: `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- `DamageMultiplier`를 더한다. `Capybara.Hit`이 읽는다. `AddClick`은 그대로이며, `Fever.TryAddClick()`이 피버를 시작하며 true를 돌려줄 때도 `OnFeverChanged`를 낸다(시그니처 변경 없음, 이벤트 설명만 "누른 횟수나 피버 상태가 바뀌면"으로 고친다).

```csharp
// 피버 기획 값 연결을 확인해 Fever를 만들어 들고, 손 클릭으로 게이지를 채우거나 피버가 시작되면 알리며 지금 대미지 배율을 내보내는 매니저. 저장하지 않는다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    // 누른 횟수나 피버 상태가 바뀌면 알린다. 누가 듣는지는 모른다.
    public event Action OnFeverChanged;

    // 더함. 지금 대미지 배율 (Fever.DamageMultiplier: 피버 중이면 기획 값의 배율, 아니면 1)
    public double DamageMultiplier { get; }

    // 그대로: Fever.TryAddClick()이 true면 OnFeverChanged를 낸다
    public void AddClick();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `DamageMultiplier` | 없음 | — |
| `AddClick` | 피버 중 | 바꾸지 않고 알리지 않는다 |

### Capybara (기존 파일에 더함)

- 파일: `Assets/01_Script/Ingame/Capybara/Capybara.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- 시그니처는 바꾸지 않는다. `Hit`의 맨 앞에서 넘겨받은 `damage`에 `FeverManager.Instance.DamageMultiplier`를 곱하고, 그 값으로 골드와 피드백(`ClickInfo`)을 처리한 뒤, 손 클릭이면 마지막에 `AddClick()`을 부른다(ADR-002, 순서 고정). `Clicker`·`AutoClicker`는 고치지 않는다.

```csharp
public class Capybara : MonoBehaviour
{
    // 대미지 × FeverManager.Instance.DamageMultiplier → 골드 → 피드백 → (손 클릭이면) FeverManager.Instance.AddClick()
    public void Hit(double damage, Vector2 hitPosition, ClickType clickType);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Hit` | `clickType`이 `ClickType.Auto` | 배율은 곱하고, 게이지는 채우지 않는다 |

### UI_FeverGauge (기존 파일에 더함)

- 파일: `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` (기존 파일에 더함), `UI_FeverGauge` 프리팹 루트
- 테스트: Play로 확인
- `Banner`와 두 스프라이트를 인스펙터로 받는다. `UI_AttendanceButton._redDot`처럼 켜고 끄는 것은 `GameObject`로 받는다. `Update`는 두지 않는다.

```csharp
// 피버 변경 알림을 받아 게이지 Fill·Fill 스프라이트·Percent·Banner를 다시 그리는 화면.
public class UI_FeverGauge : MonoBehaviour
{
    // Gauge/Fill
    [SerializeField] private Image _fill;

    // Gauge/Percent
    [SerializeField] private TextMeshProUGUI _percent;

    // 더함. Banner (피버 중에만 켠다)
    [SerializeField] private GameObject _banner;

    // 더함. 피버가 아닐 때 Fill 스프라이트 (Assets/03_Sprite/UI/Main/Main_FeverGaugeFill)
    [SerializeField] private Sprite _normalFillSprite;

    // 더함. 피버 중 Fill 스프라이트 (Assets/03_Sprite/UI/Main/FeverGaugeFill_Fever)
    [SerializeField] private Sprite _feverFillSprite;

    // 그대로: OnFeverChanged를 구독하고 한 번 그린다
    private void Start();

    // 그대로: OnFeverChanged 구독을 해제한다
    private void OnDestroy();

    // 바꿈: Get()을 읽어 _fill.fillAmount = GaugeRatio, _percent = DisplayPercent + "%",
    // _banner.SetActive(IsActive), _fill.sprite = IsActive ? _feverFillSprite : _normalFillSprite
    private void Refresh();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `OnDestroy` | `FeverManager.Instance`가 이미 없음 | 해제를 건너뛴다 (그대로) |
| `Start`, `Refresh` | 없음 | — |

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (대상: `Fever`, `IReadOnlyFever`. 이슈 1의 테스트 파일에 더한다)
- 기본 값은 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2다(spec-fixed.md의 '기획 값' 절). "누른 횟수 N"은 새 `Fever`에서 `TryAddClick()`을 N번 부른 상태다. "피버 중 `Fever`"는 필요 클릭 수만큼 `TryAddClick()`을 부른 상태다(이번 이슈에는 시간이 흐르지 않아 남은 시간은 지속 시간 그대로다).

### Fever.Duration

- [x] [정상] Fever.Duration — 지속 시간 10으로 만들면 10이다

### Fever.RemainingTime

- [x] [정상] Fever.RemainingTime — 새 Fever면 0이다
- [x] [정상] Fever.RemainingTime — 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29에서 `TryAddClick()`을 부르면 10이다
- [x] [정상] Fever.RemainingTime — 필요 클릭 수 30, 지속 시간 2.5, 누른 횟수 29에서 `TryAddClick()`을 부르면 2.5다(기획 값을 따른다)
- [x] [경계] Fever.RemainingTime — 필요 클릭 수 30, 누른 횟수 28에서 `TryAddClick()`을 부르면 0이다

### Fever.IsActive

- [x] [정상] Fever.IsActive — 필요 클릭 수 30, 누른 횟수 29에서 `TryAddClick()`을 부르면 true다
- [x] [경계] Fever.IsActive — 필요 클릭 수 30, 누른 횟수 28에서 `TryAddClick()`을 부르면 false다 (이미 동작)
- [x] [경계] Fever.IsActive — 필요 클릭 수 1인 새 Fever에서 `TryAddClick()`을 1번 부르면 true다

### Fever.GaugeRatio

- [x] [정상] Fever.GaugeRatio — 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29에서 `TryAddClick()`을 불러 피버가 시작되면 1이다 (이미 동작)

### Fever.DisplayPercent

- [x] [정상] Fever.DisplayPercent — 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29에서 `TryAddClick()`을 불러 피버가 시작되면 100이다 (이미 동작)

### Fever.DamageMultiplier

- [x] [정상] Fever.DamageMultiplier — 대미지 배율 2인 새 Fever면 1이다
- [x] [정상] Fever.DamageMultiplier — 대미지 배율 2인 피버 중 Fever면 2다
- [x] [정상] Fever.DamageMultiplier — 대미지 배율 3인 피버 중 Fever면 3이다(기획 값을 따른다)
- [x] [경계] Fever.DamageMultiplier — 대미지 배율 2, 필요 클릭 수 30, 누른 횟수 28에서 `TryAddClick()`을 부르면 1이다
- [x] [경계] Fever.DamageMultiplier — 대미지 배율 0.5인 피버 중 Fever면 0.5다(1보다 작은 기획 값도 그대로 따른다)

### Fever.TryAddClick

- [x] [예외] Fever.TryAddClick — 피버 중 Fever(누른 횟수 30, 남은 시간 10)에서 부르면 false를 돌려준다 (이미 동작)
- [x] [예외] Fever.TryAddClick — 피버 중 Fever(누른 횟수 30, 남은 시간 10)에서 부르면 `ClickCount`는 30 그대로다 (이미 동작)
- [x] [예외] Fever.TryAddClick — 피버 중 Fever(누른 횟수 30, 남은 시간 10)에서 부르면 `RemainingTime`은 10 그대로다
- [x] [예외] Fever.TryAddClick — 피버 중 Fever(누른 횟수 30, 남은 시간 10)에서 부르면 `IsActive`는 true 그대로다

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29 / When `TryAddClick()`을 부르면 / Then `IsActive` true, `RemainingTime` 10, `GaugeRatio` 1, `DisplayPercent` 100이다. | `[정상] Fever.IsActive — … 누른 횟수 29에서 … true`, `[정상] Fever.RemainingTime — … 지속 시간 10, 누른 횟수 29에서 … 10`, `[정상] Fever.GaugeRatio — … 피버가 시작되면 1`, `[정상] Fever.DisplayPercent — … 피버가 시작되면 100` |
| Given 대미지 배율 2인 피버가 아닌 `Fever` / When `DamageMultiplier`를 읽으면 / Then 1이다. | `[정상] Fever.DamageMultiplier — 대미지 배율 2인 새 Fever면 1` |
| Given 대미지 배율 2인 피버 중 `Fever` / When `DamageMultiplier`를 읽으면 / Then 2다. | `[정상] Fever.DamageMultiplier — 대미지 배율 2인 피버 중 Fever면 2` |
| Given 대미지 배율 3인 피버 중 `Fever` / When `DamageMultiplier`를 읽으면 / Then 3이다(기획 값을 따른다). | `[정상] Fever.DamageMultiplier — 대미지 배율 3인 피버 중 Fever면 3` |
| Given 피버 중 `Fever`(누른 횟수 30, 남은 시간 10) / When `TryAddClick()`을 부르면 / Then false를 돌려주고 `ClickCount` 30, `RemainingTime` 10 그대로다. | `[예외] Fever.TryAddClick — 피버 중 … false`, `[예외] Fever.TryAddClick — 피버 중 … ClickCount는 30 그대로`, `[예외] Fever.TryAddClick — 피버 중 … RemainingTime은 10 그대로` |
| 완료 조건 밖 | `[정상] Fever.Duration — 10`, `[정상] Fever.RemainingTime — 새 Fever면 0`, `[정상] Fever.RemainingTime — 지속 시간 2.5 … 2.5`, `[경계] Fever.RemainingTime — 누른 횟수 28에서 … 0`, `[경계] Fever.IsActive — 누른 횟수 28에서 … false`, `[경계] Fever.IsActive — 필요 클릭 수 1 … true`, `[경계] Fever.DamageMultiplier — 누른 횟수 28에서 … 1`, `[경계] Fever.DamageMultiplier — 대미지 배율 0.5 … 0.5`, `[예외] Fever.TryAddClick — 피버 중 … IsActive는 true 그대로` |

## Play로 확인

- [x] Given 카피바라를 손으로 29번 눌러 `Percent`가 `96%`인 상태 / When 30번째로 누르면 / Then 그 클릭의 대미지 숫자는 `+1`이고 골드는 1 늘며, 그 직후 `Banner`가 켜지고 `Fill` 스프라이트가 `FeverGaugeFill_Fever`로 바뀌고 `Percent`가 `100%`가 된다.
- [x] Given 피버 중 / When 카피바라를 손으로 1번 누르면 / Then 대미지 숫자가 흰색 `+2`로 뜨고 골드가 2 는다.
- [x] Given 피버 중 / When 오리 공격이 1번 들어오면 / Then 대미지 숫자가 하늘색 `+2`로 뜨고 골드가 2 는다.
- [x] Given 피버 중 / When 카피바라를 손으로 여러 번 누르면 / Then `Fill`과 `Percent`는 `100%` 그대로다.

## 자율 루프 STOP

- 단계: 완료 조건 검증
- 이유: EditMode 완료 조건 1개가 부분 충족(⚠️). 피버 중 `GaugeRatio`·`DisplayPercent`가 `RemainingTime / Duration` 식이 아니라 `ClickCount` 식으로 계산되어, 피버 시작 직후에만 우연히 1·100이 맞는다. 이 차이는 `Tick` 없이는 EditMode 테스트로 드러낼 수 없고 `Tick`은 이슈 3 범위라, 이슈 2에서 고칠지 이슈 3에 맡길지 사람이 정해야 한다.
- 자세히:
  - gaps
    - `Given 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29 / When TryAddClick()을 부르면 / Then IsActive true, RemainingTime 10, GaugeRatio 1, DisplayPercent 100이다. :: 테스트 단언은 모두 있으나 구현은 피버 중 GaugeRatio = RemainingTime / Duration, DisplayPercent = Mathf.FloorToInt(RemainingTime * 100f / Duration) 규칙을 따르지 않고 ClickCount 식으로 우연히 1과 100을 낸다. 테스트는 두 식을 가르지 못한다 :: Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs:51, Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs:54, Assets/01_Script/Tests/Editor/Fever/FeverTests.cs:505, Assets/01_Script/Tests/Editor/Fever/FeverTests.cs:520`
  - addScenarios
    - `- [ ] [정상] Fever.GaugeRatio — 지속 시간 10으로 막 시작한 피버에서 Tick(2.5f)를 부르면 0.75다  ← 피버 중 GaugeRatio가 RemainingTime / Duration인지 가르는 빈 곳 (Tick이 필요해 이슈 3의 완료 조건과 겹친다)`
    - `- [ ] [정상] Fever.DisplayPercent — 지속 시간 10으로 막 시작한 피버에서 Tick(2.5f)를 부르면 75다  ← 피버 중 DisplayPercent가 Mathf.FloorToInt(RemainingTime * 100f / Duration)인지 가르는 빈 곳 (Tick이 필요해 이슈 3의 완료 조건과 겹친다)`
- 그때까지의 결과: 시나리오 OK(정상 10 · 경계 5 · 예외 4, 이미 동작 5), Red OK(새 테스트 19개: 구현 없음 11 · 아직 안 함 3 · 이미 동작 5), Green OK(1번째, 실패 14개 → 0개), 화면 연결 OK(1회째, 컴파일 오류 0, 테스트 171개 통과), Play 확인 OK(1회째, 통과 4 · 실패 0 · 사람 확인 0), 완료 조건 검증 STOP
- 다시 할 때: 원인을 고친 뒤 해당 단계 Skill을 사람이 직접 부른다

### 사람 결정

- 피버 중 `GaugeRatio`·`DisplayPercent`를 `RemainingTime` 식으로 바꾸는 일은 이슈 3에 맡긴다. 이슈 3의 완료 조건 "Given 지속 시간 10으로 막 시작한 피버 / When `Tick(2.5f)`를 부르면 / Then … `GaugeRatio` 0.75, `DisplayPercent` 75다"가 이 차이를 가르는 실패 테스트가 된다.
- Refactor는 하지 않고 이 상태로 커밋한다.
