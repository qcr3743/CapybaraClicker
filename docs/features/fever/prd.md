# 피버 모드 PRD

> 근거 문서: [spec-fixed.md](spec-fixed.md). 규칙·수치가 이 문서와 다르면 spec-fixed.md를 따른다.

## 1. 개요

### 1.1 목적

카피바라를 계속 누르면 짧은 보상 시간이 오게 해서 손으로 연타할 이유를 만든다. 오리가 자동으로 때리는 동안에도 손 클릭에 의미가 남는다.

### 1.2 기능 요약

- 손 클릭으로 카피바라를 맞힐 때마다 피버 게이지가 같은 양씩 찬다. 오리 공격과 빗나간 클릭은 채우지 않는다. (spec-fixed.md의 '규칙' 절)
- 게이지가 가득 차면 피버 모드가 시작되고, 정해진 시간 동안 손 클릭과 오리 공격의 대미지(골드)가 배율만큼 커진다. 게이지를 가득 채운 클릭 자체는 보통 대미지다.
- 피버 중에는 게이지가 남은 시간만큼 줄어들고, 눌러도 게이지와 시간이 늘지 않는다. 끝나면 빈 게이지에서 다시 채운다.
- 피버가 아닐 때 게이지는 줄지 않는다.
- 필요 클릭 수, 지속 시간, 대미지 배율은 기획 값 `Assets/07_Data/FeverSettings.asset`에서 읽는다. (spec-fixed.md의 '기획 값' 절)
- 피버 시간은 게임 시간(`Time.deltaTime`)으로 잰다. 앱을 내리면 멈추고 복귀하면 이어진다.
- 저장하지 않는다. GameScene에 들어올 때마다 빈 게이지로 시작한다.
- 화면은 `UI_FeverGauge` 프리팹의 `Fill`, `Percent`, `Banner`를 쓴다. 상태별 표시는 spec-fixed.md의 '화면 흐름' 절을 따른다.

## 2. 사용자 스토리

| ID | 사용자 스토리 | 수용 기준 |
| --- | --- | --- |
| US-01 | 플레이어로서, 카피바라를 누를수록 피버가 가까워지는 것을 보고 싶다. | 손 클릭으로 카피바라를 맞힐 때마다 `Fill`이 늘고 `Percent`가 내림한 정수 %로 바뀐다(1번 3%, 29번 96%). 오리 공격과 카피바라를 맞히지 못한 클릭에는 바뀌지 않는다. |
| US-02 | 플레이어로서, 게이지를 가득 채우면 피버가 시작된 것을 바로 알고 싶다. | 필요 클릭 수만큼 맞힌 직후 `Banner`가 켜지고 `Fill` 스프라이트가 `FeverGaugeFill_Fever`로 바뀌며 `Percent`가 `100%`가 된다. |
| US-03 | 플레이어로서, 피버 동안 더 많은 골드를 벌고 싶다. | 피버 중 손 클릭과 오리 공격의 대미지 숫자와 늘어난 골드가 피버가 아닐 때의 대미지 배율(2)배다. 게이지를 가득 채운 클릭은 보통 대미지다. |
| US-04 | 플레이어로서, 피버가 얼마나 남았는지 알고 싶다. | 피버 중 `Fill`과 `Percent`가 100%에서 지속 시간(10초) 동안 남은 시간만큼 줄어든다. 피버 중에 눌러도 늘지 않는다. |
| US-05 | 플레이어로서, 피버가 끝나면 다시 게이지를 채우고 싶다. | 지속 시간이 지나면 `Banner`가 꺼지고 `Fill`이 0, 스프라이트가 `Main_FeverGaugeFill`, `Percent`가 `0%`가 된다. 그 뒤 손 클릭으로 다시 찬다. |
| US-06 | 플레이어로서, 잠깐 쉬어도 채워 둔 게이지를 잃지 않고 싶다. | 피버가 아닐 때 누르지 않고 기다려도 `Fill`과 `Percent`가 그대로다. |
| US-07 | 플레이어로서, 피버 중 잠깐 앱을 내려도 남은 피버를 잃지 않고 싶다. | 피버 중 앱을 내렸다가 복귀하면 내린 때의 남은 시간부터 이어서 줄어든다. |

## 3. 기술 결정

ADR 형식으로 적는다.

### ADR-001: 피버 상태를 엔티티 `Fever`로 들고 `FeverManager`가 바꾼다

- **Context**: 피버 상태는 누른 횟수와 남은 시간 두 값이고, 손 클릭과 시간 흐름에 따라 바뀐다. 게이지 비율, 표시 퍼센트, 지금 대미지 배율은 이 두 값과 기획 값으로 계산한다. 30번째 클릭, 피버 중 클릭, 넘친 시간 같은 경계를 EditMode 테스트로 고정해야 한다. 기존 아웃게임 기능 중 업그레이드와 출석은 엔티티 + 읽기 전용 인터페이스 + 매니저 구조를 쓴다.
- **Decision**: `Outgame/Fever/4.Domain`에 엔티티 `Fever`를 두고 `IReadOnlyFever`로만 내보낸다.
  - `Fever(int requiredClicks, float duration, double damageMultiplier)`: 생성자에서 필요 클릭 수 1 이상, 지속 시간과 대미지 배율이 0보다 큰지 검사하고 어기면 `ArgumentException`을 던진다.
  - 읽기: `RequiredClicks`, `Duration`, `ClickCount`, `RemainingTime`, `IsActive`(`RemainingTime > 0`), `GaugeRatio`, `DisplayPercent`, `DamageMultiplier`(피버 중이면 배율, 아니면 1).
  - `bool TryAddClick()`: 피버 중이면 바꾸지 않고 false. 아니면 누른 횟수를 1 더하고, 필요 클릭 수에 닿으면 남은 시간을 지속 시간으로 두어 피버를 시작한다. 바뀌었으면 true.
  - `bool Tick(float deltaTime)`: 피버가 아니면 바꾸지 않고 false. 피버 중이면 남은 시간에서 뺀다. 0 이하가 되면 남은 시간과 누른 횟수를 0으로 두어 피버를 끝낸다(넘친 시간은 버린다). 바뀌었으면 true. 음수 `deltaTime`은 `ArgumentOutOfRangeException`.
  - 기획 값은 `4.Domain/FeverSettingsSO`(`RequiredClicks`, `Duration`, `DamageMultiplier`)에 담고, 범위 검사는 `Fever` 생성자 한 곳에서 한다.
  - `Outgame/Fever/3.Manager/FeverManager : SingletonBehaviour<FeverManager>`가 `Fever`를 들고 있는 유일한 곳이다. `Awake`에서 `FeverSettingsSO`가 연결됐는지 확인하고 그 값으로 `Fever`를 만든다. `Get()`, `DamageMultiplier`, `AddClick()`, `event Action OnFeverChanged`를 내보낸다.
- **Alternatives**:
  - 값 객체형: 바뀌지 않는 `FeverGauge` struct가 `AddClick`·`Tick`마다 새 값을 돌려준다. 순수 함수라 테스트는 가장 쉽지만, 매니저가 이전 값과 새 값을 비교해 시작·끝을 알아내는 분기를 가져야 하고 그 분기는 테스트로 덮지 못한다. outgame.md의 값 객체는 `Currency` 같은 "값"을 말하며 시간이 흐르며 바뀌는 상태에는 어색하다.
  - 매니저 둘 + UseCase: `FeverGaugeManager`(누른 횟수)와 `FeverModeManager`(피버 시간)를 `AddFeverClickUseCase`가 잇는다. 게이지 규칙과 피버 규칙이 따로 커질 때는 편하지만, 한 도메인을 둘로 쪼개고 판정이 세 곳에 흩어지며, 규칙이 MonoBehaviour에 있어 EditMode 테스트가 어렵다. 인게임이 UseCase를 부르는 새 경로도 생긴다.
- **Consequences**: `Upgrade`·`Attendance`와 같은 모양이라 읽고 고치기 쉽다. 판정이 `Fever` 하나에 모여 숫자만 넣는 EditMode 테스트로 경계를 모두 확인한다. 규칙을 바꾸면(예: 피버 시간 연장, 게이지 감소) `Fever`를 고친다. 저장소와 UseCase는 만들지 않는다(ADR-005).

### ADR-002: 대미지 배율과 게이지 채우기는 `Capybara.Hit`에서 "대미지 계산 → 골드·피드백 → 게이지 채우기" 순서로 한다

- **Context**: 피버 중에는 손 클릭과 오리 공격 모두 두 배이고, 게이지는 손 클릭만 채운다. 게이지를 가득 채운 30번째 클릭은 보통 대미지여야 한다. 손 클릭(`Clicker`)과 오리 공격(`AutoClicker`)은 모두 `Capybara.Hit`으로 모이고, ingame.md는 골드를 `Capybara.Hit`의 `CurrencyManager.Add` 한 곳에서만 더하고 피드백은 게임 데이터를 바꾸지 않는다고 정한다.
- **Decision**: `Capybara.Hit(damage, hitPosition, clickType)`에서
  1. 넘겨받은 파워에 `FeverManager.Instance.DamageMultiplier`를 곱해 이번 대미지를 정한다.
  2. 그 대미지로 `CurrencyManager.Add`와 `FeedbackContainer.PlayAll`을 부른다(기존 흐름).
  3. `clickType == ClickType.Manual`이면 마지막에 `FeverManager.Instance.AddClick()`을 부른다.
  `Clicker`와 `AutoClicker`는 고치지 않는다.
- **Alternatives**:
  - `Clicker`와 `AutoClicker`가 각자 배율을 곱하고 `Clicker`가 게이지를 채운다: 같은 곱셈이 두 곳에 생기고, 빗나간 클릭을 거르는 조건이 `Capybara.Hit` 밖으로 나간다.
  - 게이지를 먼저 채우고 대미지를 계산한다: 30번째 클릭이 두 배가 되어 확정 스펙과 다르다.
  - 게이지 채우기를 `IFeedback` 구현으로 붙인다: `Capybara`는 고치지 않지만, 피드백이 매니저를 부르고 게임 데이터를 바꾸면 안 된다는 ingame.md 규칙을 어긴다.
  - 대미지 배율을 `IDamageModifier` 같은 공통 구조로 모은다: 배율이 피버 하나뿐이라 과한 추상화다.
- **Consequences**: 배율과 게이지가 한 곳에 있어 손·오리 모두 같은 규칙을 탄다. 이 순서 덕분에 30번째 클릭이 보통 대미지가 되므로, 순서를 바꾸면 그 규칙이 깨진다(Play로 확인). `Capybara`가 `FeverManager`를 알게 되므로 `.claude/rules/ingame.md`의 흐름도와 `Capybara` 설명을 함께 고쳐야 한다. 다른 배율이 생기면 이 곱셈 자리를 다시 본다.

### ADR-003: 흐른 시간은 `FeverManager.Update`가 `Time.deltaTime`으로 정해 `Fever.Tick`에 넘긴다

- **Context**: 피버 시간은 게임 시간으로 잰다. 앱을 내리면 멈추고 복귀하면 이어진다. 도메인이 `Time.deltaTime`을 직접 읽으면 EditMode 테스트에서 시간을 정할 수 없다.
- **Decision**: `FeverManager`의 `Update` → `Tick()`만 `Time.deltaTime`을 읽어 `Fever.Tick(deltaTime)`에 넘긴다. 도메인은 흐른 시간을 매개변수로만 받는다. 한 프레임의 흐른 시간이 남은 시간보다 길면 그 프레임에 끝내고 넘친 시간은 버린다.
- **Alternatives**:
  - `Fever` 안에서 `Time.deltaTime`을 읽는다: 코드는 짧지만 테스트에서 시간을 넣을 수 없다.
  - 실제 시각(`DateTime.Now`, `Time.realtimeSinceStartup`)으로 끝나는 시각을 정한다: 앱을 내린 동안에도 흐르므로 확정 스펙과 다르고, 기기 시계에 기댄다.
  - 코루틴(`WaitForSeconds`)으로 끝을 정한다: 남은 시간을 매 프레임 알 수 없어 게이지를 줄일 수 없다.
- **Consequences**: 테스트는 `Tick(10f)`, `Tick(15f)`, `Tick(2.5f)`처럼 시간을 직접 넣어 경계를 확인한다. `Time.timeScale`을 바꾸면 피버 시간도 같이 늘거나 준다(지금은 바꾸는 곳이 없다). 앱 복귀는 따로 처리하지 않는다. 앱을 내린 동안에는 Unity가 `Update`를 부르지 않기 때문이다.

### ADR-004: 피버 중 줄어드는 게이지는 매니저가 `Tick`마다 `OnFeverChanged`로 알리고, UI는 이벤트로만 그린다

- **Context**: 피버 중 `Fill`과 `Percent`는 10초 동안 남은 시간만큼 줄어든다. CLAUDE.md는 UI가 `Update`에서 매 프레임 갱신하지 않고 매니저 이벤트를 구독해 스스로 갱신하라고 정한다.
- **Decision**: `FeverManager`는 `Fever.TryAddClick()`이나 `Fever.Tick()`이 true를 돌려줄 때마다 `OnFeverChanged`를 낸다. 그래서 피버 중에는 매 프레임 한 번씩 알린다. 이벤트는 하나만 둔다. `UI/Fever/UI_FeverGauge`는 `Start`에서 구독하고 `OnDestroy`에서 해제한다. 알림이 오면 `FeverManager.Instance.Get()`을 읽어 `Fill.fillAmount`(`GaugeRatio`), `Percent`(`DisplayPercent` + `%`), `Banner` 켜고 끄기(`IsActive`), `Fill` 스프라이트(`IsActive`면 `FeverGaugeFill_Fever`, 아니면 `Main_FeverGaugeFill`)를 모두 다시 정한다. UI에는 `Update`가 없다.
- **Alternatives**:
  - 피버 시작 이벤트 때 UI가 DOTween으로 `fillAmount`를 1→0으로 10초 동안 줄인다: 이벤트 수는 적지만 화면 시간과 도메인 시간이 따로 흘러 끝나는 순간이 어긋날 수 있고, `Percent`도 따로 맞춰야 한다.
  - UI가 `Update`에서 매 프레임 `Get()`을 읽는다: CLAUDE.md 규칙을 어긴다.
  - 시작·끝·게이지 변경 이벤트를 셋으로 나눈다: UI가 상태를 따로 기억해야 하고, 한 번 놓치면 화면이 어긋난다.
- **Consequences**: 화면은 늘 도메인 값 그대로라 끝나는 순간이 어긋나지 않는다. 피버 10초 동안 이벤트가 프레임 수만큼 나지만 구독자는 하나이고 하는 일이 작다. `Refresh`는 몇 번 불려도 같은 결과여야 한다. 성능 문제가 보이면 `Banner`와 스프라이트는 `IsActive`가 바뀔 때만 건드리도록 UI 안에서 줄인다.

### ADR-005: 피버는 저장소를 두지 않고 계정을 확인하지 않는다

- **Context**: 확정 스펙은 피버를 저장하지 않기로 정했다. 다른 매니저(`UpgradeManager`, `AttendanceManager`)는 `Awake`에서 로그인 이메일을 확인하고, 없으면 LoginScene을 열며 계정별 저장소를 만든다.
- **Decision**: `IFeverRepository`와 `5.Repository` 폴더를 만들지 않는다. `FeverManager`는 `AccountManager`를 읽지 않고, 이메일이 없어도 LoginScene을 열지 않는다. `Awake`마다 누른 횟수 0, 피버 아님으로 `Fever`를 새로 만든다.
- **Alternatives**:
  - 다른 매니저처럼 이메일을 확인하고 LoginScene을 연다: 계정을 쓰지 않는데 확인만 늘고, 씬 전환은 이미 다른 매니저가 한다.
  - 나중을 위해 빈 저장소 인터페이스를 미리 둔다: 쓰지 않는 코드다.
- **Consequences**: 매니저가 가볍고, 로그인 없이 GameScene을 Play해도 피버 자체는 동작한다. 나중에 게이지를 저장하게 되면 `IFeverRepository`를 더하고, `Fever`에 저장 값을 받는 생성자를 추가하고, 매니저 `Awake`에서 계정을 확인하도록 고친다.

### ADR-006: 표시 퍼센트는 "× 100을 먼저 하고 나눈다"

- **Context**: 표시 퍼센트는 게이지 비율 × 100을 내림한 정수다. 비율을 소수로 먼저 구하고 × 100을 하면 소수 오차 때문에 한 칸 작게 내림되는 값이 있다. 지금 값(필요 클릭 수 30)에서는 생기지 않지만, 기획 값을 100으로 바꾸면 `float`으로 53번 → 52%, 59번 → 58%가 된다(`double`도 100에서 29번 → 28% 등이 틀린다). 기획 값은 에셋에서 언제든 바뀐다.
- **Decision**: `DisplayPercent`는 피버가 아니면 정수 나눗셈 `ClickCount * 100 / RequiredClicks`, 피버 중이면 `Mathf.FloorToInt(RemainingTime * 100f / Duration)`으로 구한다. `Fill`에 쓰는 `GaugeRatio`는 그대로 `float` 나눗셈이다.
- **Alternatives**:
  - `Mathf.FloorToInt(GaugeRatio * 100)`: 짧고 지금 값 30에서는 맞지만, 기획 값이 바뀌면 위처럼 한 칸 작게 보인다.
  - 반올림: 오차에 덜 민감하지만 29번에서 97%처럼 보여, "가득 차기 전에는 100%로 보이지 않는다"를 지키려고 내림으로 정했다(spec-fixed.md '규칙' 절).
- **Consequences**: 누른 횟수 쪽은 정수 계산이라 어떤 필요 클릭 수에서도 정확하다. 피버 중에는 남은 시간이 연속으로 줄어드는 값이라 경계에서 한 프레임 어긋나도 보이지 않는다. `GaugeRatio * 100`으로 "단순화"하면 기획 값에 따라 깨지므로, 필요 클릭 수 100에서 53번 → 53%를 EditMode 테스트로 고정한다.

## 4. Out of Scope

- 피버 게이지와 피버 상태 저장, 계정별 기록, 서버 저장
- 오리 공격으로 게이지 채우기
- 피버 중 누름으로 피버 시간 늘리기
- 누르지 않을 때 게이지 감소
- 실제 시각 기준 피버 시간 (앱을 내린 동안에도 흐르는 시간)
- 배너 등장 애니메이션, 효과음, 화면 효과
- 피버 중 대미지 숫자 색 변경 (`ClickInfo`에 피버 여부 추가)
- 피버 외 다른 대미지 배율과 묶는 공통 구조 (`IDamageModifier` 등)
- `Frame`, `Icon` 수정과 `Label` 글 변경

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 피버 모드 | 게이지가 가득 찬 뒤 정해진 시간 동안 대미지가 배율만큼 커지는 상태. 기능 전체를 가리키기도 한다. | `Fever`, `IReadOnlyFever.IsActive`, `FeverManager` |
| 피버 게이지 | 손 클릭으로 차고 피버 중에는 남은 시간을 보여 주는 막대. | `UI_FeverGauge`(프리팹과 UI 스크립트), `Gauge`, `Fill`, `Percent` |
| 배너 | 피버 중에만 켜지는 「FEVER MODE」 표시. | `Banner`, `Label` |
| 누른 횟수 | 피버가 아닐 때 손 클릭으로 카피바라를 맞힌 횟수. 0~필요 클릭 수. | `Fever.ClickCount` |
| 필요 클릭 수 | 게이지를 가득 채우는 손 클릭 횟수(30). | `FeverSettingsSO.RequiredClicks`, `Fever.RequiredClicks` |
| 지속 시간 | 피버 모드가 이어지는 게임 시간(10초). | `FeverSettingsSO.Duration`, `Fever.Duration` |
| 대미지 배율 | 피버 동안 대미지에 곱하는 값(2). 피버가 아니면 1. | `FeverSettingsSO.DamageMultiplier`, `Fever.DamageMultiplier`, `FeverManager.DamageMultiplier` |
| 기획 값 에셋 | 위 세 값을 담은 ScriptableObject. | `FeverSettingsSO`, `Assets/07_Data/FeverSettings.asset` |
| 남은 시간 | 피버가 끝날 때까지 남은 게임 시간. | `Fever.RemainingTime` |
| 게이지 비율 | 피버가 아닐 때 누른 횟수 ÷ 필요 클릭 수, 피버 중 남은 시간 ÷ 지속 시간. 0~1. | `Fever.GaugeRatio` |
| 표시 퍼센트 | 게이지 비율 × 100을 내림한 정수. × 100을 먼저 하고 나눈다(ADR-006). | `Fever.DisplayPercent`, `Percent` |
| 피버 변경 알림 | 누른 횟수나 남은 시간이 바뀔 때마다 매니저가 내는 이벤트. 피버 중에는 매 프레임. | `FeverManager.OnFeverChanged` |
| 손 클릭 | 플레이어가 눌러 카피바라를 때리는 것. | `Clicker`, `ClickType.Manual` |
| 오리 공격 | 오리가 일정 간격마다 카피바라를 때리는 것. | `AutoClicker`, `ClickType.Auto` |
| 대미지 | 타격 한 번의 세기. 같은 양의 골드를 얻는다. | `ClickInfo.Damage`, `Capybara.Hit` |
