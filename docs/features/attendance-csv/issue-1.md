# 이슈 1. 서버 보상표로 출석 창 그리기

> 근거 문서: [issues.md](issues.md#이슈-1-서버-보상표로-출석-창-그리기), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다. 출석 규칙·저장·화면 흐름은 [../attendance/spec-fixed.md](../attendance/spec-fixed.md)를 그대로 따른다.

이번 이슈는 서버가 올바른 표를 주는 경우만 다룬다(issues.md 이슈 1 설명). 형식 오류(Repository)와 규칙 위반(Domain)의 예외, 받기 실패 처리는 이슈 2에서 정한다. 그래서 아래 "실패하는 경우" 표에서 그 줄은 "이슈 2"로 적고 시나리오를 만들지 않는다.

## 시그니처

### AttendanceReward

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` (기존 파일에 더함)
- 테스트: EditMode
- day와 값을 넣어 만드는 생성자, `Day` 프로퍼티를 더한다. SO가 남아 있는 동안 `[Serializable]`과 직렬화 필드(`_currencyType`, `_amount`)는 그대로 두고, SO 직렬화가 쓰는 매개변수 없는 생성자도 남긴다(이슈 3에서 정리). `Day`는 직렬화하지 않는 읽기 전용 프로퍼티라 SO 에셋에는 영향이 없다.
- 값 검사는 하지 않는다. 규칙은 `AttendanceRewardTable`이 몇 일차인지 붙여 검사한다(ADR-002).

```csharp
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // SO 직렬화용. 이슈 3에서 SO와 함께 정리한다
    public AttendanceReward();

    // day일차 보상을 재화 종류와 양으로 만든다
    public AttendanceReward(int day, CurrencyType currencyType, double amount);

    // 몇 일차 보상인지 (SO에서 읽은 줄은 0)
    public int Day { get; }

    // 보상 재화 종류
    public CurrencyType CurrencyType { get; }

    // 보상 양
    public double Amount { get; }
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | 없음 (검사는 `AttendanceRewardTable`이 한다) | — |
| `Day`, `CurrencyType`, `Amount` | 없음 | — |

### AttendanceRewardTable

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTable.cs` (새 파일)
- 테스트: EditMode
- Domain 보상표다. 받은 보상 목록을 검사하고 day로 정렬해 내보낸다. CsvHelper를 모른다. 한 바퀴 칸 수 `DayCount`를 SO에서 이곳으로 옮긴다(ADR-006). SO의 `DayCount`는 이슈 3에서 SO와 함께 지운다.
- 만든 뒤 바뀌지 않는다. `Upgrade`처럼 생성자에서 검사한다.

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
| 생성자 | `rewards`가 null | `ArgumentNullException` (`rewards`) |
| 생성자 | 줄 수가 7이 아님, day 중복·빠짐·1~7 밖, 양이 0 이하·NaN·무한대, 정의되지 않은 재화 종류 | 이슈 2 (예외 타입과 메시지는 이슈 2에서 정한다) |
| `Rewards` | 없음 | — |

### IAttendanceRewardRepository

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRewardRepository.cs` (새 파일)
- 테스트: 인터페이스라 테스트 대상 아님
- 보상 목록을 비동기로 돌려주는 메서드 하나만 둔다(ADR-003, Unity 6 `Awaitable`). 기존 저장소처럼 `Load`로 시작하고, 비동기라 `Async`를 붙인다. 받는 중 매니저가 사라지면 `destroyCancellationToken`으로 취소하도록 토큰을 받는다.

```csharp
// 출석 보상표를 받아 오는 약속. 어디서 어떻게 받는지는 적지 않는다
public interface IAttendanceRewardRepository
{
    public Awaitable<IReadOnlyList<AttendanceReward>> LoadAsync(CancellationToken cancellationToken); // 보상 목록을 받아 줘
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `LoadAsync` | 받기·읽기 실패 | 구현에 따름 (이슈 2) |

### AttendanceRewardRow

- 파일: `Assets/01_Script/Outgame/Attendance/5.Repository/AttendanceRewardRow.cs` (새 파일)
- 테스트: `AttendanceRewardCsvParser` 시나리오에서 읽기만 한다
- CSV 한 줄 그릇이다(ADR-001). CsvHelper가 채우도록 공개 setter를 둔다. `5.Repository` 밖(Domain·Manager·UI)에서는 쓰지 않는다.

```csharp
public class AttendanceRewardRow
{
    // csv의 day 칸
    public int Day { get; set; }

    // csv의 type 칸. 재화 이름을 대소문자 무시로 읽는다
    public CurrencyType Type { get; set; }

    // csv의 amount 칸. InvariantCulture 숫자
    public double Amount { get; set; }
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 프로퍼티 | 없음 | — |

### AttendanceRewardCsvParser

- 파일: `Assets/01_Script/Outgame/Attendance/5.Repository/AttendanceRewardCsvParser.cs` (새 파일)
- 테스트: EditMode
- CsvHelper로 CSV 글을 `AttendanceRewardRow` 목록으로 읽기만 한다. 상태가 없어 static으로 둔다. 헤더는 `PrepareHeaderForMatch`로 소문자로 맞추고, 값 앞뒤 공백·빈 줄·BOM은 무시하고, 칸 순서는 이름으로 맞추며, 헤더의 다른 칸(`note` 등)은 무시하고, `type`은 재화 이름을 대소문자 무시로 읽는다(spec-fixed.md 「CSV 형식」). 줄 수·day·양 규칙은 검사하지 않는다(ADR-002).

```csharp
public static class AttendanceRewardCsvParser
{
    // CSV 글을 줄 그릇 목록으로 읽는다. 순서는 CSV 줄 순서 그대로다
    public static IReadOnlyList<AttendanceRewardRow> Parse(string csv);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Parse` | `csv`가 null | `ArgumentNullException` (`csv`) |
| `Parse` | 헤더 칸 누락, 칸 모자람, 변환 실패, `type`이 숫자이거나 모르는 이름 | 이슈 2 |

### ServerAttendanceRewardRepository

- 파일: `Assets/01_Script/Outgame/Attendance/5.Repository/ServerAttendanceRewardRepository.cs` (새 파일)
- 테스트: 생성자는 EditMode, `LoadAsync`는 서버가 필요해 Play로 확인
- `PlayerPrefsAttendanceRepository`처럼 저장 매체 이름을 앞에 붙인다. `UnityWebRequest`로 주소에서 CSV 글을 받고(기다리는 시간 10초) `AttendanceRewardCsvParser.Parse`로 읽은 뒤, 줄마다 `new AttendanceReward(row.Day, row.Type, row.Amount)`로 바꿔 돌려준다. 규칙 검사는 하지 않는다. 구현은 `AttendanceManager.Awake`만 안다.

```csharp
public class ServerAttendanceRewardRepository : IAttendanceRewardRepository
{
    // 응답을 기다리는 시간(초)
    private const int TimeoutSeconds = 10;

    // 보상표 CSV를 받을 주소를 담는다
    public ServerAttendanceRewardRepository(string url);

    // 주소에서 CSV를 받아 읽고 AttendanceReward 목록으로 바꿔 돌려준다
    public Awaitable<IReadOnlyList<AttendanceReward>> LoadAsync(CancellationToken cancellationToken);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | `url`이 null 또는 빈 문자열 | `ArgumentException` (`url`) — `PlayerPrefsAttendanceRepository`의 이메일 검사와 같다 |
| `LoadAsync` | 200이 아닌 응답, 네트워크 오류, 10초 초과, CSV 형식 오류 | 이슈 2 |
| `LoadAsync` | 받는 중 `cancellationToken` 취소 | 요청을 멈추고 결과를 돌려주지 않는다(취소 예외). 매니저가 결과를 버린다 |

### AttendanceManager

- 파일: `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (기존 파일에 더함)
- 씬: GameScene `--- Manager ---/AttendanceManager`
- 테스트: Play로 확인
- `_rewardTable`(SO) 필드는 이슈 3까지 남기지만 읽지 않는다. `Awake`의 SO 연결 확인과 `Validate` 호출을 뺀다. `DayCount`는 `AttendanceRewardTable.DayCount`를 쓴다.

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;   // 이슈 3에서 지움. 읽지 않는다
    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance_reward";

    // 보상표를 받아 오는 곳. 어디서 받는지는 모른다
    private IAttendanceRewardRepository _rewardRepository;

    // 받아서 검사를 통과한 보상표. 받기 전에는 null
    private AttendanceRewardTable _loadedRewardTable; // SO 필드 _rewardTable과 겹치지 않는 이름

    // 보상표를 받아 검사까지 통과했는지
    public bool IsRewardsLoaded { get; private set; }

    // 보상표를 받아 검사까지 통과하면 한 번 알린다
    public event Action OnRewardsLoaded;

    // 받은 보상표의 1~7일차 보상. 받기 전에는 빈 목록
    public IReadOnlyList<AttendanceReward> Rewards { get; }

    // 이메일이 없으면 경고 후 LoginScene(받지 않음) → 출석 기록 저장소·보상표 저장소 생성 → 기록 불러오기 → 받기 시작
    protected override void Awake();

    // 저장소에서 받기 → AttendanceRewardTable 만들기 → IsRewardsLoaded = true → OnRewardsLoaded. destroyCancellationToken으로 취소되면 결과를 버린다
    private async Awaitable LoadRewardsAsync();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Awake` | 로그인한 이메일이 없음 | 보상표를 받지 않는다(`IsRewardsLoaded`는 false) |
| `Rewards` | 받기 전 | 빈 목록 |
| `LoadRewardsAsync` | 받는 중 매니저가 사라짐 | 결과를 버리고 아무것도 하지 않는다 |
| `LoadRewardsAsync` | 받기·읽기·검사 실패 | 이슈 2 |

### ClaimAttendanceUseCase

- 파일: `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` (기존 파일에 더함)
- 테스트: Play로 확인 (`AttendanceManager.Instance`가 필요하다)

```csharp
public class ClaimAttendanceUseCase
{
    // 보상표를 받기 전이면 false, 받은 뒤면 지금처럼 오늘 받을 수 있는지
    public bool CanExecute();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `CanExecute` | `IsRewardsLoaded`가 false | false |

### Attendance, UI_AttendancePopup

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs`, `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (기존 파일에 더함)
- 테스트: `Attendance`는 기존 `AttendanceTests.cs`가 그대로 통과해야 한다. `UI_AttendancePopup`은 Play로 확인
- 시그니처는 바뀌지 않는다. `AttendanceRewardTableSO.DayCount`를 `AttendanceRewardTable.DayCount`로 바꾸기만 한다.

### UI_AttendanceButton

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` (기존 파일에 더함)
- 테스트: Play로 확인

```csharp
public class UI_AttendanceButton : MonoBehaviour
{
    // OnAttendanceChanged 구독 → IsRewardsLoaded면 바로 HandleRewardsLoaded, 아니면 버튼 비활성화·RedDot 끔·OnRewardsLoaded 구독
    private void Start();

    // OnAttendanceChanged·OnRewardsLoaded 구독 해제
    private void OnDestroy();

    // 버튼 켬 → RedDot 그림 → 오늘 받을 수 있으면 출석 창을 한 번 연다
    private void HandleRewardsLoaded();

    // 받기 전이면 끄고, 받은 뒤면 오늘 받을 수 있을 때만 켠다
    private void RefreshRedDot();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 전부 | 없음 | — |

## 테스트 시나리오

- 테스트 파일:
  - `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardCsvParserTests.cs` — `AttendanceRewardCsvParser`
  - `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTests.cs` — `AttendanceReward`, `AttendanceRewardTable` (한 도메인 규칙이라 묶는다. SO용 `AttendanceRewardTableTests.cs`와 이름이 겹치지 않게 `AttendanceRewardTests`로 한다)
  - `Assets/01_Script/Tests/Editor/Attendance/ServerAttendanceRewardRepositoryTests.cs` — `ServerAttendanceRewardRepository` 생성자

### AttendanceRewardCsvParser.Parse

- [x] [정상] AttendanceRewardCsvParser.Parse — spec-fixed.md 「CSV 형식」의 CSV 글(CRLF, 마지막 줄바꿈 없음)이면 7줄을 돌려준다
- [x] [정상] AttendanceRewardCsvParser.Parse — spec-fixed.md 「CSV 형식」의 CSV 글이면 3번째 줄은 Day 3, Type Gold, Amount 3000이다
- [x] [정상] AttendanceRewardCsvParser.Parse — 헤더가 `Day,Type,Amount`이면 헤더가 `day,type,amount`인 같은 CSV와 7줄의 Day·Type·Amount가 모두 같다
- [x] [정상] AttendanceRewardCsvParser.Parse — 헤더가 `amount,day,type`이고 줄이 `3000,3,Gold`면 칸 이름대로 읽어 Day 3, Type Gold, Amount 3000이다
- [x] [정상] AttendanceRewardCsvParser.Parse — `type`이 `gold`인 줄이면 Type은 Gold다
- [x] [정상] AttendanceRewardCsvParser.Parse — `type`이 `GEM`인 줄이면 Type은 Gem이다
- [x] [경계] AttendanceRewardCsvParser.Parse — 값 앞뒤에 공백이 있는 줄(` 3 , Gold , 3000 `)이면 공백을 무시하고 Day 3, Type Gold, Amount 3000으로 읽는다
- [x] [경계] AttendanceRewardCsvParser.Parse — 줄 사이와 끝에 빈 줄이 섞인 7줄 CSV면 빈 줄을 무시하고 7줄을 돌려준다
- [x] [경계] AttendanceRewardCsvParser.Parse — 맨 앞에 BOM(`﻿`)이 있으면 BOM이 없는 같은 CSV와 7줄의 Day·Type·Amount가 모두 같다
- [x] [경계] AttendanceRewardCsvParser.Parse — 헤더에 `note` 칸이 더 있고 줄마다 note 값이 있으면 note를 무시하고 7줄을 돌려준다
- [x] [경계] AttendanceRewardCsvParser.Parse — 줄바꿈이 LF이고 마지막 줄바꿈이 있는 7줄 CSV면 7줄을 돌려준다
- [x] [경계] AttendanceRewardCsvParser.Parse — 헤더만 있는 CSV면 빈 목록을 돌려준다
- [x] [예외] AttendanceRewardCsvParser.Parse — `csv`가 null이면 ArgumentNullException을 던진다

### AttendanceReward 생성자

- [x] [정상] AttendanceReward 생성자 — day 3, Gold, 3000을 넣으면 Day는 3이다
- [x] [정상] AttendanceReward 생성자 — day 3, Gold, 3000을 넣으면 CurrencyType은 Gold다
- [x] [정상] AttendanceReward 생성자 — day 3, Gold, 3000을 넣으면 Amount는 3000이다

### AttendanceRewardTable

- [x] [정상] AttendanceRewardTable 생성자 — day 1~7이 한 번씩이고 양이 모두 0보다 크며 재화 종류가 Gold·Gem인 7개 보상이면 예외를 던지지 않는다
- [x] [정상] AttendanceRewardTable.Rewards — day가 3,1,2,7,5,4,6 순서인 7개 보상을 넣으면 Day가 1부터 7까지 차례로 나온다
- [x] [정상] AttendanceRewardTable.Rewards — day가 3,1,2,7,5,4,6 순서인 7개 보상을 넣어도 3번째 보상은 day 3으로 넣은 보상의 재화 종류·양(Gold, 3000) 그대로다
- [x] [경계] AttendanceRewardTable.Rewards — 이미 day 1~7 순서인 7개 보상을 넣으면 Day가 1부터 7까지 같은 순서로 나온다
- [x] [경계] AttendanceRewardTable.Rewards — day가 7,6,5,4,3,2,1 역순인 7개 보상을 넣으면 Day가 1부터 7까지 차례로 나온다
- [x] [경계] AttendanceRewardTable.Rewards — 올바른 7개 보상을 넣으면 Count는 DayCount(7)다
- [x] [예외] AttendanceRewardTable 생성자 — `rewards`가 null이면 ArgumentNullException을 던진다

### ServerAttendanceRewardRepository 생성자

- [x] [정상] ServerAttendanceRewardRepository 생성자 — 주소가 `http://127.0.0.1:8000/tables/attendance_reward`면 예외를 던지지 않는다
- [x] [예외] ServerAttendanceRewardRepository 생성자 — `url`이 null이면 ArgumentException을 던진다
- [x] [예외] ServerAttendanceRewardRepository 생성자 — `url`이 빈 문자열이면 ArgumentException을 던진다

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given spec-fixed.md 「CSV 형식」의 CSV 글(CRLF, 마지막 줄바꿈 없음) / When 파싱하면 / Then 7줄이 나오고 3번째 줄은 day 3, Gold, 3000이다. | `[정상] AttendanceRewardCsvParser.Parse — … 7줄을 돌려준다`, `[정상] AttendanceRewardCsvParser.Parse — … 3번째 줄은 Day 3, Type Gold, Amount 3000이다` |
| Given 헤더가 `Day,Type,Amount`인 CSV / When 파싱하면 / Then 헤더가 `day,type,amount`일 때와 같은 결과가 나온다. | `[정상] AttendanceRewardCsvParser.Parse — 헤더가 Day,Type,Amount이면 …` |
| Given 헤더가 `amount,day,type` 순서인 CSV / When 파싱하면 / Then 칸 이름대로 읽힌다. | `[정상] AttendanceRewardCsvParser.Parse — 헤더가 amount,day,type이고 …` |
| Given `type`이 `gold`, `GEM`인 줄 / When 파싱하면 / Then Gold, Gem으로 읽힌다. | `[정상] AttendanceRewardCsvParser.Parse — type이 gold인 줄이면 …`, `[정상] AttendanceRewardCsvParser.Parse — type이 GEM인 줄이면 …` |
| Given 값 앞뒤에 공백이 있거나 빈 줄이 섞인 CSV / When 파싱하면 / Then 공백과 빈 줄을 무시하고 7줄이 나온다. | `[경계] AttendanceRewardCsvParser.Parse — 값 앞뒤에 공백이 있는 줄 …`, `[경계] AttendanceRewardCsvParser.Parse — 줄 사이와 끝에 빈 줄이 섞인 …` |
| Given 맨 앞에 BOM이 있는 CSV / When 파싱하면 / Then BOM 없을 때와 같은 결과가 나온다. | `[경계] AttendanceRewardCsvParser.Parse — 맨 앞에 BOM이 있으면 …` |
| Given 헤더에 `note` 칸이 더 있는 CSV / When 파싱하면 / Then `note`는 무시하고 7줄이 나온다. | `[경계] AttendanceRewardCsvParser.Parse — 헤더에 note 칸이 더 있고 …` |
| Given day 1~7이 한 번씩이고 양이 모두 0보다 크며 재화 종류가 Gold·Gem인 7개 보상 / When 보상표를 만들면 / Then 예외가 나지 않는다. | `[정상] AttendanceRewardTable 생성자 — day 1~7이 한 번씩이고 … 예외를 던지지 않는다` |
| Given day가 3,1,2,7,5,4,6 순서인 7개 보상 / When 보상표를 만들면 / Then 보상 목록은 day 1부터 7까지 차례로 나온다. | `[정상] AttendanceRewardTable.Rewards — day가 3,1,2,7,5,4,6 순서인 … Day가 1부터 7까지 차례로 나온다`, `[정상] AttendanceRewardTable.Rewards — … 3번째 보상은 … 그대로다` |
| 완료 조건 밖 | `[경계] AttendanceRewardCsvParser.Parse — 줄바꿈이 LF이고 마지막 줄바꿈이 있는 …` |
| 완료 조건 밖 | `[경계] AttendanceRewardCsvParser.Parse — 헤더만 있는 CSV면 빈 목록을 돌려준다` |
| 완료 조건 밖 | `[예외] AttendanceRewardCsvParser.Parse — csv가 null이면 ArgumentNullException을 던진다` |
| 완료 조건 밖 | `[정상] AttendanceReward 생성자 — … Day는 3이다`, `… CurrencyType은 Gold다`, `… Amount는 3000이다` (파서 줄을 보상으로 바꾸고 보상표가 day로 정렬하는 데 필요) |
| 완료 조건 밖 | `[경계] AttendanceRewardTable.Rewards — 이미 day 1~7 순서인 …`, `[경계] … 역순인 …`, `[경계] … Count는 DayCount(7)다` |
| 완료 조건 밖 | `[예외] AttendanceRewardTable 생성자 — rewards가 null이면 ArgumentNullException을 던진다` |
| 완료 조건 밖 | `[정상] ServerAttendanceRewardRepository 생성자 — …`, `[예외] … url이 null …`, `[예외] … url이 빈 문자열 …` |

## Play로 확인

- [x] Given 서버가 켜져 있고 로그인한 상태 / When GameScene에 들어가면 / Then Console에 오류가 없고, 오늘 받을 수 있는 계정이면 출석 창이 자동으로 한 번 열린다.
- [x] Given 출석 창이 열린 상태 / When 7칸을 보면 / Then `Slot1`~`Slot7`에 서버 CSV의 보상이 `NumberExtension` 표기로 보인다(SO 값인 젬 10·골드 1,000,000이 아니라 서버 값).
- [x] Given 1일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 서버 CSV의 1일차 보상만큼 재화가 는다.
- [x] Given 3일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 서버 CSV의 3일차 보상만큼 골드가 는다.
- [x] Given 오늘 이미 받은 계정 / When GameScene에 들어가면 / Then 출석 창은 자동으로 열리지 않고, 보상표를 받은 뒤 `AttendanceButton`을 누를 수 있으며 누르면 창이 열린다.
- [x] Given GameScene의 `AttendanceManager` / When 인스펙터를 보면 / Then 보상표 주소 필드가 있고, 매니저는 `AttendanceRewardTable.asset`을 읽지 않는다(SO 연결을 비워도 Play가 된다).
- [ ] Given 서버 CSV의 줄 순서를 섞거나 헤더를 대문자로 바꿀 수 있는 경우 / When GameScene에 다시 들어가면 / Then 출석 창은 바꾸기 전과 같게 보인다. (서버 표를 바꿀 수 없으면 EditMode 테스트로 갈음한다)

## 자율 루프 STOP

- 단계: Red
- 이유: 시나리오에 ` (이미 동작)` 표시가 없는 새 테스트 1개가 처음부터 통과했다(passedAtStart.unexpected = 1). 그래서 실패 수(구현 없음 26 + 아직 안 함 0 + 이미 동작 0 = 26)가 새 테스트 수 27과 맞지 않는다.
- 자세히:
  - `AttendanceRewardTests.DayCount는_7이다 :: 시그니처가 정한 const DayCount = 7을 stub이 그대로 가지고 있어 처음부터 통과했다. 시나리오 줄에 (이미 동작) 표시가 없다`
- 그때까지의 결과: 시나리오 OK(정상 14 · 경계 9 · 예외 4, 합 27), Red STOP(새 테스트 27개: 구현 없음 26 · 처음부터 통과 1, 기존 테스트 304개 통과 · 실패 0)
- 다시 할 때: 이 시나리오를 빼거나(const 값은 시그니처가 정하므로 Red로 실패시킬 수 없음) ` (이미 동작)`으로 표시할지 사람이 정한 뒤 `/tdd-red attendance-csv 1`부터 다시 부른다
- 사람 결정 (2026-12-11): `[정상] AttendanceRewardTable.DayCount — 7이다` 시나리오와 그 테스트 `DayCount는_7이다`를 뺀다. const 값은 시그니처가 정하므로 Red에서 실패시킬 수 없다. 남은 시나리오는 26개(정상 13 · 경계 9 · 예외 4)다.
