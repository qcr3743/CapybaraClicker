# 이슈 3. SO 보상표 지우기

> 근거 문서: [issues.md](issues.md#이슈-3-so-보상표-지우기), [prd.md](prd.md)(ADR-006), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다. 이슈 1·2의 시그니처는 [issue-1.md](issue-1.md), [issue-2.md](issue-2.md)를 따른다.

이번 이슈는 새 타입·새 공개 멤버를 만들지 않는다. SO 보상표(`AttendanceRewardTableSO`)와 그 에셋·테스트를 지우고, SO 때문에 남겨 둔 직렬화 흔적을 정리한다(ADR-006). 동작은 바뀌지 않는다.

지울 것(Unity Editor에서, 각 `.meta` 포함):

- `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs`
- `Assets/07_Data/AttendanceRewardTable.asset`
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`

정리할 문서: [../attendance/spec-fixed.md](../attendance/spec-fixed.md)의 보상표 위치 안내.

## 시그니처

### AttendanceReward

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` (기존 파일을 고침)
- 테스트: EditMode
- 정리할 것: 클래스의 `[Serializable]`, `[SerializeField] private` 필드 `_currencyType`·`_amount`, "SO 직렬화용" 매개변수 없는 생성자, `using UnityEngine;`. 값은 생성자에서 한 번 넣고 읽기만 하는 프로퍼티로 남긴다. `Day` 주석의 "SO에서 읽은 줄은 0"도 지운다.
- 남는 공개 멤버(생성자 하나, `Day`, `CurrencyType`, `Amount`)의 이름·타입은 바뀌지 않는다. 범위 검사는 지금처럼 `AttendanceRewardTable` 생성자가 한다.

```csharp
// 출석 보상 한 줄. 몇 일차인지와 재화 종류·양을 담고 코드에서는 읽기만 한다.
public class AttendanceReward
{
    // day일차 보상을 재화 종류와 양으로 만든다
    public AttendanceReward(int day, CurrencyType currencyType, double amount);

    // 몇 일차 보상인지
    public int Day { get; }

    public CurrencyType CurrencyType { get; }

    public double Amount { get; }
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | 없음 (검사는 `AttendanceRewardTable` 생성자가 한다) | — |
| `Day`, `CurrencyType`, `Amount` | 없음 | — |

### AttendanceManager

- 파일: `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (기존 파일을 고침)
- 테스트: Play로 확인
- 정리할 것: `[SerializeField] private AttendanceRewardTableSO _rewardTable;`와 그 주석. 다른 멤버는 바뀌지 않는다. GameScene에 남은 `_rewardTable` 직렬화 값은 Unity가 버린다(ADR-006 Consequences).

### AttendanceRewardTableSO

- 파일: `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` (지움)
- 테스트: 전용 테스트 `AttendanceRewardTableTests.cs`도 함께 지운다. 코드에 참조가 남지 않는지는 Play로 확인(Console 컴파일)한다.

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTests.cs` (기존 파일)

### AttendanceReward 생성자

- [x] [정상] AttendanceReward 생성자 — day 3, Gold, 3000을 넣으면 Day는 3이다 (이미 동작)
- [x] [정상] AttendanceReward 생성자 — day 3, Gold, 3000을 넣으면 CurrencyType은 Gold다 (이미 동작)
- [x] [정상] AttendanceReward 생성자 — day 3, Gold, 3000을 넣으면 Amount는 3000이다 (이미 동작)

### AttendanceRewardTable 생성자

- [x] [정상] AttendanceRewardTable 생성자 — SO 없이 생성자로 만든 올바른 AttendanceReward 7개를 넣으면 예외를 던지지 않는다 (이미 동작)

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given SO를 지운 프로젝트 / When EditMode 테스트를 모두 돌리면 / Then 이슈 1·2와 기존 출석 테스트가 모두 통과한다. | 시그니처의 멤버로 확인하는 조건이 아니라 지운 뒤 테스트 전체를 다시 돌리는 회귀 조건이다. 위 시나리오는 SO 없이 `AttendanceReward`를 값으로 만드는 경로만 덮고, 조건 자체(삭제 뒤 전체 통과)는 시나리오로 만들 수 없다. 사람이 정해야 한다. |

## Play로 확인

- [x] Given SO를 지운 프로젝트 / When Console을 보면 / Then 컴파일 오류가 없고, 코드에 `AttendanceRewardTableSO` 참조가 남아 있지 않다.
- [x] Given 서버가 켜져 있는 상태 / When GameScene에 들어가 출석 창을 열고 보상을 받으면 / Then 이슈 1과 같게 동작하고, GameScene을 열 때 Missing Script나 직렬화 경고가 없다.

## 자율 루프 STOP

- 단계: 시나리오
- 이유: 유일한 EditMode 완료 조건(SO를 지운 뒤 EditMode 테스트 전체 통과)은 회귀 조건이라 시그니처 멤버로 확인할 수 없고, 시나리오가 4개(모두 이미 동작)로 5개에 못 미친다
- 자세히:
  - 이 이슈는 삭제·정리 작업이라 새 동작이 없다. 이 EditMode 조건을 TDD 시나리오로 다룰지, 「삭제 뒤 전체 테스트 통과」 확인으로만 볼지 사람이 정해야 한다
- 그때까지의 결과: 시나리오 STOP
- 다시 할 때: 조건을 어떻게 다룰지 정한 뒤 해당 단계를 사람이 직접 부르거나, TDD 사이클 없이 삭제·정리 작업으로 맡긴다

## 사람 결정 뒤 진행 결과

사람이 「TDD 없이 바로 진행」으로 정해 Red·Green 없이 삭제·정리를 했다.

- 지움(Unity Editor `AssetDatabase.DeleteAssets`, `.meta` 포함): `AttendanceRewardTableSO.cs`, `Assets/07_Data/AttendanceRewardTable.asset`, `AttendanceRewardTableTests.cs`
- 정리: `AttendanceManager._rewardTable` 필드, `AttendanceReward`의 `[Serializable]`·`[SerializeField]`·매개변수 없는 생성자(읽기 전용 자동 프로퍼티로 남김), GameScene에 남은 `_rewardTable` 직렬화 값(Editor에서 씬을 다시 저장), `docs/features/attendance/spec-fixed.md`의 보상표 위치 안내
- EditMode 테스트: 343개 모두 통과(SO 전용 테스트 14개가 빠져 357 → 343), 컴파일 오류 0
- Play 확인(정리하지 않은 다른 서브에이전트):
  - [x] 컴파일 오류 0, `Assets` 아래 `AttendanceRewardTableSO` 0건
  - [x] 새 계정으로 로그인 → 서버 보상 7칸 표시("+999 젬" … "+70.0K 젬"), 1일차 수령 시 젬 0 → 999, 1일차 완료 표시, 수령 버튼 비활성. GameScene Missing Script 0, 새 오류·경고 0
- 조건 밖에서 본 것: 슬롯 아이콘이 프리팹에 고정되어 보상 종류와 맞지 않는다(Gem 칸에 골드 아이콘 등)
