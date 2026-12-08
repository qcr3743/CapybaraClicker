# 이슈 3. 피버 시간이 줄고 끝나기

> 근거 문서: [issues.md](issues.md#이슈-3-피버-시간이-줄고-끝나기), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

- 이슈 1·2에서 만든 `Fever`, `FeverManager`에 더하거나 바꾼다. 새 파일은 없다. `IReadOnlyFever`, `FeverSettingsSO`, `UI_FeverGauge`, `Capybara`는 고치지 않는다(issues.md 이슈 3 "UI: 추가 코드 없음").
- spec-fixed.md '구조' 표는 `IReadOnlyFever`에 `Tick`을 적었지만, 실제 코드(이슈 1·2)는 상태를 바꾸는 메서드를 `IReadOnlyFever`에 넣지 않았다(issue-2.md와 같은 결정). 실제 코드를 따라 `Tick`은 `Fever`에만 둔다.
- issue-2.md '사람 결정'에 따라 피버 중 `GaugeRatio`·`DisplayPercent`를 `RemainingTime` 식으로 바꾸는 일을 이번 이슈에서 한다. 지금 `Fever.cs`는 피버 중에도 `ClickCount` 식으로 계산한다(`IReadOnlyFever.cs`의 설명은 이미 `RemainingTime` 식이다). 피버 중 `DisplayPercent`의 `Mathf.FloorToInt`(ADR-006) 때문에 `Fever.cs`가 `UnityEngine`을 쓰게 된다.
- `Tick`의 반환 값은 issues.md 이슈 3과 prd.md ADR-001을 따른다. 피버가 아니면 `false`, 피버 중이면 남은 시간을 줄이고 `true`다. 음수 흐른 시간은 피버 여부와 관계없이 `ArgumentOutOfRangeException`이다(spec-fixed.md '규칙' 절 "음수 흐른 시간은 받지 않는다(예외)", ADR-001).

### Fever (기존 파일에 더함)

- 파일: `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` (기존 파일에 더함)
- 테스트: EditMode
- `Tick`을 더하고, `GaugeRatio`·`DisplayPercent`의 피버 중 계산을 바꾼다. 생성자·`TryAddClick`의 시그니처는 그대로다. 피버가 끝나면 `ClickCount`가 0이 되므로 `TryAddClick`으로 다시 채울 수 있다.

```csharp
// 피버 게이지의 누른 횟수와 남은 시간을 들고, 손 클릭으로 채워 가득 차면 피버를 시작하고 흐른 시간만큼 줄여 끝내며 게이지 비율·표시 퍼센트·대미지 배율을 계산하는 엔티티.
public class Fever : IReadOnlyFever
{
    // 그대로
    public Fever(int requiredClicks, float duration, double damageMultiplier);

    public int RequiredClicks { get; }
    public float Duration { get; }
    public int ClickCount { get; private set; }
    public float RemainingTime { get; private set; }
    public bool IsActive { get; }
    public double DamageMultiplier { get; }

    // 바꿈: 피버 중이면 RemainingTime ÷ Duration, 아니면 ClickCount ÷ RequiredClicks (float 나눗셈)
    public float GaugeRatio { get; }

    // 바꿈: 피버 중이면 Mathf.FloorToInt(RemainingTime * 100f / Duration), 아니면 ClickCount * 100 / RequiredClicks (정수 나눗셈, ADR-006)
    public int DisplayPercent { get; }

    // 그대로: 피버 중이면 바꾸지 않고 false. 아니면 누른 횟수를 1 더하고, 필요 클릭 수에 닿으면 RemainingTime = Duration으로 피버를 시작하고 true
    public bool TryAddClick();

    // 더함: deltaTime이 음수면 예외. 피버가 아니면 바꾸지 않고 false.
    // 피버 중이면 RemainingTime에서 deltaTime을 빼고, 0 이하가 되면 RemainingTime과 ClickCount를 0으로 두어 피버를 끝내고(넘친 시간은 버린다) true
    public bool Tick(float deltaTime);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | 이슈 1과 같음 | `ArgumentException` (바뀌지 않음) |
| `TryAddClick` | 피버 중 | `false`, 누른 횟수·남은 시간 그대로 (바뀌지 않음) |
| `Tick` | `deltaTime`이 음수 (피버 여부와 관계없이) | `ArgumentOutOfRangeException` (`deltaTime`), 남은 시간·누른 횟수 그대로 |
| `Tick` | 피버가 아님 | `false`, 누른 횟수·남은 시간 그대로 |
| `GaugeRatio`, `DisplayPercent` | 없음 | — |

### FeverManager (기존 파일에 더함)

- 파일: `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- `Update`는 `Tick()`만 부른다(CLAUDE.md "Unity 메서드는 메서드로 분리", `Clicker`의 `Update` → `HandleClick`과 같은 모양). `Tick()`만 `Time.deltaTime`을 읽는다(ADR-003). `Fever.Tick`이 true면 `OnFeverChanged`를 낸다(ADR-004). 그래서 피버 중에는 매 프레임 알린다.

```csharp
// 피버 기획 값 연결을 확인해 Fever를 만들어 들고, 손 클릭과 흐른 시간으로 피버 상태가 바뀌면 알리며 지금 대미지 배율을 내보내는 매니저. 저장하지 않는다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    // 그대로: 누른 횟수나 피버 상태가 바뀌면 알린다
    public event Action OnFeverChanged;

    public double DamageMultiplier { get; }
    public IReadOnlyFever Get();
    public void AddClick();

    // 더함: Tick()을 부른다
    private void Update();

    // 더함: Fever.Tick(Time.deltaTime)이 true면 OnFeverChanged를 낸다
    private void Tick();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Tick` | 피버가 아님 | 바꾸지 않고 알리지 않는다 |
| `Update` | 없음 | — |

### UI_FeverGauge, Capybara

- 고치지 않는다. `UI_FeverGauge.Refresh`가 이미 `GaugeRatio`, `DisplayPercent`, `IsActive`로 `Fill`·`Percent`·`Banner`·`Fill` 스프라이트를 모두 다시 그리므로, 매 프레임 오는 `OnFeverChanged`로 줄어드는 게이지와 피버 끝이 그려진다.

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (대상: `Fever`. 이슈 1·2의 테스트 파일에 더한다)
- 기본 값은 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2다(spec-fixed.md의 '기획 값' 절). "누른 횟수 N"은 새 `Fever`에서 `TryAddClick()`을 N번 부른 상태다. "막 시작한 피버"는 필요 클릭 수만큼 `TryAddClick()`을 부른 상태(남은 시간 10)다. "피버가 끝난 `Fever`"는 막 시작한 피버에서 `Tick(10f)`를 부른 상태다.

### Fever.Tick

- [x] [정상] Fever.Tick — 피버가 아닌 Fever(누른 횟수 10)에서 `Tick(1f)`을 부르면 false를 돌려준다
- [x] [정상] Fever.Tick — 피버가 아닌 Fever(누른 횟수 10)에서 `Tick(1f)`을 부르면 `ClickCount`는 10 그대로다
- [x] [정상] Fever.Tick — 피버가 아닌 Fever(누른 횟수 10)에서 `Tick(1f)`을 부르면 `DisplayPercent`는 33 그대로다
- [x] [정상] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(2.5f)`를 부르면 true를 돌려준다
- [x] [정상] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(2.5f)`를 부르면 `RemainingTime`은 7.5다
- [x] [정상] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(2.5f)`를 부르면 `IsActive`는 true다
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(10f)`을 부르면 true를 돌려준다
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(10f)`을 부르면 `IsActive`는 false다
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(10f)`을 부르면 `RemainingTime`은 0이다
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(10f)`을 부르면 `ClickCount`는 0이다
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(10f)`을 부르면 `DamageMultiplier`는 1이다
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(15f)`를 부르면 `IsActive`는 false다
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(15f)`를 부르면 `RemainingTime`은 0이다
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(15f)`를 부른 뒤 `TryAddClick()`을 1번 부르면 `ClickCount`는 1이다(넘친 시간을 다음 게이지로 넘기지 않는다)
- [x] [경계] Fever.Tick — 지속 시간 10으로 막 시작한 피버에서 `Tick(9.95f)`를 부르면 `IsActive`는 true다
- [x] [경계] Fever.Tick — 지속 시간 10으로 시작해 `Tick(9.95f)`를 지난 피버에서 `Tick(0.1f)`를 부르면 `IsActive`는 false다
- [x] [경계] Fever.Tick — 새 Fever에서 `Tick(0f)`을 부르면 false를 돌려준다
- [x] [예외] Fever.Tick — 막 시작한 피버에서 `Tick(-1f)`을 부르면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Fever.Tick — 막 시작한 피버에서 `Tick(-1f)`을 불러 예외가 나도 `RemainingTime`은 10 그대로다
- [x] [예외] Fever.Tick — 피버가 아닌 Fever(누른 횟수 10)에서 `Tick(-1f)`을 부르면 ArgumentOutOfRangeException을 던진다

### Fever.GaugeRatio

- [x] [정상] Fever.GaugeRatio — 지속 시간 10으로 막 시작한 피버에서 `Tick(2.5f)`를 부르면 0.75다
- [x] [경계] Fever.GaugeRatio — 지속 시간 10으로 막 시작한 피버에서 `Tick(10f)`을 부르면 0이다

### Fever.DisplayPercent

- [x] [정상] Fever.DisplayPercent — 지속 시간 10으로 막 시작한 피버에서 `Tick(2.5f)`를 부르면 75다
- [x] [경계] Fever.DisplayPercent — 지속 시간 10으로 막 시작한 피버에서 `Tick(10f)`을 부르면 0이다
- [x] [경계] Fever.DisplayPercent — 지속 시간 10으로 막 시작한 피버에서 `Tick(15f)`를 부른 뒤 `TryAddClick()`을 1번 부르면 3이다
- [x] [경계] Fever.DisplayPercent — 지속 시간 10으로 막 시작한 피버에서 `Tick(0.05f)`를 부르면 99다(남은 시간이 줄기 시작하면 100 아래로 내려간다)

### Fever.TryAddClick

- [x] [정상] Fever.TryAddClick — 피버가 끝난 Fever(필요 클릭 수 30)에서 30번 부르면 `IsActive`는 true다
- [x] [정상] Fever.TryAddClick — 피버가 끝난 Fever(필요 클릭 수 30, 지속 시간 10)에서 30번 부르면 `RemainingTime`은 10이다
- [x] [예외] Fever.TryAddClick — 막 시작한 피버에서 `Tick(2.5f)`를 지난 뒤 부르면 false를 돌려준다
- [x] [예외] Fever.TryAddClick — 막 시작한 피버에서 `Tick(2.5f)`를 지난 뒤 부르면 `RemainingTime`은 7.5 그대로다(누름으로 시간이 늘지 않는다)

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given 피버가 아닌 `Fever`(누른 횟수 10) / When `Tick(1f)`을 부르면 / Then false를 돌려주고 `ClickCount` 10, `DisplayPercent` 33 그대로다. | `[정상] Fever.Tick — 피버가 아닌 … false`, `[정상] Fever.Tick — 피버가 아닌 … ClickCount는 10 그대로`, `[정상] Fever.Tick — 피버가 아닌 … DisplayPercent는 33 그대로` |
| Given 지속 시간 10으로 막 시작한 피버 / When `Tick(2.5f)`를 부르면 / Then true를 돌려주고 `RemainingTime` 7.5, `IsActive` true, `GaugeRatio` 0.75, `DisplayPercent` 75다. | `[정상] Fever.Tick — … Tick(2.5f) … true`, `[정상] Fever.Tick — … RemainingTime은 7.5`, `[정상] Fever.Tick — … IsActive는 true`, `[정상] Fever.GaugeRatio — … 0.75`, `[정상] Fever.DisplayPercent — … 75` |
| Given 지속 시간 10으로 막 시작한 피버 / When `Tick(10f)`을 부르면 / Then `IsActive` false, `RemainingTime` 0, `ClickCount` 0, `DisplayPercent` 0, `DamageMultiplier` 1이다. | `[경계] Fever.Tick — … Tick(10f) … IsActive는 false`, `[경계] Fever.Tick — … RemainingTime은 0`, `[경계] Fever.Tick — … ClickCount는 0`, `[경계] Fever.DisplayPercent — … Tick(10f) … 0`, `[경계] Fever.Tick — … DamageMultiplier는 1` |
| Given 지속 시간 10으로 막 시작한 피버 / When `Tick(15f)`를 부르면 / Then 피버가 끝나고 `RemainingTime` 0이며, 이어서 `TryAddClick()`을 1번 부르면 `ClickCount` 1, `DisplayPercent` 3이다. | `[경계] Fever.Tick — … Tick(15f) … IsActive는 false`, `[경계] Fever.Tick — … Tick(15f) … RemainingTime은 0`, `[경계] Fever.Tick — … Tick(15f) … ClickCount는 1`, `[경계] Fever.DisplayPercent — … Tick(15f) … 3` |
| Given 지속 시간 10으로 시작해 `Tick(9.95f)`를 지난 피버 / When `Tick(0.1f)`를 부르면 / Then 피버가 끝난다. | `[경계] Fever.Tick — … Tick(9.95f)를 지난 피버에서 Tick(0.1f) … IsActive는 false` |
| Given 피버 중 `Fever` / When `Tick(-1f)`을 부르면 / Then 예외가 나고 `RemainingTime`은 그대로다. | `[예외] Fever.Tick — 막 시작한 피버 … ArgumentOutOfRangeException`, `[예외] Fever.Tick — … RemainingTime은 10 그대로` |
| Given 피버가 끝난 `Fever`(필요 클릭 수 30) / When `TryAddClick()`을 30번 부르면 / Then 다시 `IsActive` true, `RemainingTime` 10이다. | `[정상] Fever.TryAddClick — 피버가 끝난 … IsActive는 true`, `[정상] Fever.TryAddClick — 피버가 끝난 … RemainingTime은 10` |
| 완료 조건 밖 | `[경계] Fever.Tick — … Tick(10f) … true`, `[경계] Fever.Tick — … Tick(9.95f) … IsActive는 true`, `[경계] Fever.Tick — 새 Fever … Tick(0f) … false`, `[예외] Fever.Tick — 피버가 아닌 … Tick(-1f) … ArgumentOutOfRangeException`, `[경계] Fever.GaugeRatio — … Tick(10f) … 0`, `[경계] Fever.DisplayPercent — … Tick(0.05f) … 99`, `[예외] Fever.TryAddClick — … Tick(2.5f)를 지난 뒤 … false`, `[예외] Fever.TryAddClick — … Tick(2.5f)를 지난 뒤 … RemainingTime은 7.5 그대로` |

## Play로 확인

- [x] Given 피버가 막 시작한 상태 / When 누르지 않고 5초 기다리면 / Then `Fill`이 절반 안팎으로 줄고 `Percent`가 `50%` 안팎으로 보이며 계속 줄어든다.
- [x] Given 피버가 막 시작한 상태 / When 10초 기다리면 / Then `Banner`가 꺼지고 `Fill`이 비며 스프라이트가 `Main_FeverGaugeFill`로 돌아오고 `Percent`가 `0%`가 된다.
- [x] Given 피버 중 / When 카피바라를 손으로 계속 누르면 / Then 게이지는 늘지 않고 시작 10초 뒤에 피버가 끝난다(누름으로 시간이 늘지 않는다).
- [x] Given 피버가 끝난 직후 / When 카피바라를 손으로 1번 누르면 / Then 대미지 숫자 `+1`, 골드 1 증가, `Percent` `3%`다.
- [x] Given 피버가 끝난 직후 / When 오리 공격이 1번 들어오면 / Then 대미지 숫자 `+1`, 골드 1 증가다.
- [x] Given 피버가 끝난 뒤 / When 카피바라를 손으로 다시 30번 누르면 / Then 피버가 다시 시작되어 `Banner`가 켜진다.
- [ ] (사람이 기기에서 확인: Editor에서 앱 백그라운드·복귀를 할 수 없다) Given 피버 중 `Percent`가 `60%` 안팎인 상태 / When 앱을 내렸다가 30초 뒤 복귀하면 / Then `Percent`가 `60%` 안팎에서 이어서 줄어든다.

## 자율 루프 STOP

- 단계: 완료 조건 검증
- 이유: EditMode 완료 조건 1개가 부분 충족(⚠️). `Tick`이 음수만 막고 NaN은 막지 않는다. `Tick(NaN)`이면 `RemainingTime`이 NaN이 되어 피버는 꺼지지만 `ClickCount`가 30에 남아 게이지를 다시 채울 수 없다. spec-fixed.md는 NaN 처리를 정하지 않아 사람이 정해야 한다.
- 자세히:
  - gaps
    - `Given 피버 중 Fever / When Tick(-1f)을 부르면 / Then 예외가 나고 RemainingTime은 그대로다. :: 음수는 막지만 NaN 흐른 시간은 검사하지 않는다. Tick(NaN)이면 RemainingTime이 NaN이 되고 ClickCount는 30에 남아 TryAddClick이 계속 false라 게이지를 다시 채울 수 없다. NaN을 확인하는 테스트도 없고, spec-fixed.md도 NaN 처리를 정하지 않았다 :: Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs:86, Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs:98-105, Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs:64, Assets/01_Script/Tests/Editor/Fever/FeverTests.cs:878-917`
  - addScenarios
    - `- [ ] [예외] Fever.Tick — 막 시작한 피버에서 Tick(float.NaN)을 부르면 ArgumentOutOfRangeException을 던진다  ← 'Tick(-1f) 예외' 완료 조건의 NaN 빈 곳(spec-fixed.md에서 NaN 처리를 정한 뒤 확정)`
    - `- [ ] [예외] Fever.Tick — 막 시작한 피버에서 Tick(float.NaN)을 불러 예외가 나도 RemainingTime은 10, IsActive는 true 그대로다  ← 같은 완료 조건의 '그대로다' 부분이 NaN에서도 지켜지는지`
    - `- [ ] [경계] Fever.Tick — 막 시작한 피버에서 Tick(float.PositiveInfinity)를 부르면 IsActive는 false, RemainingTime은 0, ClickCount는 0이다  ← 'Tick(15f) 넘친 시간 버림' 완료 조건의 무한대 경계`
- 그때까지의 결과: 시나리오 OK(정상 10 · 경계 15 · 예외 5, 이미 동작 0), Red OK(새 테스트 30개: 구현 없음 30), Green OK(1번째, 실패 30개 → 0개), 화면 연결 OK(1회째, 컴파일 오류 0, 테스트 201개 통과), Play 확인 OK(1회째, 통과 6 · 실패 0 · 사람 확인 1), 완료 조건 검증 STOP
- 다시 할 때: 원인을 고친 뒤 해당 단계 Skill을 사람이 직접 부른다

### 사람 결정

- `Tick`의 NaN·무한대 흐른 시간 처리는 이번 범위 밖으로 둔다. `Time.deltaTime`이 NaN이 될 일이 사실상 없어 지금은 음수만 예외로 막는다.
- Refactor는 하지 않고 이 상태로 커밋한다.
