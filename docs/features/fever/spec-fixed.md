# 피버 모드 확정 스펙

피버 모드 기능 정의서(`spec-original.md`)를 바탕으로 질의응답을 거쳐 정한 내용이다. 구현은 이 문서를 따른다.

## 기능 개요

카피바라를 손으로 계속 누르면 피버 게이지가 찬다. 게이지가 가득 차면 10초 동안 피버 모드가 되어 모든 타격의 대미지가 두 배가 된다. 피버가 끝나면 게이지가 비고 다시 채울 수 있다.

## 규칙

| 항목 | 정한 내용 |
| --- | --- |
| 게이지 채우기 | 손 클릭(`ClickType.Manual`)으로 카피바라를 맞힐 때마다 같은 양이 찬다. 필요 클릭 수(30)만큼 맞히면 가득 찬다. |
| 채우지 않는 타격 | 오리 공격(`ClickType.Auto`)은 게이지를 채우지 않는다. 카피바라를 맞히지 못한 클릭도 채우지 않는다. |
| 피버 시작 | 게이지가 가득 차는 순간 피버가 시작된다. |
| 채우는 클릭 | 게이지를 가득 채우는 마지막 클릭(30번째)은 보통 대미지다. 피버는 그 클릭을 처리한 뒤에 시작한다. |
| 두 배 대상 | 피버 동안 손 클릭과 오리 공격 모두 대미지가 대미지 배율(2)만큼 곱해진다. 골드는 대미지만큼 들어오므로 골드도 두 배가 되고, 대미지 숫자도 두 배로 보인다. |
| 두 배 판정 시점 | 타격하는 순간 피버인지로 정한다. 피버가 시작된 뒤의 타격은 같은 프레임이라도 두 배다. |
| 피버 시간 | 지속 시간(10초). 게임 시간(`Time.deltaTime`)으로 잰다. |
| 피버 중 누름 | 대미지는 두 배지만 게이지는 차지 않는다. 피버 시간도 늘지 않는다. |
| 피버 끝 | 남은 시간이 0 이하가 되면 끝난다. 누른 횟수는 0이 되어 빈 게이지에서 다시 채운다. |
| 게이지 감소 | 피버가 아닐 때 게이지는 줄지 않는다. 누르지 않아도 채운 만큼 남는다. |
| 게이지 비율 | 피버가 아닐 때는 누른 횟수 ÷ 필요 클릭 수, 피버 중에는 남은 시간 ÷ 지속 시간이다. 0~1이다. |
| 표시 퍼센트 | 게이지 비율 × 100을 내림한 정수다. 예: 1번 → 3%, 29번 → 96%, 30번 → 100%. 기획 값이 바뀌어도 소수 오차로 한 칸 작게 보이지 않도록 × 100을 먼저 하고 나눈다(prd.md ADR-006). |

- 도메인 규칙은 `Time.deltaTime`을 직접 읽지 않고 흐른 시간을 매개변수로 받는다. 흐른 시간은 매니저가 정해 넘긴다. 음수 흐른 시간은 받지 않는다(예외).

## 기획 값

기획 값 ScriptableObject `Assets/07_Data/FeverSettings.asset`에 둔다. 게이지 채우기, 피버 시간, 대미지 계산 모두 이 에셋을 읽는다.

| 값 | 정한 수치 | 뜻 |
| --- | --- | --- |
| 필요 클릭 수 | 30 | 게이지를 가득 채우는 손 클릭 횟수 |
| 지속 시간 | 10초 | 피버 모드가 이어지는 게임 시간 |
| 대미지 배율 | 2 | 피버 동안 대미지에 곱하는 값 |

- 시작할 때 에셋이 연결됐는지, 필요 클릭 수가 1 이상인지, 지속 시간과 대미지 배율이 0보다 큰지 검사하고 어기면 예외를 던진다. 연결은 `FeverManager.Awake`가, 값의 범위는 `Fever` 생성자가 검사한다.

## 저장

해당 없음. 피버는 한 판 안의 짧은 상태라 저장하지 않는다. GameScene에 들어올 때마다 누른 횟수 0, 피버 아님으로 시작한다. 그래서 저장소(`IFeverRepository`)와 계정별 키도 없다.

## 화면 흐름

- 게이지와 배너는 `UI_FeverGauge` 프리팹을 쓴다. GameScene에서 `--- UI ---/HUD` 아래에 놓여 있다.
- 피버 게이지는 GameScene에 들어온 순간부터 늘 보이고, 빈 게이지(`0%`)로 시작한다.
- 손 클릭으로 게이지가 찰 때마다 `Fill`과 `Percent`가 바뀐다.
- 피버 중에는 `Fill`과 `Percent`가 100%에서 10초 동안 남은 시간만큼 줄어 0%가 된다.
- UI(`UI_FeverGauge` 스크립트)는 `Update`를 쓰지 않는다. `FeverManager.OnFeverChanged`를 구독해 알림이 올 때마다 아래 표대로 모두 다시 그린다. 피버 중에는 매니저가 매 프레임 알리므로 게이지가 줄어드는 것이 보인다(prd.md ADR-004).

`UI_FeverGauge` 계층 (프리팹 자식 이름 그대로):

```
UI_FeverGauge
├─ Gauge
│  ├─ Fill      Image (Filled, Horizontal, 시작점 왼쪽, 기본 fillAmount 0, 스프라이트 Main_FeverGaugeFill)
│  ├─ Frame     Image (스프라이트 Main_FeverGaugeBg)
│  ├─ Percent   TextMeshProUGUI (기본 글 "0%", LilitaOne SDF)
│  └─ Icon      Image (스프라이트 UI_ic_fever)
└─ Banner       Image (기본 꺼짐, 스프라이트 Attend_TitleRibbon)
   └─ Label     TextMeshProUGUI (기본 글 "FEVER MODE", LilitaOne SDF)
```

상태별 표시:

| 상태 | `Fill` fillAmount | `Fill` 스프라이트 | `Percent` | `Banner` |
| --- | --- | --- | --- | --- |
| 채우는 중 (피버 아님) | 누른 횟수 ÷ 필요 클릭 수 | `Main_FeverGaugeFill` (`Assets/03_Sprite/UI/Main`) | 표시 퍼센트 + `%` | 끔 |
| 피버 중 | 남은 시간 ÷ 지속 시간 | `FeverGaugeFill_Fever` (`Assets/03_Sprite/UI/Main`) | 표시 퍼센트 + `%` | 켬 |
| 피버가 끝난 순간 | 0 | `Main_FeverGaugeFill`로 되돌림 | `0%` | 끔 |

- `FeverGaugeFill_Fever`는 지금 프리팹에 연결되어 있지 않다. `UI_FeverGauge` 스크립트의 인스펙터에서 두 스프라이트를 연결한다.
- `Label`의 글은 프리팹 기본 글 `FEVER MODE`를 그대로 쓰고 코드에서 바꾸지 않는다.
- `Frame`과 `Icon`은 건드리지 않는다.

## 처리 순서

카피바라를 한 번 때릴 때(손 클릭·오리 공격 모두 `Capybara.Hit` 한 곳으로 모인다, prd.md ADR-002):

1. 대미지를 정한다: 넘겨받은 파워(`UpgradeManager.ClickPower` 또는 `AutoPower`)에 `FeverManager.Instance.DamageMultiplier`(피버 중이면 배율, 아니면 1)를 곱한다.
2. 그 대미지로 `CurrencyManager.Add`와 `FeedbackContainer.PlayAll`을 부른다(기존 흐름 그대로).
3. 손 클릭(`ClickType.Manual`)이면 `FeverManager.Instance.AddClick()`을 부른다. `Fever.TryAddClick()`이 피버가 아니면 누른 횟수를 1 더하고, 필요 클릭 수에 닿으면 남은 시간을 지속 시간으로 두어 피버를 시작한다. 바뀌었으면 매니저가 `OnFeverChanged`를 낸다.

- 이 순서 때문에 게이지를 가득 채운 클릭은 보통 대미지다. 순서를 바꾸지 않는다.
- `Clicker`와 `AutoClicker`는 고치지 않는다.

시간이 흐를 때(매 프레임, prd.md ADR-003):

1. `FeverManager.Update` → `Tick()`이 `Time.deltaTime`을 `Fever.Tick(deltaTime)`에 넘긴다.
2. 피버 중이면 남은 시간에서 뺀다. 0 이하가 되면 남은 시간과 누른 횟수를 0으로 두어 피버를 끝낸다.
3. 바뀌었으면(피버 중이었으면) 매니저가 `OnFeverChanged`를 낸다.

- 여러 매니저가 함께하는 처리가 없으므로 UseCase는 만들지 않는다. 인게임(`Capybara`)이 매니저 공개 메서드를 바로 부른다(outgame.md의 예외).

## 엣지 케이스

| 상황 | 처리 |
| --- | --- |
| 카피바라를 맞히지 못한 클릭 | 게이지를 채우지 않는다. |
| 피버 중 손 클릭 | 대미지는 두 배, 게이지와 남은 시간은 그대로다. |
| 30번째 손 클릭과 같은 프레임의 오리 공격 | 피버 시작 뒤에 처리된 타격이면 두 배다. 타격하는 순간 피버인지로 정한다. |
| 한 프레임의 흐른 시간이 남은 시간보다 김 (프레임 끊김) | 그 프레임에 피버를 끝낸다. 넘친 시간은 버리고 다음 게이지로 넘기지 않는다. |
| 앱을 내림 (백그라운드) | 게임 시간이 멈추므로 피버도 멈춘다. 복귀하면 남은 시간부터 이어진다. |
| 피버 중 씬을 떠나거나 앱 종료 | 저장하지 않으므로 사라진다. 다음 입장 때 빈 게이지, 피버 아님으로 시작한다. |
| 로그인 없이 GameScene 실행 | 피버는 계정을 쓰지 않는다. 다른 매니저가 경고를 남기고 LoginScene을 여는 기존 흐름을 그대로 둔다. |
| 기획 값이 잘못됨 | 시작할 때 예외를 던진다 ("기획 값" 절의 검사). |

## 구조 (`.claude/rules/outgame.md`, 실제 폴더 이름 기준)

| 계층 | 위치 | 내용 |
| --- | --- | --- |
| Domain | `Assets/01_Script/Outgame/Fever/4.Domain` | 엔티티 `Fever`와 읽기 전용 인터페이스 `IReadOnlyFever`(`TryAddClick`, `Tick`, `GaugeRatio`, `DisplayPercent`, `DamageMultiplier`), 기획 값 `FeverSettingsSO` |
| Repository | 해당 없음 | 저장하지 않으므로 만들지 않는다 (prd.md ADR-005) |
| Manager | `Assets/01_Script/Outgame/Fever/3.Manager` | `FeverManager` (`--- Manager ---/FeverManager`), `Get()`, `DamageMultiplier`, `AddClick()`, `OnFeverChanged`. `Update`에서 `Fever.Tick`에 `Time.deltaTime`을 넘긴다 |
| UseCase | 해당 없음 | 여러 매니저가 함께하는 처리가 없어 만들지 않는다 |
| UI | `Assets/01_Script/UI/Fever` | `UI_FeverGauge` (`UI_FeverGauge` 프리팹 루트에 붙인다). `OnFeverChanged`를 구독해 `Fill`, `Percent`, `Banner`, `Fill` 스프라이트를 다시 그린다 |
| Ingame | `Assets/01_Script/Ingame/Capybara/Capybara.cs` | `Hit`에서 배율을 곱하고, 손 클릭이면 마지막에 `AddClick()`을 부른다. `Clicker`·`AutoClicker`는 그대로 |
| Data | `Assets/07_Data/FeverSettings.asset` | 필요 클릭 수, 지속 시간, 대미지 배율 |
| Test | `Assets/01_Script/Tests/Editor/Fever` | `Fever`의 채우기(29·30번), 피버 중 클릭, `Tick` 경계(남은 시간보다 짧게·같게·길게), 배율, 표시 퍼센트(1·29·30번, 필요 클릭 수 100에서 53번, 피버 중 남은 시간), 생성자 검사 EditMode 테스트 |

## 범위 밖

- 피버 게이지와 피버 상태 저장, 계정별 기록, 서버 저장
- 오리 공격으로 게이지 채우기
- 피버 중 누름으로 피버 시간 늘리기
- 누르지 않을 때 게이지 감소
- 실제 시각 기준 피버 시간 (앱을 내린 동안에도 흐르는 시간)
- 배너 등장 애니메이션, 효과음, 화면 효과
- 피버 중 대미지 숫자 색 변경 (`ClickInfo`에 피버 여부 추가)
- 피버 외 다른 대미지 배율과 묶는 공통 구조 (`IDamageModifier` 등)
- `Frame`, `Icon` 수정과 `Label` 글 변경
