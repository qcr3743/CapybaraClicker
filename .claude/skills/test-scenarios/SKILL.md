---
name: test-scenarios
description: issues.md의 이슈 하나를 구현하기 전에 클래스·메서드·프로퍼티 시그니처를 먼저 정하고, 그 시그니처와 완료 조건으로 정상·경계·예외 테스트 시나리오를 뽑아 docs/features/{기능}/issue-{N}.md에 적는다. "/test-scenarios fever 1", "피버 이슈 1 시그니처 정하기", "테스트 시나리오 뽑기", "구현 전에 테스트 케이스 정리"처럼 이슈 구현을 시작하기 전에 쓴다. 다음 단계에서 이 시나리오를 실패하는 테스트로 바꾼다.
---

# test-scenarios

`docs/features/{기능}/issues.md`의 이슈 하나를 받아, 구현 전에 **시그니처**와 **테스트 시나리오**를 `docs/features/{기능}/issue-{N}.md`에 적는다. 이 Skill의 결과는 문서뿐이다. 다음 단계에서 이 시나리오를 실패하는 EditMode 테스트로 바꾼다.

입력: 기능 이름과 이슈 번호 `$ARGUMENTS` (예: `/test-scenarios fever 1`). 기능 이름을 먼저 쓴다. 기능 이름은 `docs/features/` 아래 폴더 이름이다.

## 원칙

- **코드는 쓰지 않는다.** 구현 코드도, 테스트 코드도 쓰지 않는다. 스크립트·씬·프리팹을 만들거나 고치지 않는다. 시그니처는 문서에 선언만 적는다(본문 없는 C# 선언 또는 표).
- **멈춤 지점 두 곳에서는 반드시 멈추고 답을 기다린다.** ⏸ 시그니처 승인, ⏸ 시나리오 승인. 승인 전에는 다음 단계로 넘어가지 않는다. 멈출 때는 보여 줄 내용과 확인할 것을 메시지로 적고 턴을 끝낸다. 사람이 읽고 고쳐 달라고 할 수 있어야 하므로 선택지 질문 도구로 대신하지 않는다.
- **실제 코드를 근거로 쓴다.** 이미 있는 클래스·메서드·폴더 이름은 파일을 열어 확인한 것만 적는다. 이슈나 PRD의 이름과 실제 코드가 다르면 실제 코드를 따르고 차이를 알린다.
- **기존 패턴을 따른다.** 아래 "따를 패턴"을 먼저 읽고 같은 모양으로 정한다.
- **이슈 범위만 다룬다.** 이번 이슈의 설명과 완료 조건에 필요한 시그니처만 정한다. 뒤 이슈에서 쓸 메서드를 미리 만들지 않는다. 뒤 이슈 것이 필요해 보이면 적지 않고 메시지로 알린다.
- **원본은 하나다.** 규칙·수치는 `spec-fixed.md`가 원본이다. issue-{N}.md에 표를 복사하지 않고 "spec-fixed.md의 '보상' 절"처럼 가리킨다.
- 대답과 문서는 한국어로, 문장은 "~한다"체로 쓴다.

## 따를 패턴

업그레이드 도메인이 기준이다. 시그니처를 정하기 전에 열어 본다.

| 패턴 | 파일 | 따를 점 |
| --- | --- | --- |
| 엔티티 `Upgrade` | `Assets/01_Script/Outgame/Upgrade/4.Domain/Upgrade.cs` | 생성자에서 범위를 검사하고 예외를 던진다(`ArgumentNullException`, `ArgumentException`, `ArgumentOutOfRangeException`, 메시지에 무엇이 잘못됐는지 적음). 상태는 자기 메서드로만 바꾸고, 바꿀 수 없을 때는 예외 대신 `bool Try…()`로 `false`를 돌려준다. 계산 값은 저장하지 않고 프로퍼티로 계산한다. 구별 키로 `IEquatable<T>`를 구현한다. |
| 읽기 전용 인터페이스 `IReadOnlyUpgrade` | `Assets/01_Script/Outgame/Upgrade/4.Domain/IReadOnlyUpgrade.cs` | 엔티티를 밖으로 내보낼 때는 `get`만 있는 `IReadOnly<엔티티>`로 내보낸다. |
| 기획 값 테이블 `UpgradeSpecTableSO` | `Assets/01_Script/Outgame/Upgrade/4.Domain/UpgradeSpecTableSO.cs` | 이름 끝에 `SO`를 붙인다. `[SerializeField] private List<T> _xxx`와 `IReadOnlyList<T>` 프로퍼티. `[CreateAssetMenu(menuName = "CapybaraClicker/…")]`. 에셋은 `Assets/07_Data`. |
| 그 밖 | `UpgradeSpec.cs`, `IUpgradeRepository.cs`, `UpgradeManager.cs`, `PurchaseUpgradeUseCase.cs`, `PlayerPrefsUpgradeRepository.cs` | 저장소는 키별 `Load`·`Save`만, 유스케이스는 `CanExecute`·`Execute`, 매니저는 `SingletonBehaviour<T>` + `event Action`. |

계층·폴더·참조 방향은 `.claude/rules/outgame.md`(아웃게임·UI) 또는 `.claude/rules/ingame.md`(인게임)를 따른다. 기존 테스트 모양은 `Assets/01_Script/Tests/Editor/Upgrade/UpgradeTests.cs`를 본다.

## 단계

| 단계 | 하는 일 | 결과 | 멈춤 |
| --- | --- | --- | --- |
| 0 | 이슈 찾기 | — | 막히면 멈춤 |
| 1 | 읽고 시그니처 정하기 | 시그니처 초안 | — |
| 2 | 시그니처 보여 주기 | 대화 | ⏸ 시그니처 승인 |
| 3 | 시그니처 적기 | `issue-{N}.md` 위쪽 | — |
| 4 | 시나리오 뽑기 | 시나리오 초안 | — |
| 5 | 시나리오 적기 | `issue-{N}.md` 아래쪽 | — |
| 6 | 완료 조건과 대조 | 시나리오 보완, 「Play로 확인」 옮기기 | — |
| 7 | 시나리오 보여 주기 | 대화 | ⏸ 시나리오 승인 |

### 0. 이슈 찾기

1. `$ARGUMENTS`에서 기능 이름과 이슈 번호 N을 읽는다. 첫 단어가 기능 이름, 그다음이 번호다(예: `fever 1`). 번호가 없으면 멈추고 번호를 묻는다.
2. 기능을 정한다.
   - 기능 이름이 있으면 `docs/features/{기능}/`을 쓴다. 그 폴더가 없으면 멈추고 `docs/features/` 아래 폴더 목록을 보여 준다.
   - 기능 이름 없이 번호만 있으면 `docs/features/` 아래 폴더가 하나일 때만 그 폴더를 쓴다. 둘 이상이면 멈추고 폴더 목록을 보여 주며 `/test-scenarios fever 1`처럼 기능 이름을 붙여 다시 부르라고 알린다. 어느 기능인지 짐작하지 않는다.
3. `docs/features/{기능}/issues.md`가 없으면 멈추고 `feature-planner`로 이슈를 먼저 만들라고 알린다.
4. issues.md에 "## 이슈 N."이 없으면 멈추고 알린다.
5. `docs/features/{기능}/issue-{N}.md`가 이미 있으면 내용을 보여 주고, 이어서 할지 새로 쓸지 묻는다. 덮어쓰지 않는다.
6. 이후 단계의 `issues.md`, `issue-{N}.md`, `prd.md`, `spec-fixed.md`는 모두 이 `docs/features/{기능}/` 폴더의 것이다. 멈춤 지점 메시지의 첫 줄에 기능과 이슈(예: `fever 이슈 1`)를 적는다.

### 1. 읽고 시그니처 정하기

읽을 것:

- issues.md의 이슈 N 전체(설명, 완료 조건)와 앞 이슈들(이미 만들었어야 할 것)
- 같은 폴더의 `prd.md`(ADR, 용어), `spec-fixed.md`(규칙·수치·프리팹 이름)
- 지금 코드: 이 기능의 `Assets/01_Script/Outgame/<도메인>/`, `Assets/01_Script/UI/<도메인>/`, 관련 인게임 코드, `Assets/01_Script/Tests/Editor/<도메인>/`. 앞 이슈에서 이미 만든 타입은 새로 정하지 않고 더할 것만 정한다.
- 위 "따를 패턴"의 파일

정할 것(타입마다):

- **파일 자리**: `Assets/01_Script/...` 전체 경로와 계층 폴더(`4.Domain` 등). 새 파일인지, 기존 파일에 더하는지.
- **선언**: 클래스·인터페이스·struct·enum 이름, 상속·구현하는 것.
- **멤버**: 생성자, 메서드, 프로퍼티, 이벤트의 이름, 매개변수 이름과 타입, 반환 타입, 접근 제한자. 무엇을 하는지 한 줄.
- **실패하는 경우**: 어떤 입력·상태일 때 무엇을 돌려주는지(`false`, `null`, 기본값) 또는 어떤 예외를 던지는지(예외 타입과 어떤 매개변수 때문인지). 실패가 없는 멤버는 "없음"이라고 적는다.
- **테스트 대상 여부**: EditMode 테스트로 부를 수 있는 것(Domain, UseCase, 일반 클래스)과 Play로만 확인할 것(MonoBehaviour UI, 씬 연결)을 구분한다. 시간처럼 테스트에서 바꿔야 하는 값은 매개변수로 받게 한다(예: `CanClaim(DateTime today)`).

구현 본문은 정하지 않는다. 계산식이 필요하면 spec-fixed.md나 prd.md의 절을 가리킨다.

### 2. 시그니처 보여 주기 ⏸

메시지로 보여 준다:

- 타입별로 파일 자리와 본문 없는 C# 선언(코드 블록), 그 아래 실패하는 경우 표
- 기존 패턴과 다르게 정한 곳이 있으면 그 이유
- 이슈·PRD와 실제 코드가 달랐던 곳
- 사람이 정해야 할 것(이름 후보, 예외로 막을지 `false`로 돌려줄지 등)이 있으면 선택지와 추천

그리고 승인을 받을 때까지 멈춘다. 고쳐 달라고 하면 고친 시그니처를 다시 보여 주고 다시 멈춘다.

### 3. 시그니처 적기

승인된 시그니처를 `docs/features/{기능}/issue-{N}.md` 위쪽에 적는다. 문서 모양은 아래 "issue-{N}.md 모양"을 따른다.

### 4. 시나리오 뽑기

시그니처의 멤버마다 시나리오를 뽑는다. EditMode 테스트로 부를 수 있는 멤버만 대상이다.

- 세 갈래로 나눈다.
  - **정상**: 규칙대로 쓰는 보통 입력
  - **경계**: 범위의 양 끝과 바로 바깥 안쪽(0, 최대값, 최대값−1, 7일차→1일차, 어제·오늘·내일 같은 날짜 경계, 빈 목록)
  - **예외**: 1단계 "실패하는 경우"마다 하나 이상. 예외 타입이나 돌려주는 값을 기대 동작에 적는다.
- 한 시나리오에는 확인하는 것 하나만 둔다.
- 형식은 한 줄이다:

  ```
  - [ ] [정상] 대상 — 조건이면 기대 동작이다
  ```

  - 태그는 `[정상]`, `[경계]`, `[예외]` 셋뿐이다.
  - 대상은 시그니처의 이름 그대로 쓴다(예: `Attendance.CanClaim`, `AttendanceRewardTableSO.Validate`).
  - 예: `- [ ] [예외] Attendance 생성자 — 받은 칸 수가 8이면 ArgumentOutOfRangeException을 던진다`
- 수치는 spec-fixed.md의 값을 쓰되 표를 복사하지 않는다.
- 테스트 코드, 테스트 메서드 이름, 준비 코드는 쓰지 않는다.

### 5. 시나리오 적기

뽑은 시나리오를 `issue-{N}.md` 아래쪽 "테스트 시나리오" 절에 대상별로 묶어 적는다. 절 맨 위에 "테스트 파일" 줄로 테스트 파일 경로를 적는다. 폴더는 issues.md 머리말의 테스트 폴더(예: `Assets/01_Script/Tests/Editor/Attendance`)를 쓰고, 파일 이름은 `<대상 타입>Tests.cs`로 한다. 대상 타입이 여럿이어도 한 도메인 규칙이면 파일 하나로 묶을 수 있으며, 여러 파일이면 파일마다 어느 대상인지 적는다. 다음 단계(`tdd-red`)가 이 줄을 읽는다.

### 6. 완료 조건과 대조

issues.md 이슈 N의 완료 조건과 시나리오를 하나씩 맞춰 본다.

1. **「EditMode 테스트」 완료 조건**: 조건마다 그것을 확인하는 시나리오가 있는지 본다. 없으면 시나리오를 더한다. issue-{N}.md의 "완료 조건 대조" 표에 완료 조건 → 시나리오를 적는다.
   - 완료 조건이 시그니처로는 확인할 수 없으면(필요한 멤버가 없으면) 시나리오를 지어내지 않고, 시그니처가 빠졌다고 7단계 메시지에 적는다. 시그니처를 고치면 2단계로 돌아가 다시 승인을 받는다.
2. **「Play로 확인」 완료 조건**: 시나리오로 만들지 않는다. issue-{N}.md의 "Play로 확인" 절에 체크박스로 그대로 옮겨 적는다.
3. 완료 조건에 없는데 더한 시나리오(경계·예외)는 표에 "완료 조건 밖"으로 표시한다. 지우지 않는다.

### 7. 시나리오 보여 주기 ⏸

메시지로 보여 준다:

- 정상·경계·예외 개수
- 시나리오 목록(issue-{N}.md에 적은 것)
- 6단계에서 더한 시나리오와 그 이유
- 「Play로 확인」으로 옮긴 조건 개수
- 시그니처가 모자라 시나리오로 만들지 못한 완료 조건(있으면)

그리고 승인을 받을 때까지 멈춘다. 승인 전에는 테스트 코드를 쓰지 않는다. 승인되면 "다음 단계는 이 시나리오를 실패하는 테스트로 바꾸는 것"이라고 알리고 끝낸다.

## issue-{N}.md 모양

````markdown
# 이슈 N. <issues.md의 이슈 제목>

> 근거 문서: [issues.md](issues.md#이슈-n-...), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

### <타입 이름>

- 파일: `Assets/01_Script/Outgame/<도메인>/4.Domain/<타입>.cs` (새 파일 | 기존 파일에 더함)
- 테스트: EditMode | Play로 확인

```csharp
// 본문 없는 선언
public class Xxx : IReadOnlyXxx, IEquatable<Xxx>
{
    public Xxx(int count, DateTime? lastClaimDate);
    public bool CanClaim(DateTime today);
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| 생성자 | `count`가 0~7 밖 | `ArgumentOutOfRangeException` |
| `CanClaim` | 없음 | — |

## 테스트 시나리오

- 테스트 파일: `Assets/01_Script/Tests/Editor/<도메인>/<대상 타입>Tests.cs`

### <대상>

- [ ] [정상] ...
- [ ] [경계] ...
- [ ] [예외] ...

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| Given ... / When ... / Then ... | `[정상] 대상 — ...` |
| 완료 조건 밖 | `[경계] 대상 — ...` |

## Play로 확인

- [ ] Given ... / When ... / Then ...
````

## 하지 않는 것

- 구현 코드, 테스트 코드, `.cs`·`.asmdef`·씬·프리팹 파일 만들기
- issues.md·prd.md·spec-fixed.md 고치기(어긋남을 찾으면 메시지로 알리기만 한다)
- 승인 없이 다음 단계로 넘어가기
- 커밋(사람이 요청할 때만 한다)
