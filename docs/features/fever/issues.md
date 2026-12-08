# 피버 모드 이슈

> 근거 문서: [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

수직 슬라이싱 원칙으로 나눈다. 이슈마다 도메인부터 화면까지 필요한 만큼만 만들어, 이슈 하나를 끝내면 Play에서 보여 줄 수 있는 동작이 생긴다. 이슈는 앞 이슈의 결과를 쓰는 순서로 놓는다.

완료 조건은 Given-When-Then 형식이다. EditMode 테스트로 확인하는 것은 「EditMode 테스트」에, 씬·프리팹·매니저·시간 흐름이 필요해 테스트로 확인할 수 없는 것은 「Play로 확인」에 적는다. EditMode 테스트는 `Assets/01_Script/Tests/Editor/Fever`에 둔다.

Play로 확인할 때는 업그레이드를 하나도 사지 않은 계정으로 로그인한다. 이때 `ClickPower`와 `AutoPower`는 모두 1이라 보통 대미지 숫자는 `+1`, 피버 중에는 `+2`로 보인다. `FeverSettings.asset`의 값은 Play 중에 바꾸지 않는다. ScriptableObject는 Play 중에 바꾼 값이 에셋에 남는다.

| 순서 | 이슈 | 화면에서 보이는 것 | 관련 |
| --- | --- | --- | --- |
| 1 | 손 클릭으로 피버 게이지 채우기 | 카피바라를 손으로 맞힐 때마다 `Fill`과 `Percent`가 차서 30번에 100%가 된다 | US-01, US-06, ADR-001·005·006 |
| 2 | 가득 차면 피버 시작과 두 배 대미지 | 30번째 클릭 뒤 `Banner`가 켜지고 `Fill`이 피버 스프라이트가 되며, 손·오리 대미지와 골드가 두 배가 된다 | US-02, US-03, ADR-001·002 |
| 3 | 피버 시간이 줄고 끝나기 | 피버 중 게이지가 10초 동안 줄고, 끝나면 `Banner`가 꺼지고 빈 게이지에서 다시 채운다 | US-04, US-05, US-07, ADR-003·004·006 |

---

## 이슈 1. 손 클릭으로 피버 게이지 채우기

### 설명

GameScene에 들어오면 빈 피버 게이지(`0%`)가 보이고, 손 클릭으로 카피바라를 맞힐 때마다 누른 횟수가 1씩 늘어 `Fill`과 `Percent`가 찬다. 오리 공격과 빗나간 클릭은 채우지 않고, 누르지 않아도 게이지는 줄지 않는다. 이번 이슈에서는 필요 클릭 수에 닿아도 피버를 시작하지 않는다. 누른 횟수는 필요 클릭 수에서 멈추고 더 눌러도 늘지 않는다. 피버 시작은 이슈 2에서 다룬다.

- Domain: `FeverSettingsSO`(`RequiredClicks`, `Duration`, `DamageMultiplier`), `Fever`와 `IReadOnlyFever`. 생성자 검사(필요 클릭 수 1 이상, 지속 시간·대미지 배율 0보다 큼), `TryAddClick()`, `ClickCount`, `RequiredClicks`, `GaugeRatio`, `DisplayPercent`(정수 나눗셈 `ClickCount * 100 / RequiredClicks`, ADR-006)
- Data: `Assets/07_Data/FeverSettings.asset` (필요 클릭 수 30, 지속 시간 10, 대미지 배율 2)
- Manager: `FeverManager`(`--- Manager ---/FeverManager`). `Awake`에서 기획 값 연결을 확인하고 `Fever`를 만든다. 계정은 확인하지 않는다(ADR-005). `Get()`, `AddClick()`, `OnFeverChanged`
- Ingame: `Capybara.Hit` 마지막에 `clickType == ClickType.Manual`이면 `FeverManager.Instance.AddClick()`을 부른다. 대미지 배율은 이슈 2에서 곱한다.
- UI: `UI_FeverGauge`(프리팹 루트). `Start`에서 `OnFeverChanged`를 구독하고 `OnDestroy`에서 해제한다. `Fill.fillAmount`와 `Percent`를 그린다. `Update`는 쓰지 않는다.
- 화면 연결: GameScene의 `UI_FeverGauge` 인스턴스는 지금 RectTransform이 AnchoredPosition (-540, -1200)으로 덮어써져 있다. 프리팹 배치대로 HUD 위쪽에 보이는지 확인하고 맞춘다.

### 완료 조건

EditMode 테스트

- Given 필요 클릭 수 30, 지속 시간 10, 대미지 배율 2 / When `Fever`를 만들면 / Then `ClickCount` 0, `IsActive` false, `GaugeRatio` 0, `DisplayPercent` 0이다.
- Given 필요 클릭 수 0 (또는 -1) / When `Fever`를 만들면 / Then 예외가 난다.
- Given 지속 시간 0 (또는 -1) / When `Fever`를 만들면 / Then 예외가 난다.
- Given 대미지 배율 0 (또는 -1) / When `Fever`를 만들면 / Then 예외가 난다.
- Given 필요 클릭 수 30인 새 `Fever` / When `TryAddClick()`을 1번 부르면 / Then true를 돌려주고 `ClickCount` 1, `DisplayPercent` 3이다.
- Given 필요 클릭 수 30, 누른 횟수 28 / When `TryAddClick()`을 부르면 / Then `ClickCount` 29, `DisplayPercent` 96이다.
- Given 필요 클릭 수 30, 누른 횟수 29 / When `TryAddClick()`을 부르면 / Then `ClickCount` 30, `GaugeRatio` 1, `DisplayPercent` 100이다.
- Given 필요 클릭 수 30, 누른 횟수 30 / When `TryAddClick()`을 부르면 / Then false를 돌려주고 `ClickCount`는 30 그대로다.
- Given 필요 클릭 수 100, 누른 횟수 52 / When `TryAddClick()`을 부르면 / Then `DisplayPercent` 53이다(ADR-006, 소수로 계산하면 52가 되는 값).

Play로 확인

- Given 로그인해 GameScene에 들어온 직후 / When 화면을 보면 / Then HUD 위쪽에 `Gauge`가 보이고 `Fill`이 비어 있으며 `Percent`는 `0%`, `Banner`는 꺼져 있다.
- Given 게이지 0% / When 카피바라를 손으로 1번 누르면 / Then `Fill`이 1/30만큼 차고 `Percent`가 `3%`가 된다.
- Given 게이지 3% / When 카피바라가 아닌 빈 곳을 누르면 / Then `Fill`과 `Percent`가 그대로다.
- Given 게이지 3% / When 누르지 않고 오리 공격이 5번 지나가도록 기다리면 / Then `Fill`과 `Percent`가 `3%` 그대로다(오리는 채우지 않고 게이지는 줄지 않는다).
- Given 게이지 0% / When 카피바라를 손으로 30번 누르면 / Then `Percent`가 `100%`, `Fill`이 가득 찬다. `Banner`는 꺼져 있다(피버 시작은 이슈 2).
- Given 게이지 100% / When 카피바라를 손으로 1번 더 누르면 / Then `Percent`는 `100%` 그대로다.
- Given `FeverManager`에 `FeverSettings`가 연결되지 않은 상태 / When Play를 시작하면 / Then Console에 기획 값이 연결되지 않았다는 예외가 나온다.
- Given 로그인하지 않은 상태 / When GameScene을 바로 Play하면 / Then 다른 매니저의 경고와 함께 LoginScene이 열리고, `FeverManager` 때문에 생기는 오류는 없다.

---

## 이슈 2. 가득 차면 피버 시작과 두 배 대미지

### 설명

누른 횟수가 필요 클릭 수에 닿는 순간 피버가 시작된다. 남은 시간은 지속 시간이 된다. 피버 중에는 손 클릭과 오리 공격 모두 대미지 배율만큼 대미지(골드)가 커지고, 손 클릭은 게이지를 채우지 않는다. 화면은 `Banner`를 켜고 `Fill` 스프라이트를 `FeverGaugeFill_Fever`로 바꾼다. 게이지를 가득 채운 클릭 자체는 보통 대미지다(ADR-002의 순서). 이번 이슈에서는 시간이 흐르지 않아 피버가 끝나지 않는다. 피버 종료는 이슈 3에서 다룬다.

- Domain: `Fever.TryAddClick()`이 필요 클릭 수에 닿으면 `RemainingTime`을 지속 시간으로 두어 피버를 시작하고, 피버 중이면 false를 돌려준다. `RemainingTime`, `IsActive`, `Duration`, `DamageMultiplier`(피버 중이면 배율, 아니면 1). 피버 중 `GaugeRatio`는 `RemainingTime / Duration`, `DisplayPercent`는 `Mathf.FloorToInt(RemainingTime * 100f / Duration)`이다.
- Manager: `FeverManager.DamageMultiplier`
- Ingame: `Capybara.Hit`이 넘겨받은 파워에 `FeverManager.Instance.DamageMultiplier`를 곱한 값으로 골드와 피드백을 처리한다. 그 뒤 손 클릭이면 `AddClick()`을 부른다(순서 고정).
- UI: `UI_FeverGauge`가 `IsActive`에 따라 `Banner`를 켜고 끄며, `Fill` 스프라이트를 고른다. 인스펙터에 `Main_FeverGaugeFill`, `FeverGaugeFill_Fever` 두 스프라이트를 연결한다.

### 완료 조건

EditMode 테스트

- Given 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29 / When `TryAddClick()`을 부르면 / Then `IsActive` true, `RemainingTime` 10, `GaugeRatio` 1, `DisplayPercent` 100이다.
- Given 대미지 배율 2인 피버가 아닌 `Fever` / When `DamageMultiplier`를 읽으면 / Then 1이다.
- Given 대미지 배율 2인 피버 중 `Fever` / When `DamageMultiplier`를 읽으면 / Then 2다.
- Given 대미지 배율 3인 피버 중 `Fever` / When `DamageMultiplier`를 읽으면 / Then 3이다(기획 값을 따른다).
- Given 피버 중 `Fever`(누른 횟수 30, 남은 시간 10) / When `TryAddClick()`을 부르면 / Then false를 돌려주고 `ClickCount` 30, `RemainingTime` 10 그대로다.

Play로 확인

- Given 카피바라를 손으로 29번 눌러 `Percent`가 `96%`인 상태 / When 30번째로 누르면 / Then 그 클릭의 대미지 숫자는 `+1`이고 골드는 1 늘며, 그 직후 `Banner`가 켜지고 `Fill` 스프라이트가 `FeverGaugeFill_Fever`로 바뀌고 `Percent`가 `100%`가 된다.
- Given 피버 중 / When 카피바라를 손으로 1번 누르면 / Then 대미지 숫자가 흰색 `+2`로 뜨고 골드가 2 는다.
- Given 피버 중 / When 오리 공격이 1번 들어오면 / Then 대미지 숫자가 하늘색 `+2`로 뜨고 골드가 2 는다.
- Given 피버 중 / When 카피바라를 손으로 여러 번 누르면 / Then `Fill`과 `Percent`는 `100%` 그대로다.

---

## 이슈 3. 피버 시간이 줄고 끝나기

### 설명

피버 중에는 매 프레임 흐른 시간만큼 남은 시간이 줄고, `Fill`과 `Percent`가 100%에서 0%로 줄어든다. 남은 시간이 0 이하가 되면 피버가 끝난다. 누른 횟수와 남은 시간은 0이 되고, `Banner`가 꺼지며, `Fill` 스프라이트가 `Main_FeverGaugeFill`로 돌아온다. 그 뒤 손 클릭으로 다시 채워 피버를 또 시작할 수 있다. 한 프레임의 흐른 시간이 남은 시간보다 길면 그 프레임에 끝내고 넘친 시간은 버린다.

- Domain: `Fever.Tick(float deltaTime)`. 피버가 아니면 false, 피버 중이면 남은 시간을 줄이고 true를 돌려준다. 끝나면 `RemainingTime`, `ClickCount`를 0으로 둔다. 음수는 예외다.
- Manager: `FeverManager`의 `Update` → `Tick()`이 `Time.deltaTime`을 넘기고, true면 `OnFeverChanged`를 낸다(ADR-003·004).
- UI: 추가 코드 없음. 이슈 1·2의 `UI_FeverGauge`가 매 프레임 오는 알림으로 다시 그린다.

### 완료 조건

EditMode 테스트

- Given 피버가 아닌 `Fever`(누른 횟수 10) / When `Tick(1f)`을 부르면 / Then false를 돌려주고 `ClickCount` 10, `DisplayPercent` 33 그대로다.
- Given 지속 시간 10으로 막 시작한 피버 / When `Tick(2.5f)`를 부르면 / Then true를 돌려주고 `RemainingTime` 7.5, `IsActive` true, `GaugeRatio` 0.75, `DisplayPercent` 75다.
- Given 지속 시간 10으로 막 시작한 피버 / When `Tick(10f)`을 부르면 / Then `IsActive` false, `RemainingTime` 0, `ClickCount` 0, `DisplayPercent` 0, `DamageMultiplier` 1이다.
- Given 지속 시간 10으로 막 시작한 피버 / When `Tick(15f)`를 부르면 / Then 피버가 끝나고 `RemainingTime` 0이며, 이어서 `TryAddClick()`을 1번 부르면 `ClickCount` 1, `DisplayPercent` 3이다(넘친 시간을 다음 게이지로 넘기지 않는다).
- Given 지속 시간 10으로 시작해 `Tick(9.95f)`를 지난 피버 / When `Tick(0.1f)`를 부르면 / Then 피버가 끝난다.
- Given 피버 중 `Fever` / When `Tick(-1f)`을 부르면 / Then 예외가 나고 `RemainingTime`은 그대로다.
- Given 피버가 끝난 `Fever`(필요 클릭 수 30) / When `TryAddClick()`을 30번 부르면 / Then 다시 `IsActive` true, `RemainingTime` 10이다.

Play로 확인

- Given 피버가 막 시작한 상태 / When 누르지 않고 5초 기다리면 / Then `Fill`이 절반 안팎으로 줄고 `Percent`가 `50%` 안팎으로 보이며 계속 줄어든다.
- Given 피버가 막 시작한 상태 / When 10초 기다리면 / Then `Banner`가 꺼지고 `Fill`이 비며 스프라이트가 `Main_FeverGaugeFill`로 돌아오고 `Percent`가 `0%`가 된다.
- Given 피버 중 / When 카피바라를 손으로 계속 누르면 / Then 게이지는 늘지 않고 시작 10초 뒤에 피버가 끝난다(누름으로 시간이 늘지 않는다).
- Given 피버가 끝난 직후 / When 카피바라를 손으로 1번 누르면 / Then 대미지 숫자 `+1`, 골드 1 증가, `Percent` `3%`다.
- Given 피버가 끝난 직후 / When 오리 공격이 1번 들어오면 / Then 대미지 숫자 `+1`, 골드 1 증가다.
- Given 피버가 끝난 뒤 / When 카피바라를 손으로 다시 30번 누르면 / Then 피버가 다시 시작되어 `Banner`가 켜진다.
- (사람이 기기에서 확인: Editor에서 앱 백그라운드·복귀를 할 수 없다) Given 피버 중 `Percent`가 `60%` 안팎인 상태 / When 앱을 내렸다가 30초 뒤 복귀하면 / Then `Percent`가 `60%` 안팎에서 이어서 줄어든다.
