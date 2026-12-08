---
name: tdd-auto-loop
description: docs/features/{기능}/issues.md의 이슈를 CLAUDE.md의 「TDD 이슈 사이클」 순서(시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋)로 사람에게 묻지 않고 끝까지 돌린다. 단계마다 서브에이전트를 따로 띄우고 결과는 JSON으로만 받는다. 화면 연결과 Play 확인은 하지 않고, 끝날 때 사람이 Play로 볼 목록을 남긴다. "/tdd-auto-loop 2", "/tdd-auto-loop 2-5", "이슈 자율 루프"처럼 쓴다.
argument-hint: "[기능] <이슈 번호 | 시작-끝>"
disable-model-invocation: true
---

# tdd-auto-loop

이슈 하나를 「TDD 이슈 사이클」 순서로, 사람의 승인 없이 커밋까지 돌린다. 막히면 묻지 않고 **STOP**한다. 추측해서 넘어가지 않는다.

입력: 이슈 번호 `$ARGUMENTS`

- `3`: 이슈 3 하나
- `2-5`: 이슈 2, 3, 4, 5를 차례로. 한 이슈가 STOP이면 거기서 멈추고 뒤 이슈는 돌리지 않는다.
- 앞에 기능 이름을 붙일 수 있다: `attendance 2-5`. 없으면 `docs/features/*/issues.md`가 하나일 때 그 기능을 쓰고, 여럿이면 STOP한다.

## 원칙

- **사람에게 묻지 않는다.** 하위 Skill의 ⏸ 승인은 스스로 통과한다. 모호하면 STOP한다.
- **이 세션은 코드 본문을 보지 않는다.** `.cs` 파일을 Read·Grep·cat으로 열지 않는다. 코드는 서브에이전트만 본다. 이 세션이 보는 것은 서브에이전트의 JSON, `git status`·`git diff --name-only`·`git hash-object` 같은 파일 이름·해시 수준의 출력, `docs/`의 문서뿐이다.
- **단계마다 서브에이전트를 따로 띄운다.** Task 도구(Agent 도구)로 띄우고, 앞 단계의 대화를 넘기지 않는다. 필요한 것(기능, 이슈 번호, 앞 단계 JSON의 값)만 요청에 적는다. `run_in_background: false`로 띄워 결과를 기다린다.
- **Green과 완료 조건 검증은 반드시 다른 서브에이전트다.** 검증은 `ac-verifier` 에이전트로만 한다.
- **사이클 4단계(화면 연결과 Play 확인)는 하지 않는다.** 매니저·UI·씬·프리팹·`.asset`을 만들거나 고치지 않는다. 「Play로 확인」 완료 조건은 끝날 때 목록으로 남긴다.
- **이번 이슈의 파일만 커밋한다.** 푸시는 하지 않는다.
- 진행은 한 줄씩 쓴다: `[이슈 2][Red] OK`, `[이슈 2][Green] FAIL(1/3)`, `[이슈 2][Green] STOP(3번 실패)`. 단계 사이에 다른 설명을 붙이지 않는다.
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
2. **모양 검사**: 그 단계 JSON의 키가 모두 있고 더 있지 않은지, `step`·`issue`가 맞는지, `status`가 정한 값 중 하나인지, 숫자 자리가 숫자인지 본다.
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
| 4 | `ac-verifier` | 완료 조건 검증 | 모양 틀림 1번 |
| 5 | general-purpose | Refactor (`tdd-refactor`) | 모양 틀림 1번 |
| 6 | 이 세션 | 이슈 결과 절 만들기 | — |
| 7 | general-purpose | 커밋 | 모양 틀림 1번 |

1단계에서 `editModeConditions`가 0이면 2·3단계를 건너뛴다(`[이슈 N][Red] SKIP(EditMode 완료 조건 없음)`). 그때 5단계도 바뀐 코드가 없으므로 건너뛴다. 「Play로 확인」 목록은 그대로 남긴다.

### 0. 사전 점검 (이 세션)

1. `$ARGUMENTS`에서 기능 이름(있으면)과 이슈 번호 또는 범위를 읽는다. 숫자가 없거나 `5-2`처럼 거꾸로면 STOP.
2. 기능을 정한다(위 "입력" 참고). 정할 수 없으면 STOP.
3. `issues.md`에 `## 이슈 N.` 절이 있고, 그 절에 완료 조건(「EditMode 테스트」 또는 「Play로 확인」 줄이 하나 이상)이 있는지 본다. 없으면 STOP.
4. `issue-{N}.md`가 이미 있으면 STOP(reason: `이미 시작한 이슈`). 덮어쓰거나 이어서 하지 않는다.
5. `git status --porcelain --untracked-files=no`가 비어 있는지 본다. 추적하는 파일에 커밋하지 않은 변경이 있으면 STOP.
6. 지금 있는 추적되지 않은 파일 목록(`git status --porcelain`의 `??` 줄)을 **시작 전 목록**으로 적어 둔다. 커밋에서 뺀다.
7. Unity Editor가 이 프로젝트를 열고 있는지 `unity recompile --no-banner`로 본다(본문 출력은 읽지 않고 성공 여부만 본다). 연결할 수 없으면 STOP(EditMode 완료 조건이 없는 이슈면 건너뛴다).

범위를 돌릴 때는 이슈마다 0단계를 다시 한다. 앞 이슈가 커밋되었으므로 5번을 통과해야 한다.

### 1. 시나리오

**요청에 적을 것**: 기능, 이슈 번호 N, 아래 지시, JSON 모양, 꼬리말.

- `.claude/skills/test-scenarios/SKILL.md`를 읽고 그대로 따른다. 입력은 `{기능} N`이다.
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

- `.claude/skills/tdd-red/SKILL.md`를 읽고 그대로 따른다. 입력은 `{기능} N`이다.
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

**Red가 OK면** 테스트 파일마다 `git hash-object <테스트 파일>`을 적어 둔다(3·5단계에서 테스트를 고쳤는지 본다).

### 3. Green (최대 3번)

**요청에 적을 것**: 기능, N, 몇 번째 시도인지, 앞 시도의 JSON(2번째부터), 아래 지시, JSON 모양, 꼬리말.

- `.claude/skills/tdd-green/SKILL.md`를 읽고 그대로 따른다. 입력은 `{기능} N`이다.
- Skill 1단계의 "실패 이유가 NotImplementedException이 아니면 멈춘다"에서, 이번 이슈 전부터 구현이 있던 멤버의 단언 실패(Red의 `notYetDoing`)는 멈추지 않고 통과시킬 대상으로 본다.
- 같은 테스트를 5번 고쳐도 실패하면 `FAIL`로 끝낸다(지금 상태를 되돌리지 않는다. 다음 시도가 이어서 한다).
- 테스트 파일을 고쳐야만, 또는 시그니처를 바꿔야만 통과할 수 있다고 보이면 고치지 말고 `STOP`으로 끝낸다.
- `[Ignore]` 등으로 테스트를 건너뛰게 만들지 않는다.

**JSON**

```json
{
  "step": "green",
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
| `OK`, `failingAfter == 0`, 테스트 파일 해시가 Red 때와 같음 | `[이슈 N][Green] OK` → 4단계 |
| `OK`인데 해시가 다름 | STOP(`테스트 파일이 바뀜`) |
| `FAIL` 또는 JSON 모양 틀림 | 시도 횟수가 3보다 작으면 새 서브에이전트로 다시. 3번째면 STOP(`3번 실패`) |
| `STOP` 또는 `needsTestChange: true` | 바로 STOP(`테스트를 고쳐야 통과`처럼 reason을 쓴다) |

### 4. 완료 조건 검증 (`ac-verifier`)

`subagent_type: "ac-verifier"`로 띄운다. Green을 한 서브에이전트를 다시 쓰지 않는다.

**요청에 적을 것**: `{기능} 이슈 N`, "에이전트 정의의 검증 방법대로 판단하되 출력은 마크다운 대신 아래 JSON으로만 쓴다", JSON 모양, 꼬리말.

- 이번 루프는 화면을 연결하지 않으므로 「Play로 확인」 조건은 ❌여도 STOP하지 않는다. 사람이 Play에서 무엇을 하고 무엇을 보면 되는지만 `playChecks`에 적는다.

**JSON**

```json
{
  "step": "verify",
  "issue": 2,
  "status": "OK",
  "reason": "",
  "editMode": { "met": 3, "partial": 0, "unmet": 0 },
  "play": { "met": 0, "partial": 0, "unmet": 2 },
  "gaps": [],
  "addScenarios": [],
  "playChecks": [
    { "condition": "Given 오늘 받을 칸이 3일차 / When 출석 창을 열면 / Then Slot3만 오늘 표시가 켜진다", "howToSee": "HUD의 AttendanceButton을 눌러 Slot3의 오늘 표시만 켜졌는지 본다" }
  ]
}
```

- `status`: EditMode 조건이 모두 ✅이면 `"OK"`, 하나라도 ⚠️·❌이면 `"STOP"`.
- `gaps`: EditMode ⚠️·❌마다 `"완료 조건 :: 빠진 것 :: 근거 파일:줄"`.
- `addScenarios`: 에이전트 정의의 "더할 테스트 시나리오" 형식 그대로.

**이 세션의 STOP 판단**: `status`가 STOP이거나 `editMode.partial + editMode.unmet > 0`. 이때 issue-{N}.md의 STOP 절에 `gaps`와 `addScenarios`를 함께 적는다(사람이 2단계로 돌아갈 때 쓴다). 스스로 2단계로 돌아가지 않는다.

### 5. Refactor

**요청에 적을 것**: 기능, N, 아래 지시, JSON 모양, 꼬리말.

- `.claude/skills/tdd-refactor/SKILL.md`를 읽고 그대로 따른다. 입력은 `{기능} N`이다.
- ⏸ 승인은 스스로 통과한다. 고칠 목록 중 Skill이 "고치지 않고 알리기만" 하라는 것은 고치지 않는다. 확실히 동작이 같다고 말할 수 없는 항목도 고치지 않고 `skipped`로 센다.
- 고칠 것이 없으면 아무것도 고치지 않고 `OK`로 끝낸다.
- 시작할 때 테스트가 실패하면 STOP. 끝났을 때 통과 수가 기준선과 다르거나 컴파일 오류가 남으면 STOP.

**JSON**

```json
{
  "step": "refactor",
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

### 6. 이슈 결과 절 만들기 (이 세션)

5단계가 끝나면 "자율 루프 결과" 절을 만들어 7단계(커밋)에 넘긴다(커밋에 함께 들어간다). 모양:

```markdown
## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 3 · 경계 3 · 예외 2, 이미 동작 1 |
| Red | OK | 새 테스트 8개: 구현 없음 6 · 아직 안 함 1 · 이미 동작 1 |
| Green | OK (1번째) | 실패 7개 → 0개, 기존 테스트 50개 통과 |
| 완료 조건 검증 | OK | EditMode ✅ 3 / ⚠️ 0 / ❌ 0 |
| Refactor | OK | 3개 중 2개 적용, 50개 통과(기준선과 같음) |
| 커밋 | (커밋 뒤 해시는 최종 보고에) | |

### Play로 확인할 것

화면 연결(사이클 4단계)은 하지 않았다. 연결한 뒤 사람이 Play에서 본다.

- [ ] Given 오늘 받을 칸이 3일차 / When 출석 창을 열면 / Then Slot3만 오늘 표시가 켜진다
  - 볼 것: HUD의 AttendanceButton을 눌러 Slot3의 오늘 표시만 켜졌는지 본다
```

Play 목록은 4단계 `playChecks`에서, 없으면 1단계 `playConditions`에서 가져온다. 5단계 `playRecheck`가 있으면 함께 적는다.

### 7. 커밋

**요청에 적을 것**: 기능, N, 이슈 제목, 0단계의 시작 전 목록, 1~5단계 JSON의 `files`·`issueFile`·`testFiles`를 합친 목록, 6단계의 "자율 루프 결과" 절 글, 아래 지시, JSON 모양, 꼬리말. 이 요청에는 "커밋 단계"라고 적는다.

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

   검증 STOP이면 `gaps`와 `addScenarios`를 "자세히"에 적는다.
3. 커밋하지 않는다. 바뀐 파일을 되돌리지 않는다(사람이 보고 정한다).
4. 범위를 돌리던 중이면 뒤 이슈를 돌리지 않는다.
5. 사람에게 묻지 않고 최종 보고로 끝낸다.

## 최종 보고

끝나면(모두 OK든 STOP이든) 이슈마다 아래를 쓴다.

```markdown
## 이슈 2. 오늘 받을 칸 표시 — 완료 (커밋 a1b2c3d)

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| ... 6단계 표와 같음, 커밋 줄에 해시 ... |

### Play로 확인할 것
- [ ] ...
```

STOP한 이슈는 제목 줄을 `— STOP (Red)`로 쓰고 STOP 절의 이유를 붙인다. 범위 중 돌리지 않은 이슈는 `이슈 4, 5: 앞 이슈 STOP으로 돌리지 않음`으로 적는다. 맨 끝에 "푸시는 하지 않았다"고 적는다.

## 하지 않는 것

- 사람에게 묻기, 승인 기다리기
- 이 세션에서 `.cs` 본문 읽기, 코드 고치기
- 화면 연결: 매니저·UI·씬·프리팹·`.asset` 만들기나 고치기
- STOP 뒤 스스로 앞 단계로 돌아가기, 정한 횟수보다 더 다시 하기
- 서브에이전트 JSON 값을 고쳐 판단하기
- `git add -A`, `--no-verify`, 푸시, 새 브랜치
