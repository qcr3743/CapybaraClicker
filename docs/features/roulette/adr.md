# 룰렛 구조 결정 (ADR)

`spec-fixed.md`의 룰렛 스펙을 어떤 구조로 만들지 정한 기록이다. 규칙·수치·문구의 원본은 `spec-fixed.md`이고, 이 문서는 그 규칙을 어느 클래스가 어떻게 맡는지만 정한다. 근거로 삼은 기존 코드는 출석(`Outgame/Attendance`, `UI/Attendance`)과 피버(`Outgame/Fever`)이며, 구조 규칙은 `.claude/rules/outgame.md`를 따른다.

각 ADR은 상황 / 결정 / 이유 / 장점 / 단점 / 다른 안 순서로 적는다.

## 한눈에 보기

| 계층 | 위치 | 클래스 | 맡는 일 |
| --- | --- | --- | --- |
| Domain | `Outgame/Roulette/4.Domain` | `Roulette`, `IReadOnlyRoulette` | 쓴 횟수·마지막 날짜·예정 결과를 들고 남은 횟수, 결과 칸, 멈출 때 기록을 계산한다 (ADR-001) |
| Domain | `Outgame/Roulette/4.Domain` | `RouletteSettingsSO` | 칸별 젬 개수, 하루 무료 횟수, 회전 시간과 그 검사 (ADR-006) |
| Domain | `Outgame/Roulette/4.Domain` | `IRouletteRepository` | 저장 값 세 개의 `Load`·`Save` (ADR-004) |
| Repository | `Outgame/Roulette/5.Repository` | `PlayerPrefsRouletteRepository` | 계정별 PlayerPrefs 저장 (ADR-004) |
| Manager | `Outgame/Roulette/3.Manager` | `RouletteManager` | 엔티티를 들고 오늘 날짜·난수·누른 날을 정하고, 저장하고 `OnRouletteChanged`로 알린다 (ADR-002, ADR-003) |
| UseCase | `Outgame/Roulette/2.UseCase` | `CompleteRouletteSpinUseCase` | 멈춘 뒤 "기록 저장 → 젬 지급 → 예정 결과 지우기" (ADR-005) |
| UI | `UI/Roulette` | `UI_RouletteButton` | 팝업 열기, `RedDot` (ADR-008) |
| UI | `UI/Roulette` | `UI_RoulettePopup` | 텍스트·버튼 상태, 휠 회전 연출 (ADR-007, ADR-008) |
| UI | `UI/Roulette` | `RouletteWheelAngle` | 칸 번호 → 휠이 멈출 각도 계산 (ADR-007) |
| Core | `Core/Time` | `DeviceDate`, `DateChangeDetector` | 오늘 날짜를 정하는 유일한 곳, 날짜가 바뀌었는지 판단. 출석과 함께 쓴다 (ADR-002) |
| Test | `Tests/Editor/Roulette`, `Tests/Editor/Core` | `RouletteTests`, `RouletteSettingsTests`, `RouletteWheelAngleTests`, `DateChangeDetectorTests` | EditMode 테스트 |

돌리기 한 번의 흐름:

```
SpinButton 클릭
 └ UI_RoulettePopup → RouletteManager.TryStartSpin(out slot)
     ├ 날짜 다시 확인, 남은 횟수 ≥ 1, 도는 중 아님 확인
     ├ 누른 날 = 오늘 (메모리에만)
     ├ Roulette.ReserveSlot(난수) → 새로 뽑았으면 예정 결과 저장
     └ OnRouletteChanged (IsSpinning = true → 팝업이 "돌리는 중" 상태로 다시 그림)
 └ UI: 휠을 slot 각도로 회전 (DOTween, 회전 시간)
     └ 회전 끝(OnComplete) → CompleteRouletteSpinUseCase.Execute()
         ├ RouletteManager.RecordSpin()      : 누른 날 기준 쓴 횟수·날짜 저장
         ├ CurrencyManager.Add(젬)           : 젬 지급·저장
         └ RouletteManager.ClearPending()    : 예정 결과 지우기·저장, IsSpinning = false → OnRouletteChanged
```

---

## ADR-001: 룰렛 기록을 엔티티 `Roulette`로 들고 `RouletteManager`가 바꾼다

- **상황**: 룰렛 상태는 그날 쓴 횟수, 마지막으로 돌린 날짜, 예정 결과 세 값이다. 남은 횟수, 돌릴 수 있나, 결과 칸, 멈출 때 기록하는 법은 이 세 값과 오늘 날짜·누른 날·난수·하루 횟수로 계산한다. 날짜 경계(같은 날·하루 뒤·하루 앞·자정 넘겨 멈춤)와 예정 결과 우선·유지를 EditMode 테스트로 고정해야 한다.
- **결정**: `4.Domain`에 엔티티 `Roulette`를 두고 `IReadOnlyRoulette`로만 내보낸다.
  - `Roulette(int dailyCount, int usedCount, DateTime? lastSpunDate, int? pendingSlot)`: 하루 횟수 1 이상, 쓴 횟수 0 이상, 예정 결과는 없음 또는 0~5인지 검사하고 어기면 `ArgumentOutOfRangeException`을 던진다.
  - 읽기: `DailyCount`, `UsedCount`, `LastSpunDate`, `PendingSlot`.
  - `int GetRemainingCount(DateTime today)`: 돌린 적 없거나 `today.Date > LastSpunDate`면 `DailyCount`, 아니면 `Max(0, DailyCount − UsedCount)`.
  - `bool CanSpin(DateTime today)`: `GetRemainingCount(today) >= 1`.
  - `int ReserveSlot(double random)`: 예정 결과가 있으면 난수를 보지 않고 그 칸을 돌려준다. 없으면 `random`이 `[0, 1)` 밖일 때 `ArgumentOutOfRangeException`, 안이면 `Min((int)(random × SlotCount), SlotCount − 1)`을 예정 결과로 두고 돌려준다.
  - `void RecordSpin(DateTime pressedDate)`: 돌린 적 없거나 `pressedDate.Date > LastSpunDate`면 쓴 횟수 1, 날짜 = `pressedDate.Date`. 아니면 쓴 횟수 + 1, 날짜는 그대로 둔다. 예정 결과가 없으면 `InvalidOperationException`을 던진다.
  - `void ClearPending()`: 예정 결과를 없앤다.
  - `RouletteManager`가 엔티티를 들고 있는 유일한 곳이다.
- **이유**:
  - 스펙의 규칙이 모두 "저장 값 세 개 + 바깥에서 받는 값(날짜·난수)"의 계산이라, 씬·UI·저장 방식을 모르는 도메인 클래스 하나에 모을 수 있다.
  - outgame.md는 "상태를 자기 메서드로만 바꾸고 읽기 전용 인터페이스로 내보내는 엔티티"를 정해 두었고, 출석(`Attendance`)과 피버(`Fever`)가 이미 이 모양이다. 같은 모양으로 만들면 새로 배울 구조가 없다.
  - 규칙이 MonoBehaviour 밖에 있어야 날짜와 난수를 직접 넣는 EditMode 테스트로 경계를 고정할 수 있다.
- **장점**:
  - `spec-fixed.md`의 "돌리기 규칙", "결과 칸 뽑기와 예정 결과" 절이 엔티티 메서드 하나씩에 대응해, 규칙을 찾고 고칠 곳이 한 군데다.
  - 숫자와 날짜만 넣는 EditMode 테스트로 모든 경계를 확인한다.
  - UI는 `IReadOnlyRoulette`만 받아 상태를 바꿀 수 없다.
- **단점**:
  - 엔티티와 읽기 전용 인터페이스 두 파일이 생겨 값 객체 하나보다 파일이 많다.
  - 하루 횟수를 생성 때 받으므로, 실행 중에 SO 값을 바꿔도 엔티티를 다시 만들기 전까지 반영되지 않는다(다음 실행부터 반영된다).
  - `RecordSpin`의 "누른 날 ≤ 마지막 날짜면 + 1" 분기는 겉보기에 불필요해 보여 "멈춘 날 기준"으로 단순화하기 쉽다. 그러면 자정 넘겨 멈춤 규칙이 깨지므로 테스트로 고정해야 한다.
- **다른 안**:
  - 값 객체 + static 규칙(`RouletteRecord` struct + `RouletteRule`): 테스트는 가장 쉽다. 그러나 출석·피버와 모양이 달라지고, 매니저가 새 값으로 바꿔 끼우는 코드가 늘어나 고르지 않았다.
  - 규칙을 매니저에 둔다: 파일이 줄지만 MonoBehaviour라 날짜 경계를 EditMode 테스트로 확인하기 어려워 고르지 않았다.
  - "도는 중"과 누른 날까지 엔티티에 넣는다: 저장하지 않는 실행 중 상태가 저장 값과 섞여 생성자와 저장소가 헷갈려 고르지 않았다(ADR-003).

## ADR-002: 오늘 날짜와 날짜 변경 판단은 `Core/Time`의 공용 코드로 모아 출석과 함께 쓰고, 난수는 매니저가 정한다

- **상황**: 하루의 경계는 기기 현지 자정이고, 결과는 6칸 같은 확률이다. 도메인이 `DateTime.Now`나 난수를 직접 만들면 날짜 경계와 칸 번호를 테스트로 정할 수 없다. 출석 매니저는 이미 `GetToday()`(`DateTime.Now.Date`), `_lastCheckedDate`, `CheckDateChanged()`, `OnApplicationPause`로 오늘 날짜와 날짜 변경을 처리하는데, 룰렛도 같은 일을 해야 한다. `UnityEngine.Random.value`는 `[0, 1]`로 1이 나올 수 있어 `floor(1 × 6) = 6`이 범위를 넘는다.
- **결정**:
  - `Core/Time/DeviceDate`(static class): `public static DateTime Today => DateTime.Now.Date;`. 게임 전체에서 오늘 날짜를 정하는 유일한 곳이다.
  - `Core/Time/DateChangeDetector`(MonoBehaviour가 아닌 일반 클래스): `DateChangeDetector(DateTime today)`로 마지막으로 확인한 날짜를 기억하고, `bool HasChanged(DateTime today)`는 날짜가 다르면(시계를 뒤로 돌린 경우 포함) 새 날짜를 기억하고 true, 같으면 false를 돌려준다.
  - `RouletteManager`는 `GetToday()`에서 `DeviceDate.Today`를 돌려주고, `DateChangeDetector` 필드를 든다. `CheckDateChanged()`는 `HasChanged(GetToday())`가 true일 때만 `OnRouletteChanged`를 낸다. 팝업 열기, 앱 복귀(`OnApplicationPause(false)`), 돌리기 시작 때 부른다. 자정은 실시간으로 감지하지 않는다.
  - **출석도 같은 코드로 바꾼다.** `AttendanceManager`의 `GetToday()`는 `DeviceDate.Today`를 돌려주고, `_lastCheckedDate` 비교를 `DateChangeDetector`로 바꾼다. 공개 메서드(`GetToday()`, `CheckDateChanged()`)와 이벤트는 그대로 두어 `ClaimAttendanceUseCase`와 출석 UI는 고치지 않는다. 이 변경은 룰렛 이슈보다 먼저 하는 **별도 리팩터링**이며, 출석 동작은 바꾸지 않고 기존 출석 테스트가 계속 통과해야 하며 따로 커밋한다.
  - 난수는 룰렛 매니저의 `System.Random` 필드에서 `NextDouble()`(`[0, 1)`)로 만들어 `ReserveSlot`에 넘긴다. 난수는 룰렛만 쓰므로 공용으로 모으지 않는다.
  - `System.Random`의 시드는 기본 생성자(시각 기반)에 맡기지 않고 `new System.Random(Guid.NewGuid().GetHashCode())`로 정한다.
- **이유**:
  - 스펙이 "도메인은 오늘 날짜와 난수를 매개변수로 받는다"고 정했고, 그 값을 만드는 곳이 하나여야 한다.
  - 출석과 룰렛이 "기기 현지 자정, 실시간 감지 없음, 세 시점에 다시 확인"이라는 같은 규칙을 쓴다. 코드를 두 벌 두면 한쪽만 고쳐 두 기능의 날짜 동작이 어긋날 수 있다.
  - 서버 시각으로 바꿀 때 고칠 곳이 `DeviceDate` 한 곳이 된다.
  - 날짜 변경 판단을 MonoBehaviour 밖으로 빼면 EditMode 테스트로 확인할 수 있다. 지금 출석의 `CheckDateChanged()`는 매니저 안에 있어 테스트로 덮지 못한다.
  - `System.Random.NextDouble()`은 스펙의 "0 이상 1 미만"과 범위가 정확히 같다.
  - 기본 생성자의 시드는 시각(ms)이라 실행 때마다 값이 서로 가깝다. 이 생성기는 가까운 시드에서 첫 몇 번의 값이 거의 같게 나와, 구현 뒤 Play에서 실행할 때마다 첫 결과가 같은 칸(5번 칸, 30젬)으로 나오는 것을 확인했다. 시드를 Guid 해시로 정하면 시드가 넓게 퍼져 첫 결과도 고르게 나온다(수정 뒤 Play에서 칸이 달라지는 것을 확인했다).
- **장점**:
  - 두 기능의 날짜 동작이 코드 수준에서 같다.
  - 서버 시각 도입 때 `DeviceDate` 한 곳만 고친다.
  - `DateChangeDetectorTests`로 같은 날·다음 날·시계를 뒤로 돌림을 EditMode로 확인한다. 출석도 덤으로 이 테스트의 보호를 받는다.
  - 테스트가 `today`와 `random`을 직접 넣어 `0.0 → 0번`, `0.999… → 5번`, 같은 날·하루 뒤·하루 앞을 확인한다.
- **단점**:
  - 이미 끝난 출석 코드(`AttendanceManager`)를 고친다. 동작을 바꾸지 않는 리팩터링이지만 회귀 위험이 있어, 출석 EditMode 테스트와 Play(창 열기·앱 복귀·수령 때 날짜 확인)로 다시 확인해야 한다.
  - `OnApplicationPause`에서 `CheckDateChanged()`를 부르는 몇 줄은 매니저마다 남는다. 매니저마다 이벤트가 달라 공용으로 빼면 오히려 복잡해진다.
  - `DeviceDate`가 static이라 매니저 안에서 날짜를 바꿔 끼울 수 없다. 날짜를 넣는 테스트는 도메인과 `DateChangeDetector`에서만 한다.
  - 매니저 안의 난수는 테스트에서 고정할 수 없어, "실제로 고르게 뽑는가"는 테스트로 확인하지 않는다. 시드도 Guid로 정해 실행마다 달라지므로 같은 결과를 재현하려면 Play에서 칸을 따로 지정해야 한다. 프로젝트의 다른 난수(`UnityEngine.Random`)와 종류가 섞인다.
  - 시드 문제는 EditMode 테스트로 잡을 수 없다(매니저 안에서 만들어지는 값이다). 시드를 정하는 한 줄을 기본 생성자로 되돌리면 같은 문제가 다시 생기므로 코드 주석으로 이유를 밝혀 둔다.
  - 게임을 켜 둔 채 자정이 지나면, 세 시점 중 하나가 오기 전까지 `RedDot`과 팝업이 전날 상태로 남는다. 기기 시계 조작은 막지 못한다(서버 시각 도입 때 다룬다).
- **다른 안**:
  - 출석과 같은 코드를 룰렛 매니저에 한 벌 더 둔다: 다른 기능을 건드리지 않지만, 같은 규칙이 두 곳에 생겨 어긋날 수 있어 고르지 않았다.
  - 공통 부모 클래스 `DailyManagerBase<T> : SingletonBehaviour<T>`에 날짜 처리를 넣는다: `OnApplicationPause`까지 모을 수 있지만, 상속 단계가 늘고 매니저마다 이벤트가 달라 부모가 이벤트를 다루기 어색해 고르지 않았다.
  - `IClock`, `IRandom` 인터페이스 주입: 매니저에서도 날짜·난수를 바꿔 끼울 수 있지만 구현이 하나뿐이라 과한 추상화라서 고르지 않았다(출석 ADR-002와 같은 판단).
  - `UnityEngine.Random.value`: Unity 난수로 통일되지만 1이 나오는 경우를 따로 막아야 해서 고르지 않았다. 엔티티의 `Min` 보정은 만일을 위한 두 번째 방어선으로만 둔다.
  - 기본 시드의 `new System.Random()`: 코드가 가장 짧지만 위 이유로 실행 때마다 첫 결과가 한 칸으로 몰려 고르지 않았다(구현 중 Play에서 확인해 시드를 바꿨다).

## ADR-003: 돌리기를 "시작"과 "완료" 두 단계로 나누고, 누른 날과 "도는 중"은 매니저가 메모리에만 든다

- **상황**: 스펙은 누를 때 결과를 정해 예정 결과만 저장하고, 멈출 때 횟수를 쓰며, 쓴 횟수는 누른 날에 속한다고 정했다. 누른 날은 저장하지 않는다. 시작은 룰렛 매니저 하나로 끝나지만, 완료는 재화 매니저와 함께한다.
- **결정**:
  - `RouletteManager.TryStartSpin(out int slot)`: 날짜를 다시 확인하고, 도는 중이거나 `CanSpin(today)`가 false면 false를 돌려준다. 아니면 `_pressedDate = today`로 두고 `ReserveSlot(난수)`로 칸을 정한다. 새로 뽑았으면 예정 결과를 저장한다. 횟수와 젬은 저장하지 않는다. `IsSpinning`이 바뀌었으므로 `OnRouletteChanged`를 낸다.
  - `bool IsSpinning`: `_pressedDate`가 있으면 true다. "도는 중"을 아는 **유일한 곳**이며, UI도 이 값을 읽어 화면을 그린다(ADR-008).
  - 완료는 ADR-005의 UseCase가 `RecordSpin()` → `CurrencyManager.Add` → `ClearPending()` 순서로 부른다. 매니저의 `RecordSpin()`은 `_pressedDate`를 엔티티에 넘기고, `ClearPending()`은 `_pressedDate`를 비운 뒤 `OnRouletteChanged`를 낸다.
  - 시작에는 UseCase를 두지 않는다.
- **이유**:
  - 스펙의 "누를 때 정하고, 멈출 때 쓴다"가 시간상 떨어진 두 사건이라, 메서드도 두 개여야 그 사이(휠이 도는 3초)를 표현할 수 있다.
  - 누른 날은 시작과 완료 사이에서만 필요하고 저장하지 않는 값이라, 저장 값을 든 엔티티가 아니라 실행 중 상태를 드는 매니저가 맡는 편이 맞다.
  - UI가 누른 날을 들면 화면 코드가 규칙에 쓰이는 값을 만들게 된다. 매니저가 들면 UI는 "시작"과 "완료"만 부르면 된다.
  - outgame.md는 "매니저 하나로 끝나는 일이면 UseCase를 만들지 않는다"고 정했다.
- **장점**:
  - 도는 중에 앱이 꺼지면 `_pressedDate`는 사라지고 예정 결과만 남는다. 다음에 누르면 새 누른 날과 같은 칸으로 돌아가 "끄고 다시 돌리기"가 막힌다.
  - `IsSpinning` 덕분에 UI가 버튼을 막지 못하는 경우에도 시작이 두 번 되지 않는다(두 번째 방어선).
  - "도는 중"이 매니저 한 곳에만 있어, 규칙(시작 막기)과 화면(버튼 막기, `돌리는 중...`)이 같은 값을 본다.
  - UI는 누른 날을 몰라도 된다.
- **단점**:
  - 매니저가 저장하지 않는 상태(`_pressedDate`)를 들게 되어, 매니저 상태가 "저장 값 + 실행 중 값" 두 종류가 된다.
  - 이 처리는 MonoBehaviour 안에 있어 EditMode 테스트로 덮지 못하고 Play로 확인해야 한다. 규칙 자체는 엔티티 `RecordSpin(pressedDate)` 테스트로 고정한다.
  - 완료가 끝내 불리지 않으면(예: 트윈이 다른 이유로 죽음) 같은 실행 동안 `IsSpinning`이 true로 남아 다시 돌릴 수 없고, 팝업도 `돌리는 중...`에 머문다. UI가 회전 끝에 반드시 완료를 부를 책임을 진다.
- **다른 안**:
  - 누른 날을 UI가 들고 있다가 UseCase에 넘긴다: 매니저가 가벼워지지만 UI가 규칙 값을 만들고 잘못 넘길 수 있어 고르지 않았다.
  - 누른 날도 저장한다: 앱이 꺼져도 남지만, 다음에 누를 때 언제나 새 날짜로 덮으므로 쓸 일이 없는 저장 값이라 고르지 않았다(`spec-fixed.md` "돌리기 처리 순서" 절).
  - 시작에도 `StartRouletteSpinUseCase`를 둔다: 시작과 완료의 모양은 맞지만 매니저 하나로 끝나는 일이라 outgame.md 규칙에 어긋나 고르지 않았다.

## ADR-004: 저장소는 원본 세 값만 키별로 저장하고, 범위 맞추기는 매니저가 한다

- **상황**: 재화·출석은 계정(이메일)별 PlayerPrefs에 키별 `Load`·`Save`로 저장하고, 저장소에는 규칙을 넣지 않는다. 룰렛은 쓴 횟수, 마지막으로 돌린 날짜, 예정 결과를 저장하고, 예정 결과는 "없음"도 저장해야 한다.
- **결정**:
  - `IRouletteRepository`에 `LoadUsedCount`/`SaveUsedCount(int)`, `LoadLastSpunDate`/`SaveLastSpunDate(DateTime)`, `LoadPendingSlot`/`SavePendingSlot(int?)`를 둔다.
  - 키 앞에 `{이메일}_Roulette_`를 붙인다. `SavePendingSlot(null)`은 키를 지운다.
  - 값이 없거나 읽을 수 없으면 0, 돌린 적 없음(`null`), 예정 결과 없음(`null`)을 돌려준다.
  - 매니저 `Awake`가 쓴 횟수를 0 이상으로 맞추고, 예정 결과가 0~5 밖이면 없음으로 본 뒤 엔티티를 만든다.
  - 구현 `PlayerPrefsRouletteRepository`는 매니저 `Awake` 한 곳에서만 만들고, `Save`마다 `PlayerPrefs.Save()`를 부른다.
  - 매니저의 `RecordSpin()`은 **쓴 횟수 → 마지막으로 돌린 날짜** 순서로 저장한다.
- **이유**:
  - outgame.md의 저장소 규칙(키별 `Load`·`Save`, 규칙 없음, 기본값 반환)과 출석 저장소(`PlayerPrefsAttendanceRepository`)가 이미 이 모양이다.
  - 남은 횟수처럼 계산으로 나오는 값은 저장하지 않는다는 스펙 규칙을 지키려면 원본 세 값만 저장해야 한다.
  - ADR-005의 "기록 저장 → 지급 → 지우기"가 꺼짐 시나리오대로 동작하려면 각 단계가 그때그때 디스크에 남아야 하므로 키별로 따로 저장한다.
  - 예정 결과 "없음"을 키 삭제로 나타내면 손상 값(범위 밖 숫자)과 구별된다.
  - 쓴 횟수와 날짜는 따로 저장되므로 그 사이에 꺼질 수 있다. 순서를 "쓴 횟수 → 날짜"로 정하면 그 사이에 꺼져도 "아직 기록 안 됨"과 같은 결과가 된다. 반대 순서면 남은 횟수가 0이 되는 사고가 난다. 예시는 아래와 같다.

    어제(12/8) 3회를 다 쓰고, 오늘(12/9) 첫 회를 멈춘 순간 꺼진 경우. 엔티티는 쓴 횟수 3 → 1, 날짜 12/8 → 12/9로 바뀌었고, 디스크에 하나만 쓰인 상태다.

    | 저장 순서 | 디스크에 남은 값 | 다시 켰을 때 |
    | --- | --- | --- |
    | 쓴 횟수 → 날짜 (채택) | 쓴 횟수 1, 날짜 12/8 | 오늘 > 12/8이라 남은 횟수 3. 젬은 못 받았고 예정 결과는 남아 있어, 다음에 같은 칸을 돌린다. 돌리지 않은 것과 같다 |
    | 날짜 → 쓴 횟수 | 쓴 횟수 3, 날짜 12/9 | 오늘 = 12/9이고 쓴 횟수 3이라 **남은 횟수 0**. 오늘 한 번도 못 받았는데 다 쓴 것이 된다 |

    같은 날 두 번째 회차(쓴 횟수 1 → 2, 날짜 그대로)는 날짜 값이 같아서 어느 순서든 어긋나지 않는다.
- **장점**:
  - 기존 저장소와 모양이 같아 읽기 쉽고, 저장소에 규칙이 없다.
  - 손상 값은 매니저가 기본값과 범위 안으로 맞춰 게임이 멈추지 않는다.
  - 저장 단계가 하나씩 디스크에 남아 스펙의 엣지 케이스(어느 단계에서 꺼지면 어떻게 되는가)가 그대로 성립한다.
- **단점**:
  - 세 값이 한 번에(원자적으로) 저장되지 않아, 안전이 **저장 순서**에 기댄다. 누군가 `RecordSpin()`의 두 줄 순서를 바꾸면 위 표의 사고가 생긴다. 코드 주석으로 이유를 밝히고, Play 확인 항목에 넣는다(매니저 안이라 EditMode 테스트로는 덮지 못한다).
  - 돌리기 한 번에 `PlayerPrefs.Save()`가 3~4번(예정 결과 저장, 횟수, 날짜, 예정 결과 삭제) 불린다. 하루 3회라 비용은 작다.
  - 키가 셋으로 나뉘어 있어, 나중에 키 이름이나 형식을 바꾸면 옛 키를 옮기는 코드가 필요하다.
- **다른 안**:
  - 세 값을 JSON 한 덩어리로 저장: 원자적으로 쓸 수 있지만 기존 저장소와 모양이 다르고, 순서 있는 저장(ADR-005)을 한 번의 쓰기로 바꿔 버려 고르지 않았다.
  - 예정 결과 "없음"을 `-1`로 저장: 키를 지우지 않아도 되지만, 손상 값과 "없음"이 같은 모양이 되어 고르지 않았다.

## ADR-005: 완료는 UseCase가 "기록 저장 → 젬 지급 → 예정 결과 지우기" 순서로 처리한다

- **상황**: 완료에는 룰렛과 재화 두 매니저가 함께하고, 매니저끼리는 서로 참조하지 않는다. 같은 회차가 두 번 지급되면 안 되고, 중간에 앱이 꺼지는 경우의 결과가 스펙에 정해져 있다.
- **결정**: `CompleteRouletteSpinUseCase`를 둔다.
  - `CanExecute()`: `RouletteManager.IsSpinning`이고 예정 결과가 있으면 true.
  - `Execute()`: 다시 확인한 뒤 ① 예정 결과 칸의 젬 개수를 `RouletteSettingsSO`에서 읽고 ② `RouletteManager.RecordSpin()`으로 기록을 저장하고 ③ `CurrencyManager.Add(new Currency(CurrencyType.Gem, 개수))`로 지급하고 ④ `RouletteManager.ClearPending()`으로 예정 결과를 지운다.
  - 반환형은 `int`로, 지급한 젬 개수를 돌려줘 UI가 결과 문구에 쓴다. 실행하지 못하면 0을 돌려준다(젬 개수는 1 이상이라 0과 겹치지 않는다).
- **이유**:
  - outgame.md는 여러 매니저가 함께하는 일을 UseCase가 맡고, 매니저끼리는 참조하지 않게 한다. 출석의 `ClaimAttendanceUseCase`가 같은 일을 같은 모양으로 한다.
  - 스펙이 정한 순서("기록 저장 → 지급 → 예정 결과 지우기")를 한 메서드 안에 차례대로 적으면 순서가 코드에 그대로 드러난다.
  - `CanExecute`를 두면 같은 회차의 두 번째 완료 호출이 지급 전에 막힌다.
- **장점**:
  - 중복 지급이 막힌다. 기록을 먼저 저장하므로 젬만 받고 횟수가 안 줄어드는 경우가 없다.
  - ③과 ④ 사이에 꺼지면 다음 돌리기가 같은 칸으로 나와, 이득도 손해도 없다(스펙 엣지 케이스).
  - 반환값 하나로 UI가 결과 문구를 쓸 수 있어 UI가 SO를 다시 읽지 않아도 된다.
- **단점**:
  - ②와 ③ 사이에 꺼지면 횟수만 줄고 젬을 잃는다. 출석과 같은 기준으로 감수한다.
  - UseCase가 정적 싱글톤 매니저(`Instance`)를 부르므로 EditMode 테스트로 덮지 못한다. 순서는 코드 리뷰와 Play로 확인한다.
  - 반환값이 "개수 또는 0"이라, 0의 뜻(실행 안 됨)을 주석으로 밝혀 두어야 한다.
- **다른 안**:
  - 지급 → 기록 저장: 사이에 꺼지면 횟수가 줄지 않은 채 젬만 남아 다시 돌릴 수 있어 고르지 않았다.
  - 예정 결과를 기록 저장과 함께 먼저 지운다: 지운 뒤 지급 전에 꺼지면 다음에 새 칸을 뽑게 된다. 스펙의 "지급을 마친 뒤에만 지운다"에 어긋나 고르지 않았다.
  - `RouletteManager`가 `CurrencyManager`를 직접 부른다: 단계는 줄지만 매니저끼리 참조하지 않는다는 규칙을 어겨 고르지 않았다.

## ADR-006: 기획 값은 `RouletteSettingsSO` 하나에 두고, `Validate()`로 실행 중 예외를, `OnValidate()`로 에디터 경고를 낸다

- **상황**: 스펙은 칸별 젬 개수 6개, 하루 무료 횟수, 회전 시간을 `Assets/07_Data/RouletteSettings.asset`에 두고, 잘못된 값은 에디터에서 경고하고 실행 중에는 매니저 시작 때 예외를 던지게 했다.
- **결정**: `4.Domain/RouletteSettingsSO`(`[CreateAssetMenu]`, 에셋 이름 `RouletteSettings`)를 둔다.
  - 필드: `[SerializeField] private int[] _gemAmounts`(기본 1, 2, 3, 5, 10, 30), `_dailyFreeCount`(3), `_spinDuration`(3). 읽기 프로퍼티 `GemAmounts`(`IReadOnlyList<int>`), `DailyFreeCount`, `SpinDuration`.
  - `public const int SlotCount = 6`. 엔티티와 UI가 함께 쓴다.
  - 검사 본문은 `private string FindError()` **한 메서드**에만 둔다. 칸이 6개가 아니거나, 젬 개수가 1보다 작은 칸이 있거나, 하루 무료 횟수가 1보다 작으면 이유 문장(에셋 이름과 어긴 칸 번호 포함)을, 모두 맞으면 `null`을 돌려준다.
  - `Validate()`: `FindError()`가 문장을 돌려주면 그 문장으로 `InvalidOperationException`을 던진다.
  - `OnValidate()`(에디터 전용): `FindError()`가 문장을 돌려주면 그 문장으로 `Debug.LogWarning`을 남긴다. 예외는 던지지 않는다.
  - `RouletteManager.Awake`가 SO 연결을 확인하고 `Validate()`를 부른 뒤 엔티티를 만든다.
  - 젬 개수는 `int`로 두고, 지급 때 `Currency`의 `double`로 바꾼다.
- **이유**:
  - 출석의 `AttendanceRewardTableSO.Validate()`를 매니저 `Awake`에서 부르는 방식이 이미 있다. 같은 자리에서 같은 방식으로 검사하면 잘못된 설정이 게임 시작 순간에 드러난다.
  - 값이 셋뿐이고 모두 룰렛 하나의 규칙이라 SO 하나로 충분하다. 이름은 보상 표만이 아니라 규칙 값도 담으므로 피버(`FeverSettingsSO`)를 따른다.
  - 예외(실행 중)와 경고(편집 중)를 나누면, 기획자가 인스펙터에서 값을 고치는 도중에는 방해받지 않고, 잘못된 채로 실행하면 확실히 멈춘다.
  - 두 곳이 같은 규칙을 써야 하므로, 검사는 `FindError()` 하나에 두고 두 곳은 "알리는 방법"만 다르게 한다. 검사 조건이 늘어도 한 곳만 고친다.
  - 젬은 정수뿐이라 `int`가 인스펙터에서 소수 입력을 막는다.
- **장점**:
  - 기획 값을 코드 수정 없이 에셋에서 바꾼다.
  - 잘못된 값이 조용히 넘어가지 않는다. 편집 때 경고, 실행 때 예외로 두 번 알린다.
  - `RouletteSettingsTests`로 기본 값이 스펙 표와 같은지, 세 가지 예외가 나는지 확인한다.
- **단점**:
  - 칸 수가 프리팹에 맞춰 6으로 고정이라, SO만 고쳐서는 칸을 늘리거나 줄일 수 없다(프리팹과 상수를 같이 고쳐야 한다).
  - 회전 시간 검사는 스펙에 없어 넣지 않는다. 0이나 음수를 넣으면 휠이 바로 멈춘다(지급은 정상). 필요하면 스펙을 먼저 고친 뒤 `Validate()`에 더한다.
  - `FindError()`는 private이라 테스트는 `Validate()`의 예외로만 검사 결과를 확인한다. `OnValidate()`의 경고는 에디터에서 눈으로 확인한다.
  - `int`와 `double`이 섞여 지급 때 변환이 한 번 들어간다.
- **다른 안**:
  - 출석처럼 보상 표 SO(`RouletteRewardTableSO`)와 규칙 값을 나눈다: 표가 여러 개가 되면 편하지만 지금은 값 셋뿐이라 고르지 않았다.
  - 검사를 `Roulette` 생성자에서 한다(피버 방식): 엔티티는 하루 횟수만 받고 젬 개수는 모르므로 검사가 둘로 나뉘어 고르지 않았다.
  - 젬 개수를 `double`로 둔다: `Currency`와 형이 같지만 소수 입력 실수를 막지 못해 고르지 않았다.

## ADR-007: 휠은 DOTween으로 돌리고, 멈출 각도는 UI의 순수 함수 `RouletteWheelAngle`이 계산한다

- **상황**: 스펙은 휠이 회전 시간 동안 여러 바퀴 돌다가 천천히 느려져 N번 칸이 `Pin` 아래에서 멈추고, 최종 Z 회전이 `−30° − 60° × N`(mod 360)이며, 다음 돌리기는 지금 각도에서 이어서 돈다고 정했다. CLAUDE.md는 UI가 `Update`에서 매 프레임 갱신하지 않게 한다. 프로젝트에는 DOTween(`Plugins/Demigiant`)이 있고 `DamageFloater`, `Capybara`가 쓴다.
- **결정**:
  - `UI/Roulette/RouletteWheelAngle`(static class)에 두 함수를 둔다.
    - `float GetStopAngle(int slot)`: `−30 − 60 × slot`을 `[0, 360)`으로 맞춰 돌려준다. 0~5 밖은 `ArgumentOutOfRangeException`.
    - `float GetSpinEndAngle(float currentZ, int slot, int turns)`: 시계 방향(각도가 줄어드는 쪽)으로 최소 `turns`바퀴 돈 뒤 `GetStopAngle(slot)`과 같은 방향에 닿는, `currentZ`보다 작은 각도를 돌려준다.
  - `UI_RoulettePopup`은 `TryStartSpin`이 true면 `Wheel`에 `DORotate(new Vector3(0, 0, end), SpinDuration, RotateMode.FastBeyond360).SetEase(Ease.OutCubic)`을 걸고, `OnComplete`에서 ADR-005의 UseCase를 부른다. 바퀴 수는 UI 상수 `SpinTurns = 5`다.
  - 팝업이 파괴되면(`OnDestroy`) 트윈을 `Kill`한다.
- **이유**:
  - "여러 바퀴 돌다가 느려지며 정해진 각도에서 멈춤"은 시작 각도·끝 각도·시간·감속 곡선 네 가지로 표현되는데, DOTween의 `DORotate` + `Ease` 한 줄이 정확히 이것이다.
  - DOTween은 이미 프로젝트에 있고 다른 연출이 쓰고 있어 새 의존성이 아니다. UI `Update`를 쓰지 않아도 된다.
  - 각도 계산은 프리팹 배치(0번 칸이 120°, `Pin`이 위)에서 나온 값이라 화면 쪽 지식이다. 도메인이 아니라 UI에 두되, 순수 함수로 떼어 테스트할 수 있게 한다.
- **장점**:
  - `RouletteWheelAngleTests`가 6칸 멈춤 각도와 "이어서 돌기"를 EditMode로 확인한다. 화면을 보지 않아도 "결과 칸과 멈춘 칸이 다르다"는 버그를 잡는다.
  - 회전 끝(`OnComplete`)이 곧 완료 시점이라 "멈출 때 지급"이 코드에 그대로 드러난다.
  - 앱이 백그라운드로 가면 Unity가 멈추므로 트윈도 멈췄다가 복귀하면 이어진다. 스펙 엣지 케이스를 따로 처리하지 않아도 된다.
- **단점**:
  - 룰렛 UI가 DOTween에 묶인다. DOTween을 빼면 회전 코드를 다시 써야 한다.
  - 감속 모양과 실제로 `Pin` 아래에 서는지는 Play로만 확인한다.
  - 프리팹에서 칸 배치를 바꾸면 `GetStopAngle`의 `−30`과 `60`을 같이 고쳐야 한다. 코드만 봐서는 이 연결이 보이지 않으므로 주석으로 밝혀 둔다.
  - `Time.timeScale`을 바꾸는 곳이 생기면 회전 시간도 같이 바뀐다(지금은 바꾸는 곳이 없다).
- **다른 안**:
  - `Update`에서 각도를 직접 계산한다: 외부 라이브러리가 필요 없지만 UI `Update` 금지 규칙에 어긋나고 감속 곡선을 직접 써야 해서 고르지 않았다.
  - Animator 클립으로 돌린다: 칸마다 멈추는 각도가 달라 클립 6개나 런타임 커브 조작이 필요하고, `04_Animation`은 요청 없이 고치지 않는 규칙이 있어 고르지 않았다.
  - 각도 계산을 도메인에 둔다: 테스트는 같지만 도메인이 프리팹 배치를 알게 되어 고르지 않았다.

## ADR-008: UI는 `OnRouletteChanged` 하나를 구독하고, "도는 중"은 매니저의 `IsSpinning`만 읽는다

- **상황**: 팝업은 네 가지 상태(열었고 1회 이상, 0회, 도는 중, 멈춤 직후)로 텍스트와 버튼을 바꾸고, 버튼의 `RedDot`은 남은 횟수 1 이상일 때만 켠다. 출석은 매니저 이벤트 하나(`OnAttendanceChanged`)를 팝업과 버튼이 구독해 `Refresh`로 모두 다시 그린다.
- **결정**:
  - `RouletteManager`는 `event Action OnRouletteChanged` 하나만 낸다. 시작(`TryStartSpin` 성공), 완료(`ClearPending`) 뒤, 날짜가 바뀌었을 때 낸다.
  - `UI_RouletteButton`: 누르면 `UI_RoulettePopup.Open()`. `Start`에서 구독하고 `OnDestroy`에서 해제하며, `RedDot`을 `CanSpin(today)`로 켜고 끈다. 팝업을 자동으로 열지 않는다.
  - `UI_RoulettePopup`:
    - `Open()`은 `CheckDateChanged()` → 칸 숫자(`Amount0~5`, `NumberExtension`) → `Refresh()` → 켜기 순서다. `Close()`는 끈다.
    - 팝업은 "도는 중"을 따로 들지 않는다. `Refresh`는 `RouletteManager.Instance.IsSpinning`을 읽어, true면 `RemainingText`를 그대로 두고 `MessageText`를 `돌리는 중...`으로 바꾸며 `SpinButton`·`CloseButton`을 막는다.
    - 팝업이 드는 상태는 표시용 `_lastGemAmount`(방금 받은 젬 개수, 없으면 0) 하나뿐이다. 회전 끝에 UseCase가 돌려준 개수를 여기에 넣고 `Refresh`를 부른다. `Open()`은 0으로 되돌린다.
    - `MessageText`는 `Refresh` 한 곳에서 정한다: 도는 중이면 `돌리는 중...` → 아니고 `_lastGemAmount > 0`이면 `젬 N개를 받았어요!` → 아니면 남은 횟수로 상태 문구.
    - 문구는 `spec-fixed.md` "화면 흐름" 절의 문자열을 `const`로 둔다. 분모는 `DailyFreeCount`를 읽는다.
  - 프리팹 자식은 인스펙터로 하나씩 연결한다. `GemIcon0~5`는 건드리지 않는다.
- **이유**:
  - CLAUDE.md는 매니저가 UI를 모르고 이벤트로만 알리며, UI는 구독해서 스스로 갱신하게 한다. 출석 UI(`UI_AttendancePopup`, `UI_AttendanceButton`)가 이벤트 하나 + `Refresh`로 이미 그렇게 한다.
  - "도는 중"은 규칙(시작 막기, ADR-003)과 화면(버튼 막기, 문구) 모두에 쓰인다. 같은 사실을 두 곳에 두면 시작과 완료 때 둘을 함께 바꿔야 하고 하나라도 빠지면 어긋난다. 매니저 한 곳에 두고 UI는 읽기만 하면 책임이 한곳에 모인다.
  - UI가 매니저 값을 읽어 그리려면 그 값이 바뀔 때 알림이 와야 하므로, 시작 때도 이벤트를 낸다.
  - "방금 받은 젬 개수"는 규칙에 쓰이지 않는 화면 표시라 팝업이 든다. 다른 곳에 같은 값이 없어 중복이 아니다.
  - `MessageText`를 정하는 곳을 `Refresh` 하나로 두면, 이벤트가 어떤 순서로 와도 마지막 `Refresh`의 결과가 곧 화면이다.
- **장점**:
  - 출석 UI와 같은 모양이라 읽기 쉽다.
  - `Refresh`는 몇 번 불려도 같은 결과라, 날짜 변경·완료 어느 쪽에서 불려도 화면이 맞는다. 자정 뒤에 멈추면 오늘 날짜로 다시 그려 `남은 횟수: 3/3`이 된다.
  - 이벤트가 하나라 구독·해제할 곳이 적어 해제를 빠뜨릴 위험이 작다.
- **단점**:
  - `MessageText`가 세 갈래(도는 중 / 결과 / 상태)로 정해져 출석 팝업보다 분기가 많다.
  - 시작 때도 이벤트가 나므로, 보이는 값이 바뀌지 않는 `UI_RouletteButton`(`RedDot`)도 한 번 더 다시 그린다. 하루 3회라 비용은 작다.
  - 이벤트가 하나라 무엇이 바뀌었든 화면 전체를 다시 그린다.
  - 팝업이 매니저의 실행 중 상태(`IsSpinning`)에 기대므로, ADR-003의 "완료가 안 불리면 `IsSpinning`이 남는다"가 화면에도 그대로 드러난다(`돌리는 중...`에 머묾).
  - 결과 문구와 버튼 막힘은 EditMode 테스트로 덮지 않고 Play로 확인한다(텍스트 네 상태, 도는 중 버튼 막힘, `RedDot` 꺼짐).
- **다른 안**:
  - 팝업이 `_isSpinning`을 따로 든다(이전 안): 시작 때 이벤트를 내지 않아도 되지만, "도는 중"이 매니저와 팝업 두 곳에 생겨 함께 바꾸지 않으면 어긋나 고르지 않았다.
  - 시작·완료·날짜 변경 이벤트를 따로 둔다: UI 분기가 명확해지지만 출석과 모양이 달라지고, 하나를 놓치면 화면이 어긋나 고르지 않았다.
  - "방금 받은 젬 개수"도 매니저가 든다: UI 상태가 0개가 되지만, 규칙에 쓰이지 않는 화면 표시를 매니저가 들게 되어 고르지 않았다.

---

## 테스트 범위

| 테스트 | 대상 | 확인하는 것 |
| --- | --- | --- |
| `RouletteTests` | `Roulette` | 생성자 범위 검사, 남은 횟수(돌린 적 없음·같은 날·하루 뒤·하루 앞·하루 횟수보다 많이 씀), `ReserveSlot`(난수 경계 0.0·0.999…·범위 밖, 예정 결과 우선·유지), `RecordSpin`(첫 기록·같은 날·자정 넘겨 멈춤·예정 결과 없음), `ClearPending` |
| `RouletteSettingsTests` | `RouletteSettingsSO` | 기본 값이 스펙 표와 같음, 칸 수·젬 개수·하루 횟수 예외 |
| `RouletteWheelAngleTests` | `RouletteWheelAngle` | 6칸 멈춤 각도, 범위 밖 칸, 이어서 돌 때 최소 바퀴 수와 최종 방향 |
| `DateChangeDetectorTests` | `DateChangeDetector` | 같은 날은 false, 다음 날은 true, 시계를 뒤로 돌려도 true, 한 번 true를 돌려준 뒤 같은 날은 false |

매니저·UseCase·UI의 연결(저장 순서, 도는 중 앱 종료, 팝업 상태, `RedDot`, 버튼 위치)은 Play로 확인한다. 출석을 `Core/Time`으로 바꾼 뒤에는 기존 출석 EditMode 테스트와 출석 Play 확인(창 열기·앱 복귀·수령 때 날짜 확인)을 다시 한다.
