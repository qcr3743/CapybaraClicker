# 출석 보상표 서버 CSV 전환 이슈

> 근거 문서: [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

수직 슬라이싱 원칙으로 나눈다. 이슈마다 도메인부터 화면까지 필요한 만큼만 만들어, 이슈 하나를 끝내면 Play에서 보여 줄 수 있는 동작이 생긴다. 이슈는 앞 이슈의 결과를 쓰는 순서로 놓는다.

완료 조건은 Given-When-Then 형식이다. EditMode 테스트로 확인하는 것은 「EditMode 테스트」에, 서버·씬·프리팹이 필요해 테스트로 확인할 수 없는 것은 「Play로 확인」에 적는다. EditMode 테스트는 `Assets/01_Script/Tests/Editor/Attendance`에 둔다. 새 테스트 파일 이름은 SO용 `AttendanceRewardTableTests.cs`(이슈 3에서 지움)와 겹치지 않게 정한다.

EditMode 테스트는 서버 없이 돈다. 파싱 테스트는 CSV 글을, 규칙 테스트는 `AttendanceReward` 목록을 직접 넣는다. Play로 확인할 때는 `127.0.0.1:8000` 서버를 켜 두고, 확인 직전에 `/tables/attendance_reward`가 돌려주는 표를 받아 두고 화면과 비교한다(2026-12-10 기준 1일차 젬 999, 3일차 골드 3000, 7일차 젬 70000).

| 순서 | 이슈 | 화면에서 보이는 것 | 관련 |
| --- | --- | --- | --- |
| 1 | 서버 보상표로 출석 창 그리기 | 서버 CSV의 보상이 출석 창 칸과 지급에 쓰이고, 받은 뒤에 출석 버튼이 켜지고 창이 자동으로 열린다 | US-01, US-03, US-05, ADR-001·002·003·004·006 |
| 2 | 받기 실패와 잘못된 표 막기 | 서버가 꺼졌거나 표가 잘못되면 출석 버튼이 꺼진 채이고 Console에 원인이 남는다 | US-02, US-04, ADR-002·005 |
| 3 | SO 보상표 지우기 | 화면 변화 없음. SO 없이도 이슈 1·2가 그대로 동작한다 | ADR-006 |

---

## 이슈 1. 서버 보상표로 출석 창 그리기

### 설명

GameScene에 들어오면 `AttendanceManager`가 서버에서 CSV를 받아 CsvHelper로 읽고, Domain 보상표로 검사해 day로 정렬한 뒤 `Rewards`로 내보낸다. 받으면 `IsRewardsLoaded`를 true로 바꾸고 `OnRewardsLoaded`로 알린다. HUD 출석 버튼은 받기 전에는 비활성화되고, 받은 뒤 켜진다. 입장 때 자동 열기는 받은 뒤로 미룬다. 이번 이슈는 서버가 올바른 표를 주는 경우를 다룬다. 실패 처리는 이슈 2에서 한다.

- Domain: `AttendanceReward`에 day를 더하고 값을 넣어 만드는 생성자를 둔다(SO가 남아 있는 동안 직렬화 필드는 그대로 둔다). 7줄·day 1~7 한 번씩·양 > 0·정의된 재화 종류를 검사하고 day로 정렬해 내보내는 보상표 클래스, `DayCount`(7), `IAttendanceRewardRepository`(비동기로 보상 목록을 돌려줌)
- Repository: `AttendanceRewardRow`(`Day`, `Type`, `Amount`), CsvHelper 파서(헤더 `PrepareHeaderForMatch` 소문자, 값 앞뒤 공백 무시, 빈 줄 무시, BOM 무시, `type`은 재화 이름만 대소문자 무시), `UnityWebRequest`로 받고 파싱해 `AttendanceReward` 목록으로 돌려주는 서버 저장소 구현(기다리는 시간 10초)
- Manager: `AttendanceManager`에 `[SerializeField] private string _rewardTableUrl`(기본값 `http://127.0.0.1:8000/tables/attendance_reward`). `Awake`에서 저장소 구현을 만들고 받기를 시작한다(로그인한 이메일이 없으면 받지 않는다). `Rewards`는 받은 보상표를 내보낸다. `IsRewardsLoaded`, `OnRewardsLoaded`. SO 필드는 더 읽지 않는다. 받는 중에 매니저가 사라지면 결과를 버린다.
- `DayCount`를 쓰는 곳(`Attendance`, `AttendanceManager`, `UI_AttendancePopup`)을 Domain 쪽 `DayCount`로 바꾼다.
- UseCase: `ClaimAttendanceUseCase.CanExecute`는 받기 전이면 false다.
- UI: `UI_AttendanceButton`이 `Start`에서 `IsRewardsLoaded`를 보고, 아직이면 버튼을 비활성화하고 `RedDot`을 끈 채 `OnRewardsLoaded`를 구독한다. 받으면 버튼을 켜고 `RedDot`을 그리고, 오늘 받을 수 있으면 출석 창을 한 번 연다. `OnAttendanceChanged`로 `RedDot`을 다시 그릴 때도 받기 전이면 끈다. 구독은 `OnDestroy`에서 해제한다.

### 완료 조건

EditMode 테스트

- Given spec-fixed.md 「CSV 형식」의 CSV 글(CRLF, 마지막 줄바꿈 없음) / When 파싱하면 / Then 7줄이 나오고 3번째 줄은 day 3, Gold, 3000이다.
- Given 헤더가 `Day,Type,Amount`인 CSV / When 파싱하면 / Then 헤더가 `day,type,amount`일 때와 같은 결과가 나온다.
- Given 헤더가 `amount,day,type` 순서인 CSV / When 파싱하면 / Then 칸 이름대로 읽힌다.
- Given `type`이 `gold`, `GEM`인 줄 / When 파싱하면 / Then Gold, Gem으로 읽힌다.
- Given 값 앞뒤에 공백이 있거나 빈 줄이 섞인 CSV / When 파싱하면 / Then 공백과 빈 줄을 무시하고 7줄이 나온다.
- Given 맨 앞에 BOM이 있는 CSV / When 파싱하면 / Then BOM 없을 때와 같은 결과가 나온다.
- Given 헤더에 `note` 칸이 더 있는 CSV / When 파싱하면 / Then `note`는 무시하고 7줄이 나온다.
- Given day 1~7이 한 번씩이고 양이 모두 0보다 크며 재화 종류가 Gold·Gem인 7개 보상 / When 보상표를 만들면 / Then 예외가 나지 않는다.
- Given day가 3,1,2,7,5,4,6 순서인 7개 보상 / When 보상표를 만들면 / Then 보상 목록은 day 1부터 7까지 차례로 나온다.

Play로 확인

- Given 서버가 켜져 있고 로그인한 상태 / When GameScene에 들어가면 / Then Console에 오류가 없고, 오늘 받을 수 있는 계정이면 출석 창이 자동으로 한 번 열린다.
- Given 출석 창이 열린 상태 / When 7칸을 보면 / Then `Slot1`~`Slot7`에 서버 CSV의 보상이 `NumberExtension` 표기로 보인다(SO 값인 젬 10·골드 1,000,000이 아니라 서버 값).
- Given 1일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 서버 CSV의 1일차 보상만큼 재화가 는다.
- Given 3일차를 받을 수 있는 계정 / When `ClaimButton`을 누르면 / Then 서버 CSV의 3일차 보상만큼 골드가 는다.
- Given 오늘 이미 받은 계정 / When GameScene에 들어가면 / Then 출석 창은 자동으로 열리지 않고, 보상표를 받은 뒤 `AttendanceButton`을 누를 수 있으며 누르면 창이 열린다.
- Given GameScene의 `AttendanceManager` / When 인스펙터를 보면 / Then 보상표 주소 필드가 있고, 매니저는 `AttendanceRewardTable.asset`을 읽지 않는다(SO 연결을 비워도 Play가 된다).
- Given 서버 CSV의 줄 순서를 섞거나 헤더를 대문자로 바꿀 수 있는 경우 / When GameScene에 다시 들어가면 / Then 출석 창은 바꾸기 전과 같게 보인다. (서버 표를 바꿀 수 없으면 EditMode 테스트로 갈음한다)

---

## 이슈 2. 받기 실패와 잘못된 표 막기

### 설명

받기에 실패하거나 표가 잘못되면 보상표를 쓰지 않는다. CSV로 읽을 수 없는 것은 Repository가, 규칙을 어기는 것은 Domain이 예외로 막는다. 매니저는 모든 실패를 한 곳에서 잡아 `Debug.LogError`로 원인을 남기고, `IsRewardsLoaded`는 false인 채 `OnRewardsLoaded`를 부르지 않는다. 출석 버튼은 비활성화된 채, `RedDot`은 꺼진 채 남고 출석 창은 자동으로 열리지 않는다. 다시 받지 않는다.

- Repository: 헤더 칸 누락, 칸 모자람, 변환 실패(`day`·`amount`가 숫자가 아님, 빈 값), `type`이 숫자이거나 모르는 이름이면 예외. 200이 아닌 응답, 네트워크 오류, 10초 초과도 예외.
- Domain: 줄 수가 7이 아님, day 중복·빠짐·1~7 밖, 양이 0 이하·NaN·무한대, 정의되지 않은 재화 종류(`Count`)면 예외. 메시지에 몇 일차(또는 몇 번째 줄)가 왜 잘못됐는지 적는다.
- Manager: 받기와 보상표 만들기를 감싸 예외를 잡고 오류를 남긴다. 받는 중 매니저가 사라져 취소된 것은 오류로 남기지 않는다.
- UI: 이슈 1의 동작 그대로. 받기 전 상태가 계속될 뿐이다.

### 완료 조건

EditMode 테스트

- Given 헤더에 `amount` 칸이 없는 CSV / When 파싱하면 / Then 예외가 난다.
- Given 어떤 줄이 `4,Gem`처럼 칸이 모자란 CSV / When 파싱하면 / Then 예외가 난다.
- Given `amount`가 `abc` 또는 빈 값인 줄 / When 파싱하면 / Then 예외가 난다.
- Given `day`가 `x`인 줄 / When 파싱하면 / Then 예외가 난다.
- Given `type`이 `1`, `Diamond`인 줄 / When 파싱하면 / Then 예외가 난다.
- Given 6개 또는 8개 보상 / When 보상표를 만들면 / Then 예외가 나고 메시지에 지금 줄 수가 들어 있다.
- Given day 3이 두 번이고 day 7이 없는 7개 보상 / When 보상표를 만들면 / Then 예외가 난다.
- Given day 0 또는 day 8이 있는 7개 보상 / When 보상표를 만들면 / Then 예외가 난다.
- Given 3일차 양이 0, -10, NaN, 무한대인 7개 보상 / When 보상표를 만들면 / Then 예외가 나고 메시지에 3일차가 들어 있다.
- Given 2일차 재화 종류가 `CurrencyType.Count`인 7개 보상 / When 보상표를 만들면 / Then 예외가 난다.

Play로 확인

- Given 서버를 끈 상태 / When 로그인해 GameScene에 들어가면 / Then Console에 받기 실패 오류가 남고, `AttendanceButton`을 누를 수 없으며 `RedDot`이 꺼져 있고 출석 창이 자동으로 열리지 않는다.
- Given `AttendanceManager`의 보상표 주소를 없는 경로(예: `/tables/none`)로 바꾼 상태 / When GameScene에 들어가면 / Then 위와 같고, 오류에 응답 코드(404)가 들어 있다.
- Given 서버를 끈 채 들어와 오늘 받을 수 있는 계정 / When 앱을 내렸다가 다시 올리면 / Then 다시 받지 않고 버튼은 비활성화, `RedDot`은 꺼진 채다.
- Given 서버를 끈 채 들어온 상태 / When 다른 기능(카피바라 클릭, 업그레이드, 피버, 룰렛)을 쓰면 / Then 출석 외 기능은 그대로 동작한다.
- Given 서버가 잘못된 CSV를 돌려주게 할 수 있는 경우 / When GameScene에 들어가면 / Then Console에 몇 일차가 왜 잘못됐는지 남고 버튼은 비활성화된 채다. (서버 표를 바꿀 수 없으면 EditMode 테스트로 갈음한다)

---

## 이슈 3. SO 보상표 지우기

### 설명

이슈 1·2의 Play 확인이 끝난 뒤 별도 커밋으로 SO 보상표를 지운다. 화면 동작은 바뀌지 않는다.

- 지울 것: `Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs`, `Assets/07_Data/AttendanceRewardTable.asset`, `Tests/Editor/Attendance/AttendanceRewardTableTests.cs` (각 `.meta` 포함). Unity Editor에서 지운다.
- 정리할 것: `AttendanceManager`의 `_rewardTable` 필드, `AttendanceReward`의 `[Serializable]`·`[SerializeField]` 직렬화 필드(도메인 값으로만 남긴다), 기존 [../attendance/spec-fixed.md](../attendance/spec-fixed.md)의 보상표 위치 안내.

### 완료 조건

EditMode 테스트

- Given SO를 지운 프로젝트 / When EditMode 테스트를 모두 돌리면 / Then 이슈 1·2와 기존 출석 테스트가 모두 통과한다.

Play로 확인

- Given SO를 지운 프로젝트 / When Console을 보면 / Then 컴파일 오류가 없고, 코드에 `AttendanceRewardTableSO` 참조가 남아 있지 않다.
- Given 서버가 켜져 있는 상태 / When GameScene에 들어가 출석 창을 열고 보상을 받으면 / Then 이슈 1과 같게 동작하고, GameScene을 열 때 Missing Script나 직렬화 경고가 없다.
