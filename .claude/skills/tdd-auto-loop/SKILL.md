---
name: tdd-auto-loop
description: docs/features/{기능}/issues.md의 이슈를 CLAUDE.md의 「TDD 이슈 사이클」 순서(시나리오 → Red → Green → 화면 연결과 Play 확인 → 완료 조건 검증 → Refactor → 커밋)로 사람에게 묻지 않고 끝까지 돌린다. 단계마다 서브에이전트를 따로 띄우고 결과는 JSON으로만 받는다. 「Play로 확인」 완료 조건도 사람 대신 Unity Editor의 Play 모드에서 직접 확인하고, 기기 날짜 변경처럼 Editor에서 할 수 없는 것만 사람에게 남긴다. "/tdd-auto-loop fever 2", "/tdd-auto-loop fever 2-5", "이슈 자율 루프"처럼 쓴다.
argument-hint: "[기능] <이슈 번호 | 시작-끝>"
disable-model-invocation: true
---

# tdd-auto-loop

이슈 하나를 「TDD 이슈 사이클」 순서로, 사람의 승인 없이 커밋까지 돌린다. 막히면 묻지 않고 **STOP**한다. 추측해서 넘어가지 않는다.

입력: 기능 이름과 이슈 번호 `$ARGUMENTS`. 기능 이름을 먼저 쓴다. 기능 이름은 `docs/features/` 아래 폴더 이름이다.

- `fever 3`: fever 기능의 이슈 3 하나
- `fever 2-5`: fever 기능의 이슈 2, 3, 4, 5를 차례로. 한 이슈가 STOP이면 거기서 멈추고 뒤 이슈는 돌리지 않는다. 범위는 한 기능 안에서만 돈다.
- 기능 이름 없이 번호만 주면(`3`, `2-5`) `docs/features/` 아래 폴더가 하나일 때만 그 폴더를 쓴다. 둘 이상이면 STOP한다(reason: `기능 이름이 없음: <폴더 목록>`). 짐작하지 않는다.
- 기능 이름에 맞는 폴더가 없으면 STOP한다(reason: `기능 폴더 없음: <이름>, 있는 폴더: <목록>`).

## 원칙

- **사람에게 묻지 않는다.** 하위 Skill의 ⏸ 승인은 스스로 통과한다. 모호하면 STOP한다.
- **이 세션은 코드 본문을 보지 않는다.** `.cs` 파일을 Read·Grep·cat으로 열지 않는다. 코드는 서브에이전트만 본다. 이 세션이 보는 것은 서브에이전트의 JSON, `git status`·`git diff --name-only`·`git hash-object` 같은 파일 이름·해시 수준의 출력, `docs/`의 문서뿐이다.
- **단계마다 서브에이전트를 따로 띄운다.** Task 도구(Agent 도구)로 띄우고, 앞 단계의 대화를 넘기지 않는다. 필요한 것(기능, 이슈 번호, 앞 단계 JSON의 값)만 요청에 적는다. `run_in_background: false`로 띄워 결과를 기다린다.
- **하위 Skill과 에이전트에는 늘 기능 이름을 넘긴다.** 0단계에서 정한 기능 이름을 모든 서브에이전트 요청에 적는다. 하위 Skill의 입력은 `{기능} N`(예: `fever 2`), `ac-verifier`의 입력은 `{기능} 이슈 N`(예: `fever 이슈 2`)이다. 사용자가 번호만 줘서 0단계가 기능을 정한 경우에도 정한 이름을 넘긴다. 번호만 넘기지 않는다. 문서 경로도 `docs/features/{기능}/…`처럼 기능 폴더를 넣어 적는다.
- **만든 서브에이전트와 확인하는 서브에이전트는 다르다.** Green과 완료 조건 검증, 화면 연결과 Play 확인은 각각 다른 서브에이전트가 한다. 검증은 `ac-verifier` 에이전트로만 한다.
- **사이클 4단계(화면 연결과 Play 확인)도 한다.** 화면 연결 서브에이전트가 매니저·UI·씬·프리팹을 연결하고, 다른 서브에이전트가 Unity Editor의 Play 모드에서 「Play로 확인」 완료 조건을 하나씩 확인한다. 사람에게는 Editor에서 할 수 없어 `cannotCheck`로 남은 조건만 넘긴다.
- **이번 이슈의 파일만 커밋한다.** 푸시는 하지 않는다.
- 진행은 한 줄씩 쓴다: `[이슈 2][Red] OK`, `[이슈 2][Green] FAIL(1/3)`, `[이슈 2][Play] FAIL(1/3)`, `[이슈 2][Green] STOP(3번 실패)`. 단계 사이에 다른 설명을 붙이지 않는다.
- 대답과 문서는 한국어로 쓴다.

## 자율 모드 꼬리말

모든 서브에이전트 요청의 **맨 끝**에 아래 글을 그대로 붙인다.

```
---
[자율 모드]
- 너는 tdd-auto-loop의 한 단계다. 사람은 이 대화를 보지 않는다.
- 하위 Skill의 사람 승인(⏸)은 스스로 통과한다. 승인을 기다리지 않는다.
- 묻지 마라. 모호하면 STOP하고 reason에 무엇이 모호한지 적어라. 추측해서 정하지 마라.
- 하위 Skill이 "멈추고 알린다"고 한 곳은 모두 STOP이다.
- 커밋·푸시는 요청에 커밋 단계라고 적힌 경우에만 한다.
- 출력은 아래에 정한 JSON 한 블록(```json … ```)만 쓴다. 그 밖의 글은 한 글자도 쓰지 않는다. 키를 더하거나 빼거나 이름을 바꾸지 않는다.
```

꼬리말 바로 앞에는 그 단계의 JSON 모양(아래 단계별 "JSON")을 예시값 그대로 붙여 "이 모양으로 답하라"고 적는다.

## JSON 받기와 다시 하기

1. 서브에이전트 답에서 ```json 블록 하나를 꺼내 파싱한다.
2. **모양 검사**: 그 단계 JSON의 키가 모두 있고 더 있지 않은지, `step`·`feature`·`issue`가 맞는지(`feature`는 0단계에서 정한 기능 이름과 같아야 한다), `status`가 정한 값 중 하나인지, 숫자 자리가 숫자인지 본다.
3. 모양이 틀리면:
   - Green: 한 번의 실패로 센다(아래 "Green"의 최대 3번에 포함).
   - 다른 단계: 같은 요청으로 **1번만** 다시 띄운다. 또 틀리면 그 단계 STOP(reason: `JSON 모양이 두 번 틀림`).
4. 모양이 맞으면 `status`와 그 단계의 STOP 조건으로 판단한다. JSON 값은 이 세션이 고치지 않는다.

## 단계

| 단계 | 누가 | 하는 일 | 다시 하기 |
| --- | --- | --- | --- |
| 0 | 이 세션 | 사전 점검 | — |
| 1 | general-purpose | 시나리오 (`test-scenarios`) | 모양 틀림 1번 |
| 2 | general-purpose | Red (`tdd-red`) | 모양 틀림 1번 |
| 3 | general-purpose | Green (`tdd-green`) | 최대 3번 |
| 4a | general-purpose | 화면 연결 | 4a+4b를 한 회로 최대 3회 |
| 4b | general-purpose (4a와 다른 서브에이전트) | Play 확인 | (4a와 함께 셈) |
| 5 | `ac-verifier` | 완료 조건 검증 | 모양 틀림 1번 |
| 6 | general-purpose | Refactor (`tdd-refactor`), 필요하면 Play 다시 확인 | 모양 틀림 1번 |
| 7 | 이 세션 | 이슈 결과 절 만들기 | — |
| 8 | general-purpose | 커밋 | 모양 틀림 1번 |

- 1단계에서 `editModeConditions`가 0이면 2·3단계를 건너뛴다(`[이슈 N][Red] SKIP(EditMode 완료 조건 없음)`). 4단계는 그대로 한다.
- 1단계에서 `playConditions`가 비어 있으면 4b를 건너뛴다(`[이슈 N][Play] SKIP(Play로 확인 완료 조건 없음)`). 4a는 이슈 설명·시그니처에 화면 쪽 일이 있으면 한다. 없으면 4a도 건너뛴다(`[이슈 N][연결] SKIP(연결할 것 없음)`).
- 6단계(Refactor)는 3·4a단계에서 바뀐 `.cs`가 하나도 없을 때만 건너뛴다.

### 0. 사전 점검 (이 세션)

1. `$ARGUMENTS`에서 기능 이름(있으면)과 이슈 번호 또는 범위를 읽는다. 숫자가 없거나 `5-2`처럼 거꾸로면 STOP.
2. 기능을 정한다(위 "입력" 참고). 정할 수 없으면 STOP. 이후 모든 단계는 이 기능 이름 하나로 돈다.
3. `docs/features/{기능}/issues.md`에 `## 이슈 N.` 절이 있고, 그 절에 완료 조건(「EditMode 테스트」 또는 「Play로 확인」 줄이 하나 이상)이 있는지 본다. 없으면 STOP.
4. `docs/features/{기능}/issue-{N}.md`가 이미 있으면 STOP(reason: `이미 시작한 이슈`). 덮어쓰거나 이어서 하지 않는다. 다른 기능 폴더의 같은 번호 `issue-{N}.md`는 상관없다.
5. `git status --porcelain --untracked-files=no`가 비어 있는지 본다. 추적하는 파일에 커밋하지 않은 변경이 있으면 STOP.
6. 지금 있는 추적되지 않은 파일 목록(`git status --porcelain`의 `??` 줄)을 **시작 전 목록**으로 적어 둔다. 커밋에서 뺀다.
7. Unity Editor가 이 프로젝트를 열고 있는지 `unity recompile --no-banner`로 본다(본문 출력은 읽지 않고 성공 여부만 본다). 연결할 수 없으면 STOP. 화면 연결과 Play 확인에 Editor가 꼭 필요하므로 건너뛰지 않는다.

범위를 돌릴 때는 이슈마다 0단계를 다시 한다. 앞 이슈가 커밋되었으므로 5번을 통과해야 한다.

### 1. 시나리오

**요청에 적을 것**: 기능, 이슈 번호 N, 아래 지시, JSON 모양, 꼬리말.

- `.claude/skills/test-scenarios/SKILL.md`를 읽고 그대로 따른다. 입력은 `{기능} N`이다(예: `fever 2`). 기능 이름을 빼고 번호만 넘기지 않는다.
- ⏸ 시그니처 승인, ⏸ 시나리오 승인은 스스로 통과하고 `issue-{N}.md`를 끝까지 쓴다.
- 이미 있는 코드가 그 시나리오의 동작을 하고 있어 Red에서 처음부터 통과할 시나리오는 줄 끝에 ` (이미 동작)`을 붙인다. 예: `- [ ] [정상] Attendance.CanClaim — 기록이 없으면 true를 돌려준다 (이미 동작)`. 확실하지 않으면 붙이지 않는다.
- 아래면 STOP한다:
  - Skill의 2단계 "사람이 정해야 할 것"(이름 후보, 예외로 막을지 `false`로 돌려줄지 등)이 하나라도 있다
  - 이슈·PRD와 실제 코드가 달라 어느 쪽을 따를지 Skill 규칙으로 정해지지 않는다
  - 「EditMode 테스트」 완료 조건 중 시그니처로 확인할 수 없는 것이 있다(Skill 6단계)
  - EditMode 완료 조건이 있는데 시나리오가 5개보다 적다
- STOP이어도 그때까지 쓴 `issue-{N}.md`는 지우지 않는다.

**JSON**

```json
{
  "step": "scenario",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason": "",
  "issueFile": "docs/features/attendance/issue-2.md",
  "testFiles": ["Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs"],
  "scenarios": { "normal": 3, "boundary": 3, "exception": 2, "total": 8, "alreadyWorking": 1 },
  "editModeConditions": 3,
  "playConditions": ["Given 오늘 받을 칸이 3일차 / When 출석 창을 열면 / Then Slot3만 오늘 표시가 켜진다"]
}
```

- `status`: `"OK"` | `"STOP"`. STOP이면 `reason`에 한 줄로 이유를 쓴다.
- `alreadyWorking`: ` (이미 동작)`을 붙인 시나리오 수.

**이 세션의 STOP 판단**: `status`가 STOP이거나, `editModeConditions > 0`인데 `scenarios.total < 5`.

### 2. Red

**요청에 적을 것**: 기능, N, 1단계 JSON의 `testFiles`와 `scenarios.alreadyWorking`, 아래 지시, JSON 모양, 꼬리말.

- `.claude/skills/tdd-red/SKILL.md`를 읽고 그대로 따른다. 입력은 `{기능} N`이다(예: `fever 2`). 기능 이름을 빼고 번호만 넘기지 않는다.
- 새 테스트의 실패 이유를 셋으로 나눠 센다.
  - `notImplemented`(정상): stub의 `NotImplementedException` 때문에 실패. `Assert.Throws<T>`가 NotImplementedException을 받은 것도 여기다.
  - `notYetDoing`(정상): 이번 이슈 전부터 구현이 있던 멤버가 아직 그 일을 하지 않아 단언이 실패. 단언 메시지가 시나리오의 기대 동작과 맞아야 한다.
  - `other`(STOP): 컴파일 오류, 준비 코드에서 난 예외, 잘못된 Assert(기대값이 시나리오·spec-fixed.md와 다름), 그 밖 전부.
- Skill 4단계의 "틀리다"는 Skill대로 테스트를 고쳐 다시 돌린다. 다 고친 뒤의 마지막 결과로 센다.
- 처음부터 통과한 새 테스트는 그 시나리오 줄에 ` (이미 동작)`이 있으면 `allowed`, 없으면 `unexpected`로 센다. `unexpected`를 통과시키려고 시나리오에 표시를 더하지 않는다.
- 기존 테스트가 이번 변경 때문에 깨졌는데 고칠 수 없으면 STOP.
- Unity Editor에 연결할 수 없거나 테스트를 돌리지 못했으면 STOP. 결과를 지어내지 않는다.

**JSON**

```json
{
  "step": "red",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason": "",
  "newTests": 8,
  "failures": { "notImplemented": 6, "notYetDoing": 1, "other": 0 },
  "passedAtStart": { "allowed": 1, "unexpected": 0 },
  "otherDetails": [],
  "existingTests": { "passed": 42, "failed": 0 },
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs", "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs"]
}
```

- `otherDetails`: `other`와 `unexpected` 테스트마다 `"메서드 이름 :: 이유 한 줄"`.
- `existingTests.failed`: 이번 이슈와 상관없이 원래 실패하던 것만.

**이 세션의 STOP 판단**: `status`가 STOP, `failures.other > 0`, `passedAtStart.unexpected > 0`, `failures.notImplemented + failures.notYetDoing + passedAtStart.allowed != newTests`, `newTests != scenarios.total` 중 하나라도 맞으면 STOP.

**Red가 OK면** 테스트 파일마다 `git hash-object <테스트 파일>`을 적어 둔다(3·4a·6단계에서 테스트를 고쳤는지 본다).

### 3. Green (최대 3번)

**요청에 적을 것**: 기능, N, 몇 번째 시도인지, 앞 시도의 JSON(2번째부터), 아래 지시, JSON 모양, 꼬리말.

- `.claude/skills/tdd-green/SKILL.md`를 읽고 그대로 따른다. 입력은 `{기능} N`이다(예: `fever 2`). 기능 이름을 빼고 번호만 넘기지 않는다.
- Skill 1단계의 "실패 이유가 NotImplementedException이 아니면 멈춘다"에서, 이번 이슈 전부터 구현이 있던 멤버의 단언 실패(Red의 `notYetDoing`)는 멈추지 않고 통과시킬 대상으로 본다.
- 같은 테스트를 5번 고쳐도 실패하면 `FAIL`로 끝낸다(지금 상태를 되돌리지 않는다. 다음 시도가 이어서 한다).
- 테스트 파일을 고쳐야만, 또는 시그니처를 바꿔야만 통과할 수 있다고 보이면 고치지 말고 `STOP`으로 끝낸다.
- `[Ignore]` 등으로 테스트를 건너뛰게 만들지 않는다.

**JSON**

```json
{
  "step": "green",
  "feature": "attendance",
  "issue": 2,
  "attempt": 1,
  "status": "OK",
  "reason": "",
  "failingBefore": 7,
  "failingAfter": 0,
  "needsTestChange": false,
  "existingTests": { "passed": 50, "failed": 0 },
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs", "docs/features/attendance/issue-2.md"]
}
```

- `status`: `"OK"`(이번 이슈 실패 0개, 전에 통과하던 테스트 모두 통과) | `"FAIL"`(아직 실패가 남음) | `"STOP"`(테스트·시그니처를 바꿔야 함, 테스트를 돌릴 수 없음).

**이 세션의 판단**

| 결과 | 할 일 |
| --- | --- |
| `OK`, `failingAfter == 0`, 테스트 파일 해시가 Red 때와 같음 | `[이슈 N][Green] OK` → 4a단계 |
| `OK`인데 해시가 다름 | STOP(`테스트 파일이 바뀜`) |
| `FAIL` 또는 JSON 모양 틀림 | 시도 횟수가 3보다 작으면 새 서브에이전트로 다시. 3번째면 STOP(`3번 실패`) |
| `STOP` 또는 `needsTestChange: true` | 바로 STOP(`테스트를 고쳐야 통과`처럼 reason을 쓴다) |

### 4. 화면 연결과 Play 확인 (4a + 4b, 최대 3회)

4a(연결)와 4b(Play 확인)를 한 회로 센다. 4b가 `FAIL`이면 4b JSON을 넘겨 새 서브에이전트로 4a부터 다시 한다. 3회째도 `FAIL`이면 STOP(`Play 확인 3번 실패`).

#### 4a. 화면 연결

**요청에 적을 것**: 기능, N, 몇 번째 회인지, 앞 회의 4a·4b JSON(2회째부터), 3단계 JSON의 `existingTests.passed`, 테스트 파일 경로, 아래 지시, JSON 모양, 꼬리말.

- 읽을 것: `docs/features/{기능}/issues.md`의 이슈 N 절(설명과 「Play로 확인」), 같은 폴더 `issue-{N}.md`의 시그니처("테스트: Play로 확인"인 타입), 같은 폴더 `spec-fixed.md`, `CLAUDE.md`, 다루는 폴더의 `.claude/rules/*.md`.
- Green이 만들지 않은 화면 쪽(저장소 구현, 매니저, UI, 씬·프리팹 연결)을 **시그니처대로** 만든다. 시그니처에 없는 public 멤버를 더하지 않는다.
- 씬·프리팹·`.asset`은 Unity Editor 안에서 고친다(unity-editor-mcp 도구를 ToolSearch로 불러와 `SerializedObject`·`PrefabUtility`로). `.unity`·`.prefab` YAML을 손으로 고치지 않는다. 제공 프리팹의 자식을 그대로 연결하고, 코드로 UI를 새로 만들지 않는다. 새 오브젝트가 필요하면 Hierarchy의 맞는 묶음 아래에 둔다. 프리팹 값을 덮는 씬 인스턴스 오버라이드가 없는지 본다.
- 테스트 파일과 EditMode 테스트가 확인하는 도메인 코드의 동작은 고치지 않는다. 고쳐야만 된다고 보이면 고치지 말고 `STOP`(reason: `EditMode로 확인할 동작을 바꿔야 함: …`). 사람이 2단계로 돌아가 실패하는 테스트부터 더한다.
- spec에 없는 것을 정했으면(저장 키 이름, 기본 문구 등) 모두 `decisions`에 적는다. 화면 동작이나 규칙을 바꾸는 결정이면 정하지 말고 `STOP`.
- 앞 회의 4b가 `FAIL`이면 `fail`인 조건의 `evidence`를 보고 원인만 고친다.
- 끝나면 다시 컴파일해 Console에 오류가 없는지 보고, EditMode 테스트를 모두 돌린다. 통과 수가 받은 `existingTests.passed`보다 적으면 `STOP`.

**JSON**

```json
{
  "step": "connect",
  "feature": "attendance",
  "issue": 2,
  "round": 1,
  "status": "OK",
  "reason": "",
  "consoleErrors": 0,
  "testsPassed": 72,
  "testsFailed": 0,
  "decisions": ["PlayerPrefs 키 끝 이름: ClaimedCount, LastClaimedDate (spec-fixed.md에 없음)"],
  "files": ["Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs", "Assets/02_Prefab/UI/UI_AttendancePopup.prefab"]
}
```

- `status`: `"OK"` | `"STOP"`.

**이 세션의 STOP 판단**: `status`가 STOP, `consoleErrors > 0`, `testsFailed > 0`, 테스트 파일 해시가 Red 때와 다름 중 하나라도 맞으면 STOP. 아니면 `[이슈 N][연결] OK` → 4b.

#### 4b. Play 확인

4a를 한 서브에이전트를 다시 쓰지 않는다.

**요청에 적을 것**: 기능, N, 몇 번째 회인지, 아래 지시, JSON 모양, 꼬리말. 4a의 JSON과 바꾼 파일 목록은 넘기지 않는다(만든 쪽 설명에 기대지 않고 조건 문장만 보고 확인한다).

- 확인할 조건은 `docs/features/{기능}/issues.md` 이슈 N 절의 「Play로 확인」 줄 전부다. 문장 순서대로 하나씩 확인한다.
- unity-editor-mcp 도구(ToolSearch로 불러온다)로 Unity Editor의 **Play 모드**에서 확인한다. 코드를 읽어 "될 것이다"로 판단하지 않는다. 실제로 Play를 돌려 본 값만 근거로 쓴다.
- 조건마다:
  1. **Given 만들기**: 플레이어가 하는 길(LoginScene에서 회원가입·로그인 등)로 만든다. 조건에 "PlayerPrefs에 넣은"처럼 적혀 있으면 Play 전에 그 값을 넣는다. 테스트용 계정은 `autoplay-{기능}-{N}-<번호>@test.local` 꼴로 새로 만든다.
  2. **When 하기**: 버튼은 포인터 입력 흉내로 누른다. 포인터 흉내가 안 되면 `Button.onClick.Invoke()`로 누르고 `evidence`에 그렇게 했다고 적는다.
  3. **Then 보기**: Play 중에 `eval`로 실제 값을 읽는다(`activeInHierarchy`, `Button.interactable`, TMP 글자, PlayerPrefs 값, 씬 이름 등). 조건의 Then이 둘 이상이면 모두 본다. 그 조건을 하는 동안 Console에 새로 생긴 오류·예외 수도 센다.
  4. **결과**: 모두 맞으면 `pass`, 하나라도 다르면 `fail`. `evidence`에 본 값을 그대로 적는다(예: `Slot4/Highlight activeInHierarchy=true, Slot4/ReadyBg=true, ClaimButton.interactable=true`).
- `cannotCheck`는 Editor에서 할 수 없는 조건에만 쓴다: 기기 시계 바꾸기, 앱 백그라운드·복귀, 실제 기기에서만 나는 동작. 그때 `howToSee`에 사람이 할 일을 적는다. 기기 시계를 바꾸지 않는다. 어려워 보인다는 이유로 `cannotCheck`를 쓰지 않는다.
- **흔적을 남기지 않는다.**
  - 시작 전에 Editor에 열린 씬과 저장하지 않은 변경이 있는지 본다. 저장하지 않은 변경이 있으면 `STOP`.
  - 건드릴 PlayerPrefs 키는 시작 전 값(또는 없음)을 적어 두었다가 끝나면 되돌린다. 테스트용 계정을 만들며 생긴 저장 데이터(계정 목록, `{이메일}_` 키 등)는 지운다. 사람이 쓰던 계정의 기록은 건드리지 않는다.
  - 끝난 뒤 `git status --porcelain`이 시작 전과 같은지 본다(issue-{N}.md의 체크 표시는 빼고). 다르면 `restored: false`.
  - Play를 시작하려고 다른 씬을 열었으면 끝나고 처음 열려 있던 씬으로 돌아간다.
  - 끝나면 Play 모드를 멈춘다. 코드·씬·프리팹·`.asset`은 고치지 않고 저장하지 않는다.
  - 되돌리지 못한 것이 있으면 `restored: false`로 적고 `reason`에 무엇인지 쓴다.
- `pass`인 조건은 issue-{N}.md의 「Play로 확인」 절에서 그 줄을 `- [ ]` → `- [x]`로 바꾼다. 다른 글자는 고치지 않는다.
- Play 모드에 들어갈 수 없거나 Editor에 연결할 수 없으면 `STOP`. 결과를 지어내지 않는다.

**JSON**

```json
{
  "step": "play",
  "feature": "attendance",
  "issue": 2,
  "round": 1,
  "status": "OK",
  "reason": "",
  "counts": { "pass": 5, "fail": 0, "cannotCheck": 1 },
  "checks": [
    { "condition": "Given 출석 기록이 없는 새 계정 / When 출석 창을 열면 / Then Slot1의 Highlight, ReadyBg가 켜지고 ClaimButton을 누를 수 있게 보인다.", "result": "pass", "evidence": "autoplay-attendance-2-1@test.local로 가입·로그인 후 AttendanceButton 포인터 클릭. Slot1/Highlight=true, Slot1/Highlight/ReadyBg=true, ClaimButton.interactable=true, 새 오류 0", "howToSee": "" },
    { "condition": "Given 앱이 켜진 채 자정이 지남 / When 앱으로 돌아오면 / Then 빨간 점이 다시 켜진다", "result": "cannotCheck", "evidence": "기기 시계를 바꿔야 함", "howToSee": "기기 날짜를 다음 날로 바꾼 뒤 앱으로 돌아와 HUD의 AttendanceButton/RedDot이 켜졌는지 본다" }
  ],
  "consoleErrors": 0,
  "restored": true,
  "files": ["docs/features/attendance/issue-2.md"]
}
```

- `status`: `"OK"`(`fail` 0개, `consoleErrors` 0, `restored: true`) | `"FAIL"`(`fail`이 있거나 새 오류가 남) | `"STOP"`(Play를 돌릴 수 없음, 시작 전 상태가 깨끗하지 않음, 되돌리지 못함).
- `counts`의 합은 「Play로 확인」 줄 수와 같다.

**이 세션의 판단**

| 결과 | 할 일 |
| --- | --- |
| `OK`, `counts.fail == 0`, `restored: true`, `counts` 합이 1단계 `playConditions` 수와 같음 | `[이슈 N][Play] OK` → 5단계 |
| `FAIL` | 회 수가 3보다 작으면 `[이슈 N][Play] FAIL(k/3)` → 4a부터 다시. 3회째면 STOP(`Play 확인 3번 실패`) |
| `STOP`, `restored: false`, 모양 틀림 두 번 | 바로 STOP |
| `counts` 합이 `playConditions` 수와 다름 | STOP(`확인한 조건 수가 다름`) |

### 5. 완료 조건 검증 (`ac-verifier`)

`subagent_type: "ac-verifier"`로 띄운다. Green이나 4단계를 한 서브에이전트를 다시 쓰지 않는다.

**요청에 적을 것**: `{기능} 이슈 N`, "에이전트 정의의 검증 방법대로 판단하되 출력은 마크다운 대신 아래 JSON으로만 쓴다", JSON 모양, 꼬리말. 4b의 결과는 넘기지 않는다(따로 판단하게 한다).

- 「Play로 확인」 조건도 EditMode와 같은 기준으로 판단한다. 화면은 이미 연결되어 있으므로 ⚠️·❌이면 STOP이다.

**JSON**

```json
{
  "step": "verify",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason": "",
  "editMode": { "met": 3, "partial": 0, "unmet": 0 },
  "play": { "met": 2, "partial": 0, "unmet": 0 },
  "gaps": [],
  "addScenarios": []
}
```

- `status`: EditMode와 Play 조건이 모두 ✅이면 `"OK"`, 하나라도 ⚠️·❌이면 `"STOP"`.
- `gaps`: ⚠️·❌마다 `"완료 조건 :: 빠진 것 :: 근거 파일:줄"`.
- `addScenarios`: 에이전트 정의의 "더할 테스트 시나리오" 형식 그대로.

**이 세션의 STOP 판단**: `status`가 STOP이거나 `editMode.partial + editMode.unmet + play.partial + play.unmet > 0`. 이때 issue-{N}.md의 STOP 절에 `gaps`와 `addScenarios`를 함께 적는다(사람이 2단계나 4단계로 돌아갈 때 쓴다). 스스로 앞 단계로 돌아가지 않는다.

### 6. Refactor

**요청에 적을 것**: 기능, N, 아래 지시, JSON 모양, 꼬리말.

- `.claude/skills/tdd-refactor/SKILL.md`를 읽고 그대로 따른다. 입력은 `{기능} N`이다(예: `fever 2`). 기능 이름을 빼고 번호만 넘기지 않는다.
- ⏸ 승인은 스스로 통과한다. 고칠 목록 중 Skill이 "고치지 않고 알리기만" 하라는 것은 고치지 않는다. 확실히 동작이 같다고 말할 수 없는 항목도 고치지 않고 `skipped`로 센다.
- 고칠 것이 없으면 아무것도 고치지 않고 `OK`로 끝낸다.
- 시작할 때 테스트가 실패하면 STOP. 끝났을 때 통과 수가 기준선과 다르거나 컴파일 오류가 남으면 STOP.

**JSON**

```json
{
  "step": "refactor",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason": "",
  "found": 3,
  "applied": 2,
  "skipped": 1,
  "baselinePassed": 50,
  "afterPassed": 50,
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs"],
  "playRecheck": []
}
```

- `playRecheck`: 테스트가 덮지 않는 파일을 고쳤으면 Play로 다시 볼 것 한 줄씩.

**이 세션의 STOP 판단**: `status`가 STOP, `afterPassed != baselinePassed`, 테스트 파일 해시가 Red 때와 다름 중 하나라도 맞으면 STOP.

**Play 다시 확인**: `playRecheck`가 비어 있지 않으면 4b를 새 서브에이전트로 **한 번** 더 한다(요청에 "Refactor 뒤 다시 확인"이라고 적는다. 확인할 조건은 4b와 같이 「Play로 확인」 줄 전부다). `OK`가 아니면 고치러 돌아가지 않고 STOP(`Refactor 뒤 Play 확인 실패`). 진행 줄은 `[이슈 N][Play 재확인] OK`.

### 7. 이슈 결과 절 만들기 (이 세션)

6단계가 끝나면 "자율 루프 결과" 절을 만들어 8단계(커밋)에 넘긴다(커밋에 함께 들어간다). 모양:

```markdown
## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 3 · 경계 3 · 예외 2, 이미 동작 1 |
| Red | OK | 새 테스트 8개: 구현 없음 6 · 아직 안 함 1 · 이미 동작 1 |
| Green | OK (1번째) | 실패 7개 → 0개, 기존 테스트 50개 통과 |
| 화면 연결 | OK (1회째) | 컴파일 오류 0, 테스트 58개 통과 |
| Play 확인 | OK (1회째) | 통과 2 · 실패 0 · 사람 확인 1 |
| 완료 조건 검증 | OK | EditMode ✅ 3 / ⚠️ 0 / ❌ 0, Play ✅ 3 / ⚠️ 0 / ❌ 0 |
| Refactor | OK | 3개 중 2개 적용, 58개 통과(기준선과 같음), Play 재확인 OK |
| 커밋 | (커밋 뒤 해시는 최종 보고에) | |

### 화면 연결에서 정한 것

- PlayerPrefs 키 끝 이름: ClaimedCount, LastClaimedDate (spec-fixed.md에 없음)

### Play 확인 결과

- [x] Given 출석 기록이 없는 새 계정 / When 출석 창을 열면 / Then Slot1의 Highlight, ReadyBg가 켜지고 ClaimButton을 누를 수 있게 보인다.
  - 본 값: Slot1/Highlight=true, Slot1/Highlight/ReadyBg=true, ClaimButton.interactable=true, 새 오류 0
- [ ] (사람 확인) Given 앱이 켜진 채 자정이 지남 / When 앱으로 돌아오면 / Then 빨간 점이 다시 켜진다
  - Editor에서 못 한 이유: 기기 시계를 바꿔야 함
  - 볼 것: 기기 날짜를 다음 날로 바꾼 뒤 앱으로 돌아와 HUD의 AttendanceButton/RedDot이 켜졌는지 본다
```

- Play 결과는 마지막 4b(Refactor 뒤 다시 확인했으면 그것)의 `checks`에서 가져온다. `pass`는 `[x]`와 "본 값", `cannotCheck`는 `[ ] (사람 확인)`과 이유·볼 것으로 적는다.
- "화면 연결에서 정한 것"은 4a의 `decisions`를 모두 모은다. 없으면 "없음"이라고 적는다.
- 4단계를 건너뛰었으면 그 줄에 `SKIP`과 이유를 적는다.

### 8. 커밋

**요청에 적을 것**: 기능, N, 이슈 제목, 0단계의 시작 전 목록, 1~6단계 JSON의 `files`·`issueFile`·`testFiles`를 합친 목록, 7단계의 "자율 루프 결과" 절 글, 아래 지시, JSON 모양, 꼬리말. 이 요청에는 "커밋 단계"라고 적는다.

1. issue-{N}.md 끝에 받은 "자율 루프 결과" 절을 그대로 붙인다.
2. `git status --porcelain`으로 바뀐 파일을 본다. 시작 전 목록에 있던 것은 뺀다.
3. 남은 파일이 받은 목록, 그 파일의 `.meta`, 새 폴더와 그 `.meta`로만 되어 있는지 본다. 목록 밖 파일이 있으면 커밋하지 않고 STOP(`이번 이슈 밖 파일이 바뀜: <경로>`).
4. 그 파일만 경로를 적어 `git add`한다(`git add -A`, `git add .`을 쓰지 않는다).
5. 커밋한다. 메시지 첫 줄은 `feat: {기능 한국어 이름} 이슈 N {이슈 제목}` 꼴이다. 예: `feat: 출석 이슈 2 오늘 받을 칸 표시`. 기능 한국어 이름은 issues.md 제목에서 "체크 이슈" 같은 꼬리를 뺀 짧은 이름이다. 빈 줄 뒤 마지막 줄에 `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`을 붙인다.
6. 훅이 실패하면 `--no-verify`로 넘기지 않고 STOP.
7. 푸시하지 않는다.

**JSON**

```json
{
  "step": "commit",
  "feature": "attendance",
  "issue": 2,
  "status": "OK",
  "reason": "",
  "commit": "a1b2c3d",
  "message": "feat: 출석 이슈 2 오늘 받을 칸 표시",
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs", "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs.meta", "docs/features/attendance/issue-2.md"]
}
```

**이 세션의 확인**: `git status --porcelain --untracked-files=no`가 비어 있고 `git log -1 --format=%h`가 `commit`과 같으면 OK. 아니면 STOP.

## STOP 처리

어느 단계든 STOP이면:

1. 진행 줄을 쓴다: `[이슈 N][Red] STOP(그 밖 이유 실패 2개)`.
2. `issue-{N}.md`가 있으면 끝에 아래 절을 붙인다(이 세션이 직접 붙인다. 문서만 고친다). 없으면(0단계·1단계 초반 STOP) 최종 보고에만 적는다.

   ```markdown
   ## 자율 루프 STOP

   - 단계: Red
   - 이유: 그 밖 이유로 실패한 테스트 2개
   - 자세히:
     - `3일차면_Slot3을_돌려준다 :: 준비 코드에서 NullReferenceException`
   - 그때까지의 결과: 시나리오 OK, Red STOP
   - 다시 할 때: 원인을 고친 뒤 해당 단계 Skill을 사람이 직접 부른다
   ```

   검증 STOP이면 `gaps`와 `addScenarios`를 "자세히"에 적는다. Play 확인 STOP·3번 실패면 마지막 4b의 `fail`·`cannotCheck`가 아닌 조건마다 `조건 :: evidence`를, `restored: false`면 되돌리지 못한 것을 "자세히"에 적는다.
3. 커밋하지 않는다. 바뀐 파일을 되돌리지 않는다(사람이 보고 정한다).
4. 범위를 돌리던 중이면 뒤 이슈를 돌리지 않는다.
5. 사람에게 묻지 않고 최종 보고로 끝낸다.

## 최종 보고

끝나면(모두 OK든 STOP이든) 이슈마다 아래를 쓴다.

```markdown
## 이슈 2. 오늘 받을 칸 표시 — 완료 (커밋 a1b2c3d)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| ... 7단계 표와 같음, 커밋 줄에 해시 ... |

### 화면 연결에서 정한 것
- ...

### 사람이 Play에서 볼 것
- [ ] ... (`cannotCheck`만. 없으면 "없음. Play 확인 조건을 모두 Editor에서 확인했다")
```

STOP한 이슈는 제목 줄을 `— STOP (Red)`로 쓰고 STOP 절의 이유를 붙인다. 범위 중 돌리지 않은 이슈는 `이슈 4, 5: 앞 이슈 STOP으로 돌리지 않음`으로 적는다. 맨 끝에 "푸시는 하지 않았다"고 적는다.

## 하지 않는 것

- 사람에게 묻기, 승인 기다리기
- 이 세션에서 `.cs` 본문 읽기, 코드·씬·프리팹 고치기(화면 연결은 4a 서브에이전트만 한다)
- 코드를 읽기만 하고 Play 조건을 `pass`로 적기, 어려워 보인다고 `cannotCheck`로 넘기기
- 기기 시계 바꾸기, Play 확인 뒤 PlayerPrefs·열린 씬을 처음과 다르게 남기기
- STOP 뒤 스스로 앞 단계로 돌아가기, 정한 횟수보다 더 다시 하기
- 서브에이전트 JSON 값을 고쳐 판단하기
- `git add -A`, `--no-verify`, 푸시, 새 브랜치
