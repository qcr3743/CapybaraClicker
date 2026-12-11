# 이슈 2. 받기 실패와 잘못된 표 막기

> 근거 문서: [issues.md](issues.md#이슈-2-받기-실패와-잘못된-표-막기), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다. 이슈 1의 시그니처는 [issue-1.md](issue-1.md)를 따른다.

이번 이슈는 새 타입·새 공개 멤버를 만들지 않는다. 이슈 1에서 "이슈 2"로 미룬 실패하는 경우를 정하고, 그 동작을 채운다. 형식 오류는 Repository(파서)가 CsvHelper 기본 동작대로, 규칙 위반은 Domain(`AttendanceRewardTable` 생성자)이 예외로 막고, 매니저가 한 곳에서 잡는다(ADR-002, ADR-005).

## 시그니처

### AttendanceRewardCsvParser

- 파일: `Assets/01_Script/Outgame/Attendance/5.Repository/AttendanceRewardCsvParser.cs` (기존 파일에 더함)
- 테스트: EditMode
- 선언은 바뀌지 않는다. 형식 오류는 CsvHelper 34.1.0 기본 동작이 던지는 예외를 그대로 내보낸다(ADR-002 "CsvHelper 기본 동작대로 예외"). 다른 예외로 감싸지 않는다.
- CsvHelper 문서(`CsvHelper.xml`) 기준 기본 동작:
  - 헤더에 `[CsvRecord]` 멤버의 칸이 없으면 `GetRecords`가 `KeyNotFoundException`을 던진다(`CsvColumnAttribute.Optional` 기본값은 필수).
  - 칸이 모자란 줄은 빈 칸으로 읽히고(`MissingField` 기본값 `ReturnEmpty`), 숫자 멤버의 빈 칸은 `FormatException`이다(`CsvDefaultAttribute` 설명). 읽을 수 없는 줄은 `GetRecords`가 `CsvFormatException`으로 감싸 던진다(원인은 `InnerException`).
  - 숫자가 아닌 `day`·`amount`, 모르는 재화 이름도 `CsvFormatException`이다.
  - 재화 종류(enum)는 이름 다음에 `Enum.TryParse`로 숫자(`0`, `1`)도 읽는다. 그래서 `type`이 숫자이면 지금은 예외가 나지 않는다. 이번 이슈에서 숫자를 막고, 다른 변환 실패와 같게 `CsvFormatException`이 나게 한다(방법은 Green이 정한다. 예: `[CsvValidate]`나 `[CsvConverter]`. 둘 다 `CsvFormatException`으로 감싸진다).
  - `Count`는 enum에 있는 이름이라 파서는 읽는다. `Count`는 Domain이 막는다(issues.md 이슈 2 설명, ADR-002).

```csharp
public static class AttendanceRewardCsvParser
{
    // CSV 글을 줄 그릇 목록으로 읽는다. 순서는 CSV 줄 순서 그대로다
    public static IReadOnlyList<AttendanceRewardRow> Parse(string csv);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Parse` | `csv`가 null | `ArgumentNullException` (`csv`) — 이슈 1 |
| `Parse` | 헤더에 `day`·`type`·`amount` 중 칸이 없음 | `KeyNotFoundException` (CsvHelper 기본) |
| `Parse` | 어떤 줄에 칸이 모자람 | `CsvFormatException` (CsvHelper 기본) |
| `Parse` | `day`·`amount`가 숫자가 아님, 빈 값 | `CsvFormatException` (CsvHelper 기본) |
| `Parse` | `type`이 모르는 이름 | `CsvFormatException` (CsvHelper 기본) |
| `Parse` | `type`이 숫자 | `CsvFormatException` (이번 이슈에서 막는다) |

### AttendanceRewardRow

- 파일: `Assets/01_Script/Outgame/Attendance/5.Repository/AttendanceRewardRow.cs` (기존 파일. `type` 숫자를 막는 데 필요하면 Green이 특성이나 private 검사 메서드를 더할 수 있다)
- 테스트: `AttendanceRewardCsvParser` 시나리오에서 읽기만 한다
- 공개 프로퍼티(`Day`, `Type`, `Amount`)는 바뀌지 않는다.

### AttendanceRewardTable

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTable.cs` (기존 파일에 더함)
- 테스트: EditMode
- 선언은 바뀌지 않는다. 생성자에서 규칙을 검사한다. `Upgrade` 생성자처럼 받은 값의 내용이 잘못되면 `ArgumentException`(`rewards`)을 던지고, 메시지에 무엇이 잘못됐는지 적는다. 검사 순서는 null → 줄 수 → day → 일차마다 양·재화 종류다. 줄 수가 틀리면 메시지에 지금 줄 수를 `{n}줄`로 적고(SO의 `(지금 {n}줄)`과 같은 모양), 양·재화 종류가 틀리면 그 보상의 `Day`로 `{day}일차`를 적는다(spec-fixed.md 「보상표 규칙」).

```csharp
public class AttendanceRewardTable
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    // 보상 목록을 검사하고 day로 정렬해 담는다
    public AttendanceRewardTable(IReadOnlyList<AttendanceReward> rewards);

    // day 1부터 7까지 차례대로 담긴 보상
    public IReadOnlyList<AttendanceReward> Rewards { get; }
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | `rewards`가 null | `ArgumentNullException` (`rewards`) — 이슈 1 |
| 생성자 | 줄 수가 `DayCount`(7)가 아님 | `ArgumentException` (`rewards`). 메시지에 지금 줄 수 `{n}줄` |
| 생성자 | day가 1~7 밖, 같은 day 두 번, 빠진 day | `ArgumentException` (`rewards`). 메시지에 어느 day가 왜 잘못됐는지 |
| 생성자 | 양이 0 이하·NaN·무한대 | `ArgumentException` (`rewards`). 메시지에 `{day}일차` |
| 생성자 | 재화 종류가 `Gold`·`Gem` 밖(`CurrencyType.Count`, 음수) | `ArgumentException` (`rewards`). 메시지에 `{day}일차` |
| `Rewards` | 없음 | — |

### ServerAttendanceRewardRepository

- 파일: `Assets/01_Script/Outgame/Attendance/5.Repository/ServerAttendanceRewardRepository.cs` (기존 파일. 선언은 바뀌지 않는다)
- 테스트: `LoadAsync`는 서버가 필요해 Play로 확인
- 지금 코드가 이미 200이 아닌 응답·네트워크 오류·시간 초과(`request.timeout` 10초)에서 `InvalidOperationException`(주소, 응답 코드, 오류 포함)을 던지고, 파서 예외는 그대로 내보낸다. 이번 이슈에서는 이 동작을 Play로 확인한다.

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `LoadAsync` | 200이 아닌 응답, 네트워크 오류, 10초 초과 | `InvalidOperationException` (메시지에 주소, 응답 코드, 오류) |
| `LoadAsync` | CSV 형식 오류 | 파서 예외 그대로 (`KeyNotFoundException`, `CsvFormatException`) |
| `LoadAsync` | 받는 중 `cancellationToken` 취소 | `OperationCanceledException` — 이슈 1 |

### AttendanceManager

- 파일: `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (기존 파일에 더함)
- 테스트: Play로 확인
- 공개 멤버는 바뀌지 않는다. `LoadRewardsAsync`가 받기와 `AttendanceRewardTable` 만들기를 함께 감싸, 취소는 조용히 버리고 그 밖의 모든 예외는 `Debug.LogError`로 원인을 남긴다. 실패하면 `IsRewardsLoaded`는 false, `OnRewardsLoaded`는 부르지 않으며 다시 받지 않는다. `OnApplicationPause(false)`는 지금처럼 날짜만 다시 확인한다.

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 저장소에서 받기 → AttendanceRewardTable 만들기 → IsRewardsLoaded = true → OnRewardsLoaded.
    // 취소(OperationCanceledException)면 결과를 버리고, 그 밖의 예외면 Debug.LogError로 원인을 남기고 끝낸다
    private async Awaitable LoadRewardsAsync();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `LoadRewardsAsync` | 받는 중 매니저가 사라짐(취소) | 오류를 남기지 않고 아무것도 하지 않는다 — 이슈 1 |
| `LoadRewardsAsync` | 받기 실패, 형식 오류, 규칙 위반 | `Debug.LogError`(예외 메시지 포함). `IsRewardsLoaded` false 유지, `OnRewardsLoaded` 부르지 않음, 다시 받지 않음 |

### UI_AttendanceButton, ClaimAttendanceUseCase

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs`, `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` (바뀌지 않음)
- 테스트: Play로 확인
- 이슈 1의 동작 그대로다. 받기 전 상태(버튼 비활성화, `RedDot` 꺼짐, 자동 열기 없음, `CanExecute` false)가 계속될 뿐이다.

## 테스트 시나리오

- 테스트 파일:
  - `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardCsvParserTests.cs` — `AttendanceRewardCsvParser` (기존 파일에 더함)
  - `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTests.cs` — `AttendanceRewardTable` (기존 파일에 더함)
- 7개 보상은 따로 적지 않으면 day 1~7이 한 번씩이고 양이 모두 0보다 크며 재화 종류가 Gold·Gem인 올바른 보상에서 말한 곳만 바꾼 것이다. CSV는 따로 적지 않으면 spec-fixed.md 「CSV 형식」의 CSV 글에서 말한 곳만 바꾼 것이다.

### AttendanceRewardCsvParser.Parse

- [x] [예외] AttendanceRewardCsvParser.Parse — 헤더가 `day,type`이라 `amount` 칸이 없으면 KeyNotFoundException을 던진다 (이미 동작)
- [x] [예외] AttendanceRewardCsvParser.Parse — 4번째 줄이 `4,Gem`처럼 칸이 모자라면 CsvFormatException을 던진다 (이미 동작)
- [x] [예외] AttendanceRewardCsvParser.Parse — 3번째 줄의 `amount`가 `abc`면 CsvFormatException을 던진다 (이미 동작)
- [x] [예외] AttendanceRewardCsvParser.Parse — 3번째 줄의 `amount`가 빈 값(`3,Gold,`)이면 CsvFormatException을 던진다 (이미 동작)
- [x] [예외] AttendanceRewardCsvParser.Parse — 3번째 줄의 `day`가 `x`면 CsvFormatException을 던진다 (이미 동작)
- [x] [예외] AttendanceRewardCsvParser.Parse — 3번째 줄의 `type`이 `1`이면 CsvFormatException을 던진다
- [x] [예외] AttendanceRewardCsvParser.Parse — 3번째 줄의 `type`이 `Diamond`면 CsvFormatException을 던진다 (이미 동작)
- [x] [경계] AttendanceRewardCsvParser.Parse — 3번째 줄의 `type`이 `0`이면 CsvFormatException을 던진다

### AttendanceRewardTable 생성자

- [x] [예외] AttendanceRewardTable 생성자 — day 1~6인 6개 보상이면 ArgumentException을 던진다
- [x] [예외] AttendanceRewardTable 생성자 — day 1~6인 6개 보상이면 예외 메시지에 `6줄`이 들어 있다
- [x] [예외] AttendanceRewardTable 생성자 — day 1~7에 day 1을 하나 더한 8개 보상이면 ArgumentException을 던진다
- [x] [예외] AttendanceRewardTable 생성자 — day 1~7에 day 1을 하나 더한 8개 보상이면 예외 메시지에 `8줄`이 들어 있다
- [x] [경계] AttendanceRewardTable 생성자 — 빈 목록이면 ArgumentException을 던진다
- [x] [예외] AttendanceRewardTable 생성자 — day가 1,2,3,3,4,5,6으로 day 3이 두 번이고 day 7이 없는 7개 보상이면 ArgumentException을 던진다
- [x] [경계] AttendanceRewardTable 생성자 — day가 0,1,2,3,4,5,6인 7개 보상이면 ArgumentException을 던진다
- [x] [경계] AttendanceRewardTable 생성자 — day가 2,3,4,5,6,7,8인 7개 보상이면 ArgumentException을 던진다
- [x] [경계] AttendanceRewardTable 생성자 — 3일차 양이 0인 7개 보상이면 ArgumentException을 던진다
- [x] [경계] AttendanceRewardTable 생성자 — 3일차 양이 0인 7개 보상이면 예외 메시지에 `3일차`가 들어 있다
- [x] [예외] AttendanceRewardTable 생성자 — 3일차 양이 -10인 7개 보상이면 ArgumentException을 던진다
- [x] [예외] AttendanceRewardTable 생성자 — 3일차 양이 -10인 7개 보상이면 예외 메시지에 `3일차`가 들어 있다
- [x] [예외] AttendanceRewardTable 생성자 — 3일차 양이 NaN인 7개 보상이면 ArgumentException을 던진다
- [x] [예외] AttendanceRewardTable 생성자 — 3일차 양이 NaN인 7개 보상이면 예외 메시지에 `3일차`가 들어 있다
- [x] [예외] AttendanceRewardTable 생성자 — 3일차 양이 양의 무한대인 7개 보상이면 ArgumentException을 던진다
- [x] [예외] AttendanceRewardTable 생성자 — 3일차 양이 양의 무한대인 7개 보상이면 예외 메시지에 `3일차`가 들어 있다
- [x] [경계] AttendanceRewardTable 생성자 — 3일차 양이 0.001인 7개 보상이면 예외를 던지지 않는다 (이미 동작)
- [x] [예외] AttendanceRewardTable 생성자 — 2일차 재화 종류가 `CurrencyType.Count`인 7개 보상이면 ArgumentException을 던진다
- [x] [경계] AttendanceRewardTable 생성자 — 2일차 재화 종류가 `(CurrencyType)(-1)`인 7개 보상이면 ArgumentException을 던진다

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given 헤더에 `amount` 칸이 없는 CSV / When 파싱하면 / Then 예외가 난다. | `[예외] AttendanceRewardCsvParser.Parse — 헤더가 day,type이라 amount 칸이 없으면 …` |
| Given 어떤 줄이 `4,Gem`처럼 칸이 모자란 CSV / When 파싱하면 / Then 예외가 난다. | `[예외] AttendanceRewardCsvParser.Parse — 4번째 줄이 4,Gem처럼 칸이 모자라면 …` |
| Given `amount`가 `abc` 또는 빈 값인 줄 / When 파싱하면 / Then 예외가 난다. | `[예외] … amount가 abc면 …`, `[예외] … amount가 빈 값(3,Gold,)이면 …` |
| Given `day`가 `x`인 줄 / When 파싱하면 / Then 예외가 난다. | `[예외] … day가 x면 …` |
| Given `type`이 `1`, `Diamond`인 줄 / When 파싱하면 / Then 예외가 난다. | `[예외] … type이 1이면 …`, `[예외] … type이 Diamond면 …` |
| Given 6개 또는 8개 보상 / When 보상표를 만들면 / Then 예외가 나고 메시지에 지금 줄 수가 들어 있다. | `[예외] AttendanceRewardTable 생성자 — day 1~6인 6개 보상이면 ArgumentException …`, `… 6줄이 들어 있다`, `… 8개 보상이면 ArgumentException …`, `… 8줄이 들어 있다` |
| Given day 3이 두 번이고 day 7이 없는 7개 보상 / When 보상표를 만들면 / Then 예외가 난다. | `[예외] AttendanceRewardTable 생성자 — day가 1,2,3,3,4,5,6으로 …` |
| Given day 0 또는 day 8이 있는 7개 보상 / When 보상표를 만들면 / Then 예외가 난다. | `[경계] … day가 0,1,2,3,4,5,6인 …`, `[경계] … day가 2,3,4,5,6,7,8인 …` |
| Given 3일차 양이 0, -10, NaN, 무한대인 7개 보상 / When 보상표를 만들면 / Then 예외가 나고 메시지에 3일차가 들어 있다. | `[경계] … 3일차 양이 0인 … ArgumentException`, `… 0인 … 3일차가 들어 있다`, `[예외] … -10인 …` 2개, `[예외] … NaN인 …` 2개, `[예외] … 양의 무한대인 …` 2개 |
| Given 2일차 재화 종류가 `CurrencyType.Count`인 7개 보상 / When 보상표를 만들면 / Then 예외가 난다. | `[예외] AttendanceRewardTable 생성자 — 2일차 재화 종류가 CurrencyType.Count인 …` |
| 완료 조건 밖 | `[경계] AttendanceRewardCsvParser.Parse — type이 0이면 …` (spec-fixed.md 「CSV 형식」의 "숫자(`0`, `1`)는 오류") |
| 완료 조건 밖 | `[경계] AttendanceRewardTable 생성자 — 빈 목록이면 …` (줄 수 규칙의 0 끝) |
| 완료 조건 밖 | `[경계] AttendanceRewardTable 생성자 — 3일차 양이 0.001인 … 예외를 던지지 않는다` (양 규칙의 0 바로 안쪽) |
| 완료 조건 밖 | `[경계] AttendanceRewardTable 생성자 — 2일차 재화 종류가 (CurrencyType)(-1)인 …` (재화 종류 규칙의 아래 끝) |

## Play로 확인

- [x] Given 서버를 끈 상태 / When 로그인해 GameScene에 들어가면 / Then Console에 받기 실패 오류가 남고, `AttendanceButton`을 누를 수 없으며 `RedDot`이 꺼져 있고 출석 창이 자동으로 열리지 않는다.
- [x] Given `AttendanceManager`의 보상표 주소를 없는 경로(예: `/tables/none`)로 바꾼 상태 / When GameScene에 들어가면 / Then 위와 같고, 오류에 응답 코드(404)가 들어 있다.
- [ ] Given 서버를 끈 채 들어와 오늘 받을 수 있는 계정 / When 앱을 내렸다가 다시 올리면 / Then 다시 받지 않고 버튼은 비활성화, `RedDot`은 꺼진 채다.
- [x] Given 서버를 끈 채 들어온 상태 / When 다른 기능(카피바라 클릭, 업그레이드, 피버, 룰렛)을 쓰면 / Then 출석 외 기능은 그대로 동작한다.
- [x] Given 서버가 잘못된 CSV를 돌려주게 할 수 있는 경우 / When GameScene에 들어가면 / Then Console에 몇 일차가 왜 잘못됐는지 남고 버튼은 비활성화된 채다. (서버 표를 바꿀 수 없으면 EditMode 테스트로 갈음한다)

## 자율 루프 STOP

- 단계: 완료 조건 검증
- 이유: 「Play로 확인」 5개 중 1개가 ⚠️ 부분 충족 (EditMode ✅ 10 / ⚠️ 0 / ❌ 0, Play ✅ 4 / ⚠️ 1 / ❌ 0)
- 자세히:
  - `Given 서버를 끈 채 들어와 오늘 받을 수 있는 계정 / When 앱을 내렸다가 다시 올리면 / Then 다시 받지 않고 버튼은 비활성화, RedDot은 꺼진 채다 :: Play에서 실제 확인이 안 됐다(앱 백그라운드·복귀는 Editor에서 할 수 없어 cannotCheck). 코드는 이 동작을 지지한다(Awake에서만 LoadRewardsAsync, OnApplicationPause는 날짜 확인만, RefreshRedDot은 IsRewardsLoaded가 false면 끔) :: AttendanceManager.cs:95,126-136, UI_AttendanceButton.cs:71-81`
  - 더할 테스트 시나리오: 없음
- 그때까지의 결과: 시나리오 OK · Red OK(새 테스트 27: 아직 안 함 20 · 이미 동작 7) · Green OK(1번째, 실패 20 → 0) · 화면 연결 OK(1회째, 컴파일 오류 0, 테스트 357개 통과) · Play 확인 OK(통과 4 · 실패 0 · 사람 확인 1) · 완료 조건 검증 STOP
- 화면 연결에서 정한 것:
  - 오류 로그 문구: "AttendanceManager: 출석 보상표를 쓸 수 없습니다. {예외 타입 이름}: {예외 메시지}"
  - 받기와 AttendanceRewardTable 만들기를 한 try로 감싸고, OperationCanceledException은 조용히 return, 그 밖의 Exception은 LogError 뒤 return. 다시 받는 코드는 두지 않는다
- 다시 할 때: 사람이 기기에서 앱 내렸다 올리기 조건을 확인한 뒤, `/tdd-refactor attendance-csv 2`를 부르거나 바로 커밋한다
