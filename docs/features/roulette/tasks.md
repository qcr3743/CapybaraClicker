# 룰렛 태스크

`spec-fixed.md`(규칙·수치·문구)와 `adr.md`(구조)를 구현 순서대로 3개의 수직 슬라이스로 나눈 목록이다. 이 문서는 두 원본을 바꾸지 않고, 무엇을 어느 태스크에서 만드는지와 완료 조건만 적는다.

- 태스크는 하나가 끝날 때마다 Play에서 눈으로 확인할 수 있는 변화가 생기도록 나눈다.
- 완료 조건은 **EditMode 테스트**(코드로 자동 확인)와 **Play 확인**(Unity Editor에서 눈으로 확인)으로 나눈다. Editor에서 할 수 없는 조건(기기 날짜 변경, 앱 백그라운드·복귀)은 `(사람)`으로 표시한다.
- 매니저·UseCase·UI의 연결은 EditMode 테스트로 덮지 못하므로(`adr.md` ADR-003·005·008) Play 확인이 맡는다.
- 코드 안의 규칙·문구·수치는 `spec-fixed.md`를 따른다. 여기에는 다시 적지 않고 절 이름으로 가리킨다.

## 선행 작업 (태스크 아님)

`adr.md` ADR-002가 정한 대로, 룰렛 태스크보다 먼저 **별도 리팩터링**으로 한다. 룰렛 화면에 보이는 변화가 없어 태스크로 세지 않는다.

- `Core/Time/DeviceDate`, `Core/Time/DateChangeDetector`를 만들고 `DateChangeDetectorTests`로 고정한다.
- `AttendanceManager`가 두 클래스를 쓰도록 바꾼다. 공개 메서드(`GetToday()`, `CheckDateChanged()`)와 이벤트는 그대로 둔다.
- 완료 조건: 기존 출석 EditMode 테스트가 모두 통과한다. 출석 Play 확인(창 열기·앱 복귀 `(사람)`·수령 때 날짜 확인)에서 이전과 같다. 룰렛 커밋과 따로 커밋한다.

## 한눈에 보기

| 번호 | 한 줄 | Play에서 보이는 것 |
| --- | --- | --- |
| 1 | 룰렛 버튼을 누르면 팝업이 열리고 남은 횟수와 칸 보상이 보인다 | 버튼 `RedDot`, 팝업 문구, 칸 6개 젬 숫자 |
| 2 | `SpinButton`을 누르면 휠이 돌고 멈추면 젬을 받는다 | 휠 회전, 멈춘 칸, 젬 증가, 횟수 감소 |
| 3 | 날짜가 바뀌어도 규칙이 지켜진다 | 자정 뒤 횟수 다시 채워짐, 자정 걸친 회차 |

---

## 태스크 1: 룰렛 버튼과 팝업이 열리고 남은 횟수가 보인다

### 설명

HUD의 룰렛 버튼을 누르면 팝업이 열리고, 저장된 기록으로 계산한 남은 횟수와 칸별 젬 숫자가 보인다. 아직 돌리지는 않는다(`SpinButton`은 상태 표대로 켜짐·회색만 나오고 눌러도 아무 일도 없다). 이 태스크가 설정 값, 도메인 규칙의 읽기 쪽, 저장소, 매니저의 뼈대를 만든다.

만드는 것:

- `RouletteSettingsSO`(`FindError()`, `Validate()`, `OnValidate()`)와 `Assets/07_Data/RouletteSettings.asset`(젬 1, 2, 3, 5, 10, 30 / 하루 3 / 회전 3초). 에셋과 `.meta`는 함께 둔다.
- `Roulette` 엔티티와 `IReadOnlyRoulette`: 생성자 범위 검사, `GetRemainingCount(today)`, `CanSpin(today)`. (`ReserveSlot`, `RecordSpin`, `ClearPending`은 태스크 2)
- `IRouletteRepository`와 `PlayerPrefsRouletteRepository`: 세 값의 `Load`·`Save`(`{이메일}_Roulette_` 키).
- `RouletteManager`: `Awake`에서 SO 연결 확인 → `Validate()` → 저장소 만들기 → 값 범위 맞추기 → 엔티티 만들기. `OnRouletteChanged` 이벤트, 읽기용 `GetToday()`. `--- Manager ---` 아래에 둔다.
- `UI_RouletteButton`: 누르면 팝업을 연다. `RedDot`은 `CanSpin`일 때만 켠다. 자동으로 열지 않는다.
- `UI_RoulettePopup`: `Open()`/`Close()`, `RemainingText`, `MessageText`(열었을 때 두 상태), `Amount0~5`(`NumberExtension`), `SpinButton` 켜짐·회색, `CloseButton`으로만 닫기.
- GameScene의 버튼·팝업 인스턴스에 스크립트를 붙이고 자식을 연결한다. 버튼은 HUD 우상단에서 `AttendanceButton`과 겹치지 않아야 한다.

만들지 않는 것: 돌리기 시작·완료, 휠 회전, 날짜가 바뀌었는지 감지(오늘 날짜는 팝업을 열 때와 시작할 때 읽는다), 도는 중·멈춤 직후 문구.

### 완료 조건

**EditMode 테스트** (`RouletteSettingsTests`, `RouletteTests`)

- `RouletteSettings` 기본 값이 스펙 표와 같다: 칸별 1, 2, 3, 5, 10, 30 / 하루 무료 횟수 3 / 회전 시간 3.
- `Validate()`는 기본 값에서 예외를 던지지 않는다.
- `Validate()`는 칸이 6개가 아닐 때, 젬 개수가 1보다 작은 칸이 있을 때, 하루 무료 횟수가 1보다 작을 때 각각 `InvalidOperationException`을 던진다.
- `Roulette` 생성자: 하루 횟수 1 미만, 쓴 횟수 음수, 예정 결과가 0~5 밖이면 `ArgumentOutOfRangeException`. 예정 결과 `null`과 0, 5는 통과한다.
- `GetRemainingCount(today)`:
  - 돌린 적 없음 → 하루 횟수.
  - 같은 날 쓴 횟수 0, 1, 하루 횟수만큼 → 하루 횟수, 하루 횟수 − 1, 0.
  - 오늘이 마지막 날짜보다 하루 뒤 → 쓴 횟수가 얼마든 하루 횟수.
  - 오늘이 마지막 날짜보다 하루 앞(시계를 뒤로 돌림) → 다시 채우지 않고 `하루 횟수 − 쓴 횟수`.
  - 쓴 횟수가 하루 횟수보다 큼(SO 값을 줄인 경우) → 0.
- `CanSpin(today)`: 남은 횟수 1 이상이면 true, 0이면 false.
- 날짜에 시각이 섞여 들어와도 날짜만 비교한다(`today.Date`).

**Play 확인**

- GameScene을 Play하면 룰렛 버튼이 HUD 우상단에 보이고 `AttendanceButton`과 겹치지 않는다. 처음 Play에서 `RedDot`이 켜져 있다.
- 버튼을 누르면 팝업이 열리고 `남은 횟수: 3/3`, `돌리기를 눌러 젬을 받으세요!`가 보이며 `SpinButton`은 눌러질 상태다.
- `Amount0~5`에 `1, 2, 3, 5, 10, 30`이 보인다. SO 값을 바꾸고(예: 5번 칸 50) 다시 Play하면 칸 숫자가 따라 바뀐다.
- `CloseButton`을 누르면 닫히고, 팝업 바깥을 눌러도 닫히지 않는다. 로그인 직후·재시작 때 팝업이 저절로 열리지 않는다.
- 저장 값을 직접 넣고 Play한다(PlayerPrefs를 에디터에서 쓰거나 에디터 스크립트 사용):
  - 오늘 날짜 + 쓴 횟수 3 → `RedDot`이 꺼져 있고, 팝업은 `남은 횟수: 0/3`, `오늘은 모두 돌렸어요. 내일 또 오세요!`, `SpinButton` 회색이다. 버튼은 그래도 눌러져 팝업이 열린다.
  - 어제 날짜 + 쓴 횟수 3 → 다시 채워져 `남은 횟수: 3/3`, `RedDot` 켜짐.
  - 내일 날짜 + 쓴 횟수 1 → 다시 채우지 않아 `남은 횟수: 2/3`.
  - 쓴 횟수에 음수, 예정 결과에 9, 날짜에 깨진 문자열 → 에러 없이 기본값으로 시작한다(`남은 횟수: 3/3`).
- SO의 하루 무료 횟수를 5로 바꾸고 Play하면 `남은 횟수: 5/5`처럼 분모가 따라 바뀐다.
- SO를 잘못 만들면(칸 5개, 젬 0, 하루 횟수 0) 인스펙터에서 경고가 뜨고, Play하면 Console에 예외가 난다.
- 계정을 바꿔 로그인하면 계정별 키라 서로 다른 기록으로 보인다. 로그인 없이 GameScene을 실행하면 경고를 남기고 LoginScene이 열린다.
- Console에 컴파일 오류가 없다.

---

## 태스크 2: SpinButton을 누르면 휠이 돌고 멈추면 젬을 받는다

### 설명

`SpinButton`을 누르면 결과 칸이 정해지고 휠이 돌다가 `Pin` 아래에 그 칸이 서며, 멈춘 순간 횟수가 줄고 젬이 들어온다. "예정 결과"를 먼저 저장하므로 돌다가 Play를 멈췄다 다시 시작해도 같은 칸이 나온다. 결과 문구, `RedDot` 꺼짐, 도는 중 버튼 막힘까지 한 번의 돌리기가 처음부터 끝까지 보인다.

만드는 것:

- `Roulette`: `ReserveSlot(random)`, `RecordSpin(pressedDate)`, `ClearPending()`.
- `RouletteManager`: `System.Random` 필드, `TryStartSpin(out slot)`, `IsSpinning`, `RecordSpin()`, `ClearPending()`. 시작·완료마다 `OnRouletteChanged`를 낸다. `RecordSpin()`은 **쓴 횟수 → 마지막으로 돌린 날짜** 순서로 저장하고, 순서가 중요한 이유를 주석으로 남긴다. 새로 뽑았을 때만 예정 결과를 저장하고, 횟수와 젬은 시작 때 저장하지 않는다.
- `CompleteRouletteSpinUseCase`: `CanExecute()`, `Execute()`. 순서는 칸의 젬 개수 읽기 → `RecordSpin()` → `CurrencyManager.Add`(젬) → `ClearPending()`. 지급한 젬 개수(실행 안 됨은 0)를 돌려준다.
- `RouletteWheelAngle`: `GetStopAngle(slot)`, `GetSpinEndAngle(currentZ, slot, turns)`.
- `UI_RoulettePopup`: `SpinButton` 연결, `Wheel`의 `DORotate`(회전 시간, `Ease.OutCubic`, 5바퀴), 회전 끝 `OnComplete`에서 UseCase 호출, `_lastGemAmount`, `Refresh()`가 네 상태(열림 1회 이상 / 열림 0회 / 도는 중 / 멈춤 직후)를 모두 그린다. `OnDestroy`에서 트윈을 `Kill`한다.
- `UI_RouletteButton`: `OnRouletteChanged`로 `RedDot`을 갱신한다(마지막 회차가 멈추면 그 자리에서 끈다).

만들지 않는 것: 날짜가 바뀌었는지 감지(`DateChangeDetector` 연결, 앱 복귀·돌리기 때 날짜 다시 확인)와 자정 걸친 회차 검증은 태스크 3.

### 완료 조건

**EditMode 테스트** (`RouletteTests`, `RouletteWheelAngleTests`)

- `ReserveSlot`:
  - 예정 결과가 없을 때 `0.0` → 0, `0.999…` → 5, `1/6` 경계 값 → 1, 각 칸의 구간 안쪽 값 → 그 칸 번호.
  - 난수가 `[0, 1)` 밖(`-0.1`, `1.0`)이면 `ArgumentOutOfRangeException`.
  - 뽑은 칸이 `PendingSlot`에 저장된다.
  - 예정 결과가 있으면 난수가 무엇이든(범위 밖 값 포함) 그 칸을 돌려주고 `PendingSlot`은 그대로다.
  - 두 번 연속 부르면 같은 칸이다(예정 결과 유지).
- `RecordSpin(pressedDate)`:
  - 돌린 적 없음 → 쓴 횟수 1, 마지막 날짜 = 누른 날.
  - 같은 날 → 쓴 횟수 + 1, 날짜 그대로.
  - 누른 날이 마지막 날짜보다 뒤 → 쓴 횟수 1로 리셋, 날짜 = 누른 날.
  - 누른 날이 마지막 날짜보다 앞(시계를 뒤로 돌림) → 쓴 횟수 + 1, 날짜 그대로.
  - 예정 결과가 없으면 `InvalidOperationException`.
  - 예정 결과는 `RecordSpin`이 지우지 않는다(지우는 것은 `ClearPending`).
- `ClearPending()`: `PendingSlot`이 `null`이 되고, 이미 없을 때 불러도 예외가 없다. 지운 뒤 `ReserveSlot`은 새로 뽑는다.
- `RouletteWheelAngle.GetStopAngle`: 0~5번 칸이 `330, 270, 210, 150, 90, 30`이다(`−30 − 60N`을 `[0, 360)`으로). 범위 밖 칸(−1, 6)은 `ArgumentOutOfRangeException`.
- `GetSpinEndAngle(currentZ, slot, turns)`:
  - 결과가 `currentZ`보다 작다(시계 방향).
  - `currentZ`와의 차이가 최소 `turns`바퀴(`turns × 360`) 이상이다.
  - 결과를 360으로 나눈 나머지가 `GetStopAngle(slot)`과 같다.
  - `currentZ`가 0, 330, −725처럼 임의여도 위 세 가지가 성립한다(이어서 돌기).

**Play 확인**

- 팝업을 열고 `SpinButton`을 누르면 `MessageText`가 `돌리는 중...`이 되고, 도는 동안 `SpinButton`·`CloseButton`이 눌리지 않는다. `RemainingText`는 누르기 전 숫자 그대로다. 빠르게 두 번 눌러도 한 번만 돈다.
- `Wheel`만 돌고 `Ring`, `Pin`, `Hub`는 돌지 않는다. 약 3초 동안 여러 바퀴 돌며 점점 느려진다.
- 멈추면 결과 칸이 `Pin` 아래에 선다. 6칸 모두 정확히 선다(0번부터 5번까지 여러 번 돌려 확인하거나, 매니저 난수를 임시로 고정해 6칸을 한 번씩 확인한 뒤 되돌린다).
- 멈춘 직후 `RemainingText`가 1 줄고, `MessageText`가 `젬 N개를 받았어요!`(N = 멈춘 칸의 숫자)이다. HUD 젬이 N만큼 늘고, 젬이 저장되어 Play를 다시 시작해도 남아 있다.
- 다음 돌리기는 멈춘 각도에서 이어서 돈다(휠이 튀지 않는다).
- 마지막 회차(3번째)가 멈추면 문구는 `젬 N개를 받았어요!`이고 `SpinButton`은 회색, `RedDot`은 그 자리에서 꺼진다. 팝업을 닫았다 다시 열면 `오늘은 모두 돌렸어요. 내일 또 오세요!`다.
- 횟수 0이면 `SpinButton`을 눌러도 아무 일도 없다.
- **도는 중 Play를 멈췄다가 다시 시작**하면 횟수·젬이 누르기 전과 같고, 다시 돌리면 **이전에 나왔던 것과 같은 칸**이 나온다(끄고 다시 돌려 결과 고르기 방지). 몇 번 반복해도 같다.
- 멈춘 뒤 PlayerPrefs를 보면 쓴 횟수·마지막 날짜가 갱신되어 있고 예정 결과 키는 없다.
- 도는 중 앱을 백그라운드로 보냈다 복귀해도 회전이 이어져 정상 지급된다 `(사람)`.
- Console에 컴파일 오류와 예외가 없다.

---

## 태스크 3: 날짜가 바뀌어도 규칙이 지켜진다

### 설명

게임을 켜 둔 채 자정이 지나거나, 자정 직전에 누른 회차가 자정 뒤에 멈추거나, 어제 눌렀다 꺼진 예정 결과가 오늘 이어지는 경우에도 `spec-fixed.md`의 "돌리기 규칙", "엣지 케이스"대로 동작하게 한다. 태스크 1·2의 코드에 날짜 변경 감지를 연결하고, 날짜가 걸린 경계를 EditMode 테스트로 굳힌다.

만드는 것:

- `RouletteManager`: 선행 작업의 `DateChangeDetector` 필드, `CheckDateChanged()`(바뀌었을 때만 `OnRouletteChanged`), `OnApplicationPause(false)`에서 부르기, `TryStartSpin`이 시작 때 날짜를 다시 확인하기. 누른 날은 실행 중에만 든다.
- `UI_RoulettePopup.Open()`이 `CheckDateChanged()`부터 부른다.
- 날짜 변경 이벤트로 `RedDot`과 팝업(열려 있다면)이 다시 그려진다. 도는 중에 날짜가 바뀌어도 회전은 이어지고, 멈춤 직후 `RemainingText`는 오늘(새 날) 기준이다.
- 위 동작을 `adr.md` ADR-002·003의 규칙대로 주석으로 남긴다.

만들지 않는 것: 자정 실시간 감지, 시계 조작 감지·처벌(범위 밖).

### 완료 조건

**EditMode 테스트** (`RouletteTests`: 날짜 경계 시나리오. 이미 구현된 메서드의 조합을 굳히는 테스트라 처음부터 통과할 수 있다. 통과해도 정상이다.)

- 자정 넘겨 멈춤: 어제 쓴 횟수 2, 마지막 날짜 어제, 누른 날 어제 → `RecordSpin(어제)` 뒤 쓴 횟수 3, 날짜 어제. 이 상태에서 오늘 기준 남은 횟수는 하루 횟수(예: `3/3`)다. 새 날의 횟수는 줄지 않는다.
- 어제 눌렀다가 꺼져 예정 결과가 남은 채 오늘 누름: `ReserveSlot`은 예정 결과 칸을 돌려주고, `RecordSpin(오늘)` 뒤 쓴 횟수 1, 날짜 오늘.
- 어제 3회를 다 쓴 상태에서 오늘 첫 회: 오늘 남은 횟수 3 → `RecordSpin(오늘)` 뒤 남은 횟수 2.
- 시계를 뒤로 돌림: 마지막 날짜가 오늘보다 뒤면 남은 횟수가 하루 횟수로 돌아가지 않는다. 그 상태에서 `RecordSpin`(누른 날 ≤ 마지막 날짜)은 쓴 횟수 + 1, 날짜 그대로.
- 시계를 앞으로 돌림: 마지막 날짜보다 오늘이 뒤면 다시 채워진다(막지 않는다).
- 날짜 변경 판단(`DateChangeDetector`)은 선행 작업의 `DateChangeDetectorTests`가 맡는다. 이 태스크가 그 테스트를 깨뜨리지 않는다.

**Play 확인**

- 어제 날짜 + 쓴 횟수 3으로 저장하고 Play하면 팝업이 `남은 횟수: 3/3`, `RedDot` 켜짐이다. 한 번 돌리면 쓴 횟수 1, 마지막 날짜 오늘로 기록된다.
- 팝업이 닫힌 채 날짜가 바뀐 상태에서 팝업을 열면 새 날짜 기준으로 다시 그린다. 앱 복귀(`OnApplicationPause(false)`) 때도 `RedDot`이 새 날짜 기준으로 갱신된다 `(사람)`: 3회를 다 쓴 뒤 기기 날짜를 하루 뒤로 바꾸고 앱을 백그라운드에 보냈다 복귀하면 `RedDot`이 켜진다.
- 기기 날짜를 하루 뒤로 바꾼 직후 `SpinButton`을 눌러도 새 날짜 기준으로 시작한다 `(사람)`.
- 자정이 걸친 회차 `(사람)`: 기기 시각을 23:59:58 근처로 맞추고 마지막 1회를 누르면, 자정을 넘겨 멈춘 뒤 `RemainingText`가 `3/3`(새 날 기준)이고 어제 기록의 쓴 횟수는 3으로 남아 있다. 다음 날 첫 회가 `2/3`이 된다.
- 기기 시계를 뒤로 돌려도 횟수가 다시 채워지지 않고 오류도 나지 않는다 `(사람)`.
- 도는 중에 팝업을 닫지 못하고, 날짜가 바뀐 뒤에도 멈춤 직후 문구가 `젬 N개를 받았어요!`로 그려진다.
- 출석 쪽 날짜 동작(창 열기·앱 복귀·수령)이 이전과 같다(선행 리팩터링 회귀 확인).
- Console에 컴파일 오류가 없다.

---

## 확인 방법 메모

- 저장 값을 직접 넣는 Play 확인은 PlayerPrefs를 에디터에서 쓰거나 임시 에디터 스크립트로 한다. 임시 스크립트는 확인이 끝나면 지우고 커밋하지 않는다.
- Editor에서 기기 날짜를 바꿀 수 없으므로, 날짜가 걸린 조건은 EditMode 테스트가 규칙을 굳히고 `(사람)`이 기기에서 한 번 확인한다.
- 태스크는 번호 순서로 만든다. 2는 1의 매니저·팝업을, 3은 2의 시작·완료를 이어 쓴다.
