---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트(<이름>Feedback.cs)를 Assets/01_Script/Ingame/Feedback/에 추가한다. "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기", "때리면 파티클/진동/색 바꾸기"처럼 카피바라를 때릴 때 나오는 연출을 새로 만들 때 쓴다.
---

# add-feedback

카피바라를 때릴 때 재생되는 연출을 `IFeedback` 구현 컴포넌트 하나로 추가한다.

## 먼저 읽을 것

1. `CLAUDE.md` (코드 규칙, 범위, 파일 자리)
2. `Assets/01_Script/Ingame/Feedback/IFeedback.cs`, `FeedbackContainer.cs`
3. 같은 폴더의 기존 피드백 전부 (`ScaleFeedback.cs`, `FlashFeedback.cs`, `SoundFeedback.cs` 등)
4. `Assets/01_Script/Ingame/Click/ClickInfo.cs` (`Play`에 넘어오는 값)

알아 둘 구조:

- 인터페이스 메서드는 `void Play(ClickInfo clickInfo)`다. (`PlayFeedback`이 아니다.)
- `ClickInfo`에는 `Damage`(double), `HitPosition`(Vector2, 월드 좌표), `ClickType`이 들어 있다.
- `FeedbackContainer`는 `Awake`에서 `GetComponentsInChildren<IFeedback>()`로 자기와 자식의 피드백을 모은다. 그래서 새 피드백은 FeedbackContainer가 붙은 오브젝트나 그 자식에 붙이기만 하면 재생된다. 비활성 자식은 모이지 않는다.
- Tween은 DOTween(`using DG.Tweening;`)을 쓴다.

## 작업 순서

1. **필요한 것 확인**: `Play(ClickInfo clickInfo)`의 매개변수 중 무엇을 쓸지, 새 연출에 필요한 참조(SpriteRenderer, Camera, 프리팹 등)와 조절값(세기, 시간, 색 등)을 정리한다. 범위 밖 기능(CLAUDE.md의 "만들지 않는 것")이 필요해 보이면 사용자에게 먼저 묻는다.
2. **기존 파일을 바꿔야 하면 멈춤**: `Capybara`, `FeedbackContainer`, `IFeedback`, `ClickInfo`, `GameManager`나 기존 피드백을 바꿔야만 만들 수 있다면(예: `ClickInfo`에 없는 정보가 필요함), 파일을 만들기 전에 멈추고 무엇을 왜 바꿔야 하는지 알린 뒤 답을 기다린다.
3. **파일 하나만 만듦**: `Assets/01_Script/Ingame/Feedback/<이름>Feedback.cs` 하나만 만든다. `.meta`는 Unity가 만들게 둔다. 다른 파일, 씬, 프리팹은 건드리지 않는다.
4. **검사**:
   - 서식: `dotnet format whitespace Assembly-CSharp.csproj --verify-no-changes --include Assets/01_Script/Ingame/Feedback/<이름>Feedback.cs` 를 돌린다. 어긋나면 `--verify-no-changes`를 빼고 다시 돌려 새 파일만 고친다. `.csproj`가 없으면 서식 검사 미확인으로 보고한다(`.csproj`는 손으로 만들거나 고치지 않는다).
   - 컴파일: `unity status`로 연결된 Editor가 이 프로젝트를 열고 있는지 본다. 연결돼 있으면 `unity recompile`로 다시 컴파일하고 오류가 없는지 확인한다. 연결이 없으면 **컴파일 미확인**으로 보고한다.

## 구현 규칙

- `public class <이름>Feedback : MonoBehaviour, IFeedback` 형태로 쓰고, 클래스 위에 무엇을 하는지 한국어 주석 한 줄, 메서드 안에는 단계마다 한국어 주석 한 줄을 단다.
- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, `Capybara`, `GameManager`를 참조하지 않는다. 필요한 값은 `ClickInfo`에서만 받는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 두고, 기존 피드백처럼 `[Header("...")]`로 묶는다. public 필드를 쓰지 않는다.
- 고정된 참조(`GetComponent`, `Camera.main` 등)는 `private void Awake()`에서 한 번 찾아 필드에 둔다. `Play`에서 매번 찾지 않는다. 같은 오브젝트의 필수 컴포넌트는 `[RequireComponent]`를 붙인다.
- 같은 대상에 Tween을 다시 시작할 때는 먼저 `DOKill()`로 이전 Tween을 끊고, 대상 값을 기준값(Awake에서 저장한 원래 값)으로 되돌린 뒤 시작한다. 연타해도 위치·크기·색이 조금씩 밀리지 않아야 한다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 확인해 `Debug.LogError($"{nameof(<이름>Feedback)}: <칸 이름>이 비어 있습니다.", this);`로 알린다. `Play`에서 `if (x == null) return;`으로 넘어가지 않는다.
- `Update` 같은 Unity 메서드에는 `private`을 적고 내용을 길게 채우지 않는다. 한 번만 쓰는 단계는 메서드로 빼지 않고 주석으로 구분한다.
- Microsoft .NET 컨벤션: 공백 4칸, 중괄호는 새 줄, private 필드 `_camelCase`, 지역 변수 `camelCase`.
- 프리팹을 생성하는 피드백은 `Instantiate`/`Destroy` 대신 `LeanPool.Spawn`/`LeanPool.Despawn`(`using Lean.Pool;`)을 쓴다. 보고할 때 `--- Manager ---/Pools` 아래에 그 프리팹의 `LeanGameObjectPool`이 필요한지 함께 알린다.
- 씬과 프리팹은 건드리지 않는다. 붙이고 연결하는 일은 사용자에게 안내만 한다.

## 보고할 것

- 새 파일 경로, 기존 파일을 바꿨는지(바꾸지 않았어야 한다)
- 서식 검사 결과, Console(컴파일) 확인 여부. 확인하지 못했으면 "미확인"이라고 적는다
- 붙일 오브젝트: FeedbackContainer가 있는 오브젝트나 그 자식이어야 한다 (예: `Capybara` 프리팹의 자식 `Visual`). 화면 흔들기처럼 다른 대상(카메라 등)을 움직이는 연출도 컴포넌트는 이 아래에 붙이고, 대상은 Awake에서 찾거나 Inspector 칸으로 받는다
- Inspector에서 연결할 칸과 넣을 값
- Play 모드에서 카피바라를 누르면 보일 동작
