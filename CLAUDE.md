# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity `6000.3.22f1`과 URP 2D Renderer(`Assets/Settings/Renderer2D.asset`)를 기준으로 하며, 씬은 로그인·회원가입 화면인 `Assets/00_Scene/LoginScene.unity`와 게임 화면인 `Assets/00_Scene/GameScene.unity` 두 개다. 빌드 설정에도 이 두 씬이 LoginScene, GameScene 순서로 들어 있다.

- 1080×2400은 UI 프리팹 CanvasScaler의 기준 해상도다 (`HUD`, `UI_Login`: Scale With Screen Size, Match 0.5).

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 대미지 숫자·이펙트 오브젝트 풀링(LeanPool), 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 피버모드, 룰렛, 게임 서버 저장
- 만들지 않는 것: 동료 3종과 동료 탭, 상점·결제·광고, 퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account, PlayerId |
| 출석 | AttendanceManager |
| 피버 모드 | Fever, FeverManager |

## 파일 자리

- 새 에셋은 `Assets` 아래의 기존 번호 폴더에 둔다. 스크립트는 `Assets/01_Script`, 기획 값은 `Assets/07_Data`에 둔다.
- 프리팹은 `Assets/02_Prefab`의 `Ingame`(Stage, Capybara, Duck, DamageFloater)과 `UI`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup, UI_FeverGauge)로 나눈다. `Assets/04_Animation`의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- UI ---` 네 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다. `Main Camera`와 `Global Light 2D`는 묶음 밖에, `BGM`은 `--- Manager ---` 아래에, `EventSystem`은 `--- UI ---` 아래에 있다.
- `Stage`, `Capybara`, `Duck` 프리팹은 `--- Game ---` 아래에, `HUD` 프리팹은 `--- UI ---` 아래에 있다. `Capybara`의 루트에 Box Collider 2D가 있고 자식 `Visual`에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않는다. 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고 `.meta` 파일은 에셋과 함께 관리한다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF`와 `ONE-Mobile-POP SDF` 에셋을 쓰고 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다. 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다. uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드를 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 싱글톤은 `_instance`와 `Instance`를 클래스마다 직접 쓰지 않고 `Assets/01_Script/Core/SingletonBehaviour.cs`의 `SingletonBehaviour<T>`를 상속한다. 예: `public class CurrencyManager : SingletonBehaviour<CurrencyManager>`. `Awake`가 필요하면 `protected override void Awake()`에서 `base.Awake()`를 먼저 부른다.
- 매니저는 UI를 모른다. 매니저 코드에서 UI 클래스를 참조하거나 UI의 메서드를 부르지 않는다. 데이터가 바뀌면 매니저는 `event Action`으로 알리기만 하고(예: `CurrencyManager.OnCurrencyChanged`), UI가 그 이벤트를 구독해 스스로 갱신한다. UI는 `Update`에서 매 프레임 갱신하지 않는다. 구독한 이벤트는 오브젝트가 사라질 때 해제한다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- `Update` 같은 Unity 메서드에는 내용을 길게 채우지 않고 메서드로 분리한다.
- 클릭마다 반복해서 생기는 오브젝트(대미지 숫자, 이펙트)는 `Instantiate`/`Destroy` 대신 `Assets/Plugins/CW/LeanPool`의 `LeanPool.Spawn`/`LeanPool.Despawn`을 쓴다. 풀은 GameScene의 `--- Manager ---/Pools` 아래에 프리팹마다 `LeanGameObjectPool`로 둔다. 다시 꺼낼 때 초기화가 필요하면 `IPoolable`을 구현하고, 풀에 들어가는 프리팹의 ParticleSystem Stop Action은 Destroy로 두지 않는다.
- 재사용하지 않는 코드는 과하게 추상화하지 않는다. 메서드 분리는 1~2단계까지만 한다. 예: `Clicker`는 `Update` → `HandleClick`까지만 나눈다. `HandleClick` 안의 단계(좌표 변환, 콜라이더 감지, 카피바라 때리기)는 다른 곳에서 다시 쓰지 않으면 메서드로 빼지 않고 주석으로 구분한다.

## 작업 방식

- 대답은 무조건 한국어로 한다.
- 요청받은 범위 밖의 파일을 고치지 않는다.
- 따로 말하지 않으면 브랜치는 `main` 하나만 쓴다. 새 브랜치를 만들지 않고 `main`에 커밋하고 푸시한다.
- 커밋은 변경 사항을 한 번에 몰아서 하지 않고 의미 있는 작업 단위로 나눈다. 예: 지침 수정, Skill 추가, 기능 추가는 각각 따로 커밋한다. 에셋과 그 `.meta`는 같은 커밋에 넣는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.
- `Assets/01_Script/Ingame` 아래 C# 파일을 다룰 때는 `.claude/rules/ingame.md`의 인게임 구조를 따른다.
- `Assets/01_Script/Outgame`과 `Assets/01_Script/UI` 아래 C# 파일을 다룰 때는 `.claude/rules/outgame.md`의 아웃게임 구조를 따른다.

## TDD 이슈 사이클

`docs/features/{기능}/issues.md`의 이슈는 한 이슈씩 이 순서로 만든다. N은 이슈 번호다.

1. `/test-scenarios N`: 시그니처와 테스트 시나리오를 정한다 (Skill)
2. `/tdd-red N`: 실패하는 테스트와 stub을 쓴다 (Skill)
3. `/tdd-green N`: 테스트가 모두 통과하는 만큼만 구현한다 (Skill)
4. 화면 연결과 Play 확인: Green이 만들지 않은 화면을 연결하고, 화면을 연결하지 않은 다른 서브에이전트가 「Play로 확인」 완료 조건을 Unity Editor의 Play 모드에서 확인한다. 기기 날짜 변경, 앱 백그라운드·복귀처럼 Editor에서 할 수 없는 조건만 사람이 본다
5. `ac-verifier` 에이전트: 완료 조건을 따로 검증한다. 테스트 통과가 완료 조건 충족은 아니다
6. `/tdd-refactor N`: 테스트를 지키며 구조를 고친다. 테스트가 깨지면 바로 되돌린다
7. 커밋

단계마다 사람이 결과를 본다. 사람이 부르지 않은 다음 단계를 스스로 시작하지 않는다. 사람이 `/tdd-auto-loop`을 부르면 그 Skill이 정한 대로 승인 없이 커밋까지 잇고, 막히면 멈춘다.
완료 조건 검증이나 Play에서 빠진 곳이 나오면, EditMode 테스트로 확인할 수 있는 것은 실패하는 테스트부터 더한다(2단계로 돌아간다).
