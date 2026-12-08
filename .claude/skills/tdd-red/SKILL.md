---
name: tdd-red
description: test-scenarios로 승인된 docs/features/{기능}/issue-{N}.md의 시그니처와 테스트 시나리오를, 시그니처대로 만든 빈 껍데기(stub)와 실패하는 NUnit EditMode 테스트로 바꾼다. EditMode 테스트를 돌려 새 테스트가 모두 NotImplementedException으로 실패하고 기존 테스트는 통과하는지 확인한다. "/tdd-red fever 1", "피버 이슈 1 실패하는 테스트 만들기", "시나리오를 테스트로", "TDD Red 단계"처럼 시나리오 승인 뒤 구현 전에 쓴다.
---

# tdd-red

`docs/features/{기능}/issue-{N}.md`의 **승인된 시그니처와 시나리오**를 실패하는 테스트로 바꾼다. TDD의 Red 단계다. 구현은 다음 단계에서 한다.

입력: 기능 이름과 이슈 번호 `$ARGUMENTS` (예: `/tdd-red fever 1`). 기능 이름을 먼저 쓴다. 기능 이름은 `docs/features/` 아래 폴더 이름이다.

## 원칙

- **테스트 파일과 stub만 만든다.** stub에 구현을 넣지 않는다. 씬·프리팹·에셋(`.asset`, `.asmdef` 등)은 만들지 않는다. issue-{N}.md·issues.md·prd.md·spec-fixed.md도 고치지 않는다.
- **문서가 원본이다.** 시그니처의 이름·매개변수·반환 타입·파일 자리를 바꾸지 않는다. 테스트를 쓰다가 시그니처가 모자라거나 틀린 것을 찾으면 멈추고 알린다. 시그니처를 고치는 일은 `test-scenarios`로 돌아가 승인을 다시 받는다.
- **시나리오 하나 = 테스트 메서드 하나.** 여러 시나리오를 `[TestCase]`로 합치지 않는다. 결과 개수를 시나리오 개수와 맞추기 위해서다. 시나리오에 없는 테스트는 더하지 않는다.
- **새 테스트는 "구현이 없어서"만 실패해야 한다.** 컴파일 오류, 준비 코드의 실수, 잘못된 기대값으로 실패하면 Red가 아니다.
- 코드는 `CLAUDE.md`의 코드 규칙을 따른다(공백 4칸, 중괄호 새 줄, `[SerializeField] private _camelCase`, 한국어 주석).
- 대답은 한국어로 한다. 커밋은 사람이 요청할 때만 한다.

## 단계

| 단계 | 하는 일 | 결과 |
| --- | --- | --- |
| 0 | 문서 찾기와 확인 | — (막히면 멈춤) |
| 1 | 시그니처와 시나리오 읽기 | stub 목록, 테스트 목록 |
| 2 | stub 만들기 | 시그니처대로 된 `.cs` |
| 3 | 시나리오를 테스트로 | 테스트 파일 |
| 4 | EditMode 테스트 돌리기 | 실패 이유 확인, 고치기 |
| 5 | 결과 알리기 | 「새 테스트 N개 중 N개 실패, 기존 테스트 N개 통과」 |

### 0. 문서 찾기와 확인

1. `$ARGUMENTS`에서 기능 이름과 이슈 번호 N을 읽는다. 첫 단어가 기능 이름, 그다음이 번호다(예: `fever 1`). 번호가 없으면 멈추고 묻는다.
2. 기능을 정한다.
   - 기능 이름이 있으면 `docs/features/{기능}/`을 쓴다. 그 폴더가 없으면 멈추고 `docs/features/` 아래 폴더 목록을 보여 준다.
   - 기능 이름 없이 번호만 있으면 `docs/features/` 아래 폴더가 하나일 때만 그 폴더를 쓴다. 둘 이상이면 멈추고 폴더 목록을 보여 주며 `/tdd-red fever 1`처럼 기능 이름을 붙여 다시 부르라고 알린다. 어느 기능인지 짐작하지 않는다. 다른 기능 폴더에 같은 번호의 `issue-{N}.md`가 있어도 그것을 쓰지 않는다.
   - `docs/features/{기능}/issue-{N}.md`가 없으면 멈추고 `test-scenarios {기능} N`을 먼저 하라고 알린다.
   - 이후 단계의 `issue-{N}.md`, `issues.md`, `spec-fixed.md`는 모두 이 폴더의 것이다. 결과 첫 줄 위에 기능과 이슈(예: `fever 이슈 1`)를 적는다.
3. issue-{N}.md에 "시그니처"와 "테스트 시나리오" 절이 모두 있는지 본다. 없으면 멈춘다.
4. 테스트 파일 자리를 정한다. issue-{N}.md에 적힌 "테스트 파일"을 쓴다. 적혀 있지 않으면 issues.md 머리말의 테스트 폴더(예: `Assets/01_Script/Tests/Editor/Attendance`)에 `<대상 타입>Tests.cs`로 정하고, 정한 자리를 결과에 알린다.
5. 시그니처의 파일이 이미 있으면 덮어쓰지 않는다. 시그니처와 비교해 모자란 멤버만 더하고, 이미 구현이 있는 멤버는 건드리지 않는다. 이미 있는 멤버의 시그니처가 문서와 다르면 멈추고 알린다.

### 1. 시그니처와 시나리오 읽기

- 시그니처 절에서 타입마다 파일 자리, 선언, 멤버, "테스트: EditMode | Play로 확인"을 읽는다.
- 테스트 시나리오 절에서 `- [ ] [태그] 대상 — 조건이면 기대 동작이다` 줄을 모두 읽는다. 이 줄 수가 "새 테스트 N개"다.
- 「Play로 확인」 절은 테스트로 만들지 않는다.
- 비슷한 테스트가 어떻게 생겼는지 `Assets/01_Script/Tests/Editor`의 기존 테스트(예: `Upgrade/UpgradeTests.cs`)를 연다.

### 2. stub 만들기

**테스트가 참조하는 타입만** 만든다. 보통 "테스트: EditMode"인 타입과, 그 타입이 쓰는 타입이다. "Play로 확인"인 MonoBehaviour(매니저, UI)는 테스트가 참조하지 않으면 만들지 않는다. 그 파일들은 구현 단계에서 만든다.

stub은 시그니처를 그대로 옮긴다.

- 선언, 상속·구현, `[Serializable]`·`[CreateAssetMenu]` 같은 특성, `const`, `[SerializeField] private` 필드와 그 초기값은 시그니처대로 둔다. 테스트가 `JsonUtility`로 값을 채우려면 필드 이름이 문서와 같아야 한다.
- 메서드·생성자·프로퍼티 getter의 본문에는 `throw new NotImplementedException();`만 둔다. 다른 줄은 넣지 않는다.

  ```csharp
  public IReadOnlyList<AttendanceReward> Rewards => throw new NotImplementedException();

  public void Validate()
  {
      throw new NotImplementedException();
  }
  ```

- 클래스 위에 무엇을 하는 클래스인지 한국어 주석 한 줄을 단다(시그니처의 설명을 옮긴다).
- 파일 자리는 시그니처의 경로다. 폴더가 없으면 만든다. `.meta`는 Unity가 만든다(손으로 만들지 않는다).

### 3. 시나리오를 테스트로

- **자리**: 0단계에서 정한 테스트 파일. 클래스 이름은 파일 이름과 같고, 클래스 위에 무엇을 확인하는 테스트인지 한국어 주석 한 줄을 단다.
- **이름**: 시나리오의 「조건이면 기대 동작이다」를 밑줄로 이은 한국어 메서드 이름이다. 기존 테스트(`레벨_0의_비용은_기본_비용이다`)처럼 쓴다.
  - 예: `- [ ] [경계] AttendanceRewardTableSO.Validate — 6줄이면 InvalidOperationException을 던진다` → `6줄이면_InvalidOperationException을_던진다`
  - 숫자로 시작해도 C#에서 메서드 이름이 될 수 없으므로 그때는 대상 이름을 앞에 붙인다: `Validate는_6줄이면_InvalidOperationException을_던진다`.
  - 마침표, 괄호, 쉼표, 따옴표, `-`처럼 이름에 쓸 수 없는 글자는 빼거나 말로 바꾼다(`-10` → `마이너스_10`). 같은 이름이 둘 생기면 대상 이름을 앞에 붙여 구별한다.
- **본문**: `// 준비:`, `// 실행:`, `// 확인:` 주석을 단다. 예외를 확인할 때는 기존 테스트처럼 `// 준비와 실행:` 뒤 `TestDelegate`를 만들고 `// 확인:`에서 `Assert.Throws<T>`를 쓴다.
- **기대값**: 시나리오의 기대 동작만 확인한다(단언 하나가 기본). 수치는 issue-{N}.md가 가리키는 spec-fixed.md 절에서 가져온다.
- **준비 코드**:
  - Inspector용 private 필드만 있는 `[Serializable]` 클래스는 `JsonUtility.FromJson`으로 만든다(`UpgradeTests.CreateSpec`처럼). ScriptableObject는 `ScriptableObject.CreateInstance<T>()` 뒤 `JsonUtility.FromJsonOverwrite`로 채우고, 테스트 끝에 `Object.DestroyImmediate`로 지운다(`[TearDown]` 가능).
  - JSON으로 넣을 수 없는 값(NaN, 무한대 등)은 `UnityEditor.SerializedObject`로 넣는다. 리플렉션은 그것으로도 안 될 때만 쓴다.
  - 여러 테스트가 같은 준비를 하면 `private static` 도우미 메서드로 뺀다. 도우미는 한 단계까지만 만든다.
  - 준비 코드는 stub을 부르지 않아야 한다. 준비에서 `NotImplementedException`이 나면 "구현이 없어서"가 아니라 테스트가 잘못된 것이다(예: 준비에서 `Rewards`를 읽지 않는다).

### 4. EditMode 테스트 돌리기

Unity Editor가 열려 있으면 Unity Editor MCP로 돌린다(`unity:unity-cli` Skill 참고).

1. 스크립트를 다시 컴파일하고(`recompile` → `recompile_status`가 `completed`), `console status`로 컴파일 실패가 없는지 본다. 컴파일 오류가 있으면 `console get`으로 읽고 고친 뒤 다시 컴파일한다.
2. `test run`으로 **EditMode 테스트 전체**를 돌리고 `test status`로 끝날 때까지 기다려 결과를 읽는다.
3. 결과를 나눠 본다.

| 결과 | 판단 | 할 일 |
| --- | --- | --- |
| 새 테스트가 `NotImplementedException`으로 실패 | 맞다 (Red) | 그대로 둔다 |
| 새 테스트가 `Assert.Throws<T>`에서 "expected T but was NotImplementedException"으로 실패 | 맞다 (Red) | 그대로 둔다 |
| 새 테스트가 다른 예외(`NullReferenceException`, `ArgumentException` 등)나 단언 실패로 실패 | 틀리다 | 테스트의 준비 코드나 기대값을 고친다. stub에 구현을 넣어 맞추지 않는다 |
| 새 테스트가 처음부터 통과 | 확인 필요 | 왜 통과하는지 찾아 결과에 알린다(이미 구현된 멤버, stub을 부르지 않는 테스트, 너무 약한 단언 등). 테스트가 잘못됐으면 고치고, 이미 구현이 있어서면 그대로 둔다 |
| 기존 테스트가 실패 | 틀리다 | 이번에 만든 파일이 원인인지 본다. 원인이면 고친다. 이번 변경과 상관없이 원래 실패하던 것이면 고치지 않고 알린다 |

4. 고쳤으면 1부터 다시 돌린다. 위 표에서 "틀리다"가 없을 때까지 한다.
5. Unity Editor에 연결할 수 없으면 테스트를 돌리지 못했다고 그대로 알린다. 결과를 지어내지 않는다.

### 5. 결과 알리기

첫 줄에 이 형식으로 적는다.

> 새 테스트 N개 중 N개 실패, 기존 테스트 N개 통과

그 아래:

- 만든 stub 파일과 테스트 파일 경로
- 새 테스트마다 시나리오 → 메서드 이름 → 실패 이유(한 줄씩, 표)
- 처음부터 통과한 테스트와 그 이유(있으면)
- 실패한 기존 테스트와 원인(있으면)
- 시그니처가 모자라 멈춘 곳, 테스트 파일 자리를 직접 정했으면 그 자리(있으면)

마지막에 "다음 단계는 stub을 구현해 이 테스트를 통과시키는 것"이라고 알리고 끝낸다.

## 하지 않는 것

- stub에 구현 넣기, 테스트를 통과시키려고 stub 고치기
- 시나리오에 없는 테스트 더하기, 시나리오를 `[TestCase]`로 합치기
- 테스트가 참조하지 않는 MonoBehaviour(매니저, UI) stub 만들기
- 씬, 프리팹, `.asset`, `.asmdef`, `.meta` 만들기
- issue-{N}.md와 기획 문서 고치기
- 커밋(사람이 요청할 때만 한다)
