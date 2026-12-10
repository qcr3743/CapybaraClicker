# 출석 보상표 서버 CSV 전환 PRD

> 근거 문서: [spec-fixed.md](spec-fixed.md). 규칙·수치가 이 문서와 다르면 spec-fixed.md를 따른다. 출석 규칙·저장·화면 흐름은 [../attendance/prd.md](../attendance/prd.md)를 그대로 따른다.

## 1. 개요

### 1.1 목적

출석 보상을 빌드에 묶인 ScriptableObject가 아니라 게임 서버의 표에서 받아, 앱을 다시 빌드하지 않고 보상을 바꿀 수 있게 한다. 서버에서 받은 데이터를 CsvHelper로 읽고, 읽기(형식)와 규칙(검사)을 계층으로 나누는 연습을 한다.

### 1.2 기능 요약

- GameScene에 들어오면 `AttendanceManager`가 `http://127.0.0.1:8000/tables/attendance_reward`에서 CSV(`day,type,amount`)를 한 번 받는다.
- CSV는 `5.Repository`에서 CsvHelper로 읽고, 보상표 규칙(7줄, day 1~7 한 번씩, 양 > 0, 정의된 재화 종류)은 `4.Domain`에서 검사한다.
- 받기 전이거나 실패하면 HUD의 출석 버튼만 비활성화한다. 문구는 띄우지 않고, 다시 받지 않는다.
- 입장 때 출석 창 자동 열기는 보상표를 받은 뒤로 미룬다.
- `AttendanceRewardTableSO`와 `.asset`은 Play 확인 뒤 별도 커밋으로 지운다.

## 2. 사용자 스토리

| ID | 사용자 스토리 | 수용 기준 |
| --- | --- | --- |
| US-01 | 기획자로서, 앱을 다시 빌드하지 않고 서버 표만 바꿔 출석 보상을 바꾸고 싶다. | 서버 CSV의 종류와 양이 다음 GameScene 입장 때 출석 창 칸과 실제 지급에 그대로 쓰인다. |
| US-02 | 기획자로서, 표를 잘못 적어도 잘못된 보상이 지급되지 않기를 원한다. | 줄 수·day·양·재화 종류가 규칙을 어기거나 칸이 빠지거나 값을 읽을 수 없으면 보상표를 쓰지 않고, Console에 무엇이 잘못됐는지 남는다. |
| US-03 | 기획자로서, 헤더 대소문자나 줄 순서 같은 사소한 차이로 표가 막히지 않기를 원한다. | `Day,Type,Amount` 헤더, `gold` 같은 소문자 재화 이름, 섞인 줄 순서도 정상으로 읽힌다. |
| US-04 | 플레이어로서, 보상표가 준비되지 않았을 때 빈 출석 창을 보고 싶지 않다. | 받기 전·실패 때 `AttendanceButton`을 누를 수 없고, `RedDot`이 꺼져 있으며 출석 창이 자동으로 열리지 않는다. |
| US-05 | 플레이어로서, 입장했을 때 받을 출석이 있으면 바로 알고 싶다. | 보상표를 받은 그때 오늘 받을 수 있으면 출석 창이 한 번 자동으로 열린다. |

## 3. 기술 결정

ADR 형식으로 적는다.

### ADR-001: CSV 그릇 `AttendanceRewardRow`와 도메인 `AttendanceReward`를 나눈다

- **Context**: CsvHelper는 열 이름과 같은 공개 프로퍼티가 있는 그릇 클래스에 값을 채운다. 도메인 `AttendanceReward`는 규칙을 지키는 값이어야 하고, 지금은 SO 직렬화용 `[Serializable]` 클래스다. Domain은 씬·UI·저장 방식을 모른다(outgame 규칙).
- **Decision**: `5.Repository`에 CSV 한 줄 그릇 `AttendanceRewardRow`(`Day`, `Type`, `Amount`)를 둔다. 저장소 구현이 줄을 `AttendanceReward`(day, 재화 종류, 양)로 바꿔 돌려준다. `AttendanceRewardRow`와 CsvHelper 타입은 `5.Repository` 밖으로 나가지 않는다.
- **Alternatives**:
  - 도메인 `AttendanceReward`에 바로 CsvHelper로 채우기: 클래스가 하나 줄지만 도메인에 공개 setter나 CsvHelper 매핑이 들어와 Domain이 CSV 형식을 알게 된다.
  - CSV를 손으로 `Split(',')`해 읽기: 의존성이 없지만 따옴표·공백·BOM·칸 누락 처리를 직접 해야 하고 CsvHelper 연습 목적에 맞지 않는다.
- **Consequences**: CSV 열 이름이 바뀌어도 Repository만 고친다. 그릇과 도메인 사이에 바꾸는 코드가 한 곳 생긴다. `AttendanceReward`는 SO가 남아 있는 동안 SO 직렬화와 함께 쓰이므로, `[Serializable]` 정리는 SO 삭제 커밋에서 한다.

### ADR-002: 형식은 Repository가, 규칙은 Domain이 검사한다

- **Context**: 잘못된 표에는 두 종류가 있다. CSV로 읽을 수 없는 것(헤더 칸 없음, 칸 모자람, 숫자가 아닌 값, 모르는 재화 이름)과, 읽을 수는 있지만 게임 규칙을 어기는 것(6줄, day 중복, 양 0, `Count`). 저장소에는 규칙을 넣지 않는다(outgame 규칙).
- **Decision**: Repository의 파서는 CsvHelper로 읽기만 한다. 헤더는 `PrepareHeaderForMatch`로 소문자로 바꿔 맞추고, 헤더 칸 누락·칸 모자람·변환 실패는 CsvHelper 기본 동작대로 예외를 던진다. `type`은 재화 이름만 대소문자 무시로 읽고 숫자는 막는다. Domain의 보상표는 7줄, day 1~7 한 번씩, 양 > 0이고 유한함, 정의된 재화 종류를 검사하고 day로 정렬해 내보낸다. 어기면 예외를 던진다.
- **Alternatives**:
  - 파서가 규칙까지 검사: 한 번에 끝나지만 규칙이 CsvHelper에 붙어, 다른 형식(JSON 등)으로 바꿀 때 규칙을 다시 써야 한다.
  - 잘못된 줄은 건너뛰고 나머지로 쓰기: 게임은 멈추지 않지만 잘못된 보상이 조용히 빠져 7줄 규칙을 지킬 수 없다.
- **Consequences**: 규칙 테스트는 CsvHelper 없이 `AttendanceReward` 목록만으로 쓴다. 파싱 테스트는 CSV 글만으로 쓴다(서버 없이). 두 단계 모두 예외로 막으므로 매니저는 한 곳에서 잡아 실패로 처리한다.

### ADR-003: 보상표 저장소를 `IAttendanceRewardRepository` 뒤에 두고, 구현은 매니저 `Awake`만 안다

- **Context**: 출석 기록은 이미 `IAttendanceRepository` 뒤에 있고 구현은 `AttendanceManager.Awake`만 안다. 보상표도 나중에 다른 서버나 캐시로 바뀔 수 있다. 서버 받기는 비동기다.
- **Decision**: `4.Domain`에 `IAttendanceRewardRepository`를 두고 보상 목록을 비동기로 돌려주는 메서드 하나만 둔다(Unity 6 `Awaitable`). 구현(`UnityWebRequest` + 파서)은 `5.Repository`에 두고, `AttendanceManager.Awake`에서 인스펙터의 주소를 넘겨 만든다. 정확한 이름과 시그니처는 이슈의 `/test-scenarios`에서 정한다.
- **Alternatives**:
  - 매니저가 `UnityWebRequest`를 직접 부르기: 파일이 하나 줄지만 매니저가 받는 방법을 알게 되어 기록 저장소와 모양이 달라진다.
  - 콜백 + 코루틴: Unity 버전과 상관없이 쓰지만 성공·실패 콜백이 둘로 나뉘고 예외 흐름을 한 곳에서 잡기 어렵다.
- **Consequences**: 매니저 코드는 "받는다 → 보상표를 만든다(검사) → 알린다"만 남는다. 서버 대신 다른 곳에서 받을 때는 구현과 `Awake` 한 줄만 바꾼다. 받는 중에 GameScene을 떠나면 매니저의 `destroyCancellationToken`으로 결과를 버린다.

### ADR-004: 매니저가 직접 받고 `IsRewardsLoaded` + `OnRewardsLoaded`로 알린다 (B안)

- **Context**: 보상표가 없으면 출석 창의 칸과 지급을 그릴 수 없다. 받는 데 시간이 걸리고 실패할 수 있다. `UI_AttendanceButton.Start`는 지금 입장 때 바로 자동 열기를 판단한다.
- **Decision**: `AttendanceManager`가 `Awake`에서 받기를 시작한다. 받아서 검사를 통과하면 `IsRewardsLoaded`를 true로 바꾸고 `OnRewardsLoaded`를 부른다. UI는 `Start`에서 `IsRewardsLoaded`를 먼저 보고, 아직이면 `OnRewardsLoaded`를 구독해 그때 버튼 활성화·`RedDot`·자동 열기를 한 번 한다.
- **Alternatives**:
  - A안, 로딩 단계(씬이나 UseCase)가 먼저 받고 GameScene에 넘기기: 매니저가 늘 보상표를 가진 상태로 시작해 UI 분기가 없지만, 씬 흐름과 LoginScene이 바뀌고 연습 범위를 넘는다.
  - UI가 `Update`에서 `IsRewardsLoaded`를 매 프레임 보기: 구현은 쉽지만 UI는 `Update`로 갱신하지 않는다는 규칙을 어긴다.
- **Consequences**: 보상표를 읽는 모든 곳(`UI_AttendanceButton`, `ClaimAttendanceUseCase.CanExecute`)이 `IsRewardsLoaded`를 먼저 본다. 출석 창은 버튼과 자동 열기로만 열리므로 받기 전에는 열리지 않는다. 받기가 `Start`보다 먼저 끝나는 경우와 나중에 끝나는 경우를 모두 처리해야 한다.

### ADR-005: 받기 전·실패 때는 출석 버튼만 비활성화하고 다시 받지 않는다

- **Context**: 실패 원인은 네트워크, 서버, CSV 형식, 규칙 위반으로 여럿이다. 플레이어에게 보여 줄 문구는 정하지 않았다.
- **Decision**: 모든 실패를 하나로 다룬다. 매니저가 예외를 잡아 `Debug.LogError`로 원인을 남기고, `IsRewardsLoaded`는 false인 채 `OnRewardsLoaded`를 부르지 않는다. 화면은 `AttendanceButton` 비활성화, `RedDot` 끔뿐이다. 다시 받지 않는다. 기다리는 시간은 10초다.
- **Alternatives**:
  - 앱 복귀 때 다시 받기 / 자동 재시도: 일시적 네트워크 오류에서 회복되지만, 받는 중 상태와 중복 받기를 다뤄야 한다. 범위 밖으로 정했다.
  - 실패하면 SO 보상표로 대체: 게임은 이어지지만 서버와 다른 보상이 지급될 수 있고, SO를 지우기로 한 결정과 맞지 않는다.
- **Consequences**: 실패하면 그 판에서는 출석을 받을 수 없다. 기록이 바뀌지 않으므로 다음 실행에서 받으면 손해는 없다(누적형). 원인은 Console로만 알 수 있다.

### ADR-006: SO는 Play 확인 뒤 별도 커밋으로 지우고, `DayCount`는 Domain으로 옮긴다

- **Context**: `AttendanceRewardTableSO.DayCount`를 `Attendance`, `AttendanceManager`, `UI_AttendancePopup`이 쓴다. SO를 바로 지우면 서버 받기가 Play에서 확인되기 전에 되돌릴 곳이 사라진다.
- **Decision**: 서버 전환 이슈에서 `DayCount`를 Domain의 보상표 쪽으로 옮기고 매니저는 SO를 읽지 않게 한다. SO 클래스, `.asset`, SO 전용 테스트(`AttendanceRewardTableTests`)는 Play 확인이 끝난 뒤 별도 커밋으로 지운다. 그때 `AttendanceReward`의 직렬화 필드도 정리한다.
- **Alternatives**:
  - 전환과 삭제를 한 커밋에: 커밋이 하나 줄지만 Play에서 문제가 나왔을 때 되돌리기가 크다.
- **Consequences**: 전환 커밋과 삭제 커밋 사이에는 쓰지 않는 SO가 남는다. 삭제 커밋 뒤 GameScene의 `AttendanceManager`에 남은 `_rewardTable` 직렬화 값은 Unity가 버린다.

## 4. Out of Scope

- 실패 문구·로딩 표시, 다시 받기 버튼, 자동 재시도
- 보상표 캐시
- 출석 기록의 서버 저장과 서버 시각
- 업그레이드·피버·룰렛 기획 값의 서버 전환
- 서버 쪽 구현
- 출석 규칙·저장·화면 흐름 변경 (기존 [../attendance/spec-fixed.md](../attendance/spec-fixed.md) 그대로)

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 보상표 | 1~7일차 보상 종류와 양. 이제 서버 CSV에서 받는다. | `IAttendanceRewardRepository`, Domain 보상표 |
| 보상 | N일차에 받는 재화 종류와 양. 도메인 값이다. | `AttendanceReward` |
| CSV 줄 그릇 | CSV 한 줄을 그대로 담는 Repository 전용 클래스. | `AttendanceRewardRow` |
| 형식 오류 | CSV로 읽을 수 없는 것. 헤더 칸 없음, 칸 모자람, 변환 실패. Repository가 막는다. | CsvHelper 예외 |
| 규칙 위반 | 읽었지만 7줄·day·양·재화 종류 규칙을 어기는 것. Domain이 막는다. | |
| 받기 전 | 매니저가 보상표를 아직 받지 못했거나 실패한 상태. | `IsRewardsLoaded == false` |
| 받은 뒤 | 보상표를 받고 규칙 검사까지 통과한 상태. | `IsRewardsLoaded == true`, `OnRewardsLoaded` |
