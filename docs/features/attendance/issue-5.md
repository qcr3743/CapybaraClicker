# 이슈 5. HUD 빨간 점과 입장 시 자동 열기

> 근거 문서: [issues.md](issues.md#이슈-5-hud-빨간-점과-입장-시-자동-열기), [prd.md](prd.md), [spec-fixed.md](spec-fixed.md). 규칙·수치가 다르면 spec-fixed.md를 따른다.

## 시그니처

- 새 타입은 없다. 이슈 1에서 만든 `UI_AttendanceButton`에 `RedDot` 연결, `OnAttendanceChanged` 구독, 입장 때 한 번 자동 열기를 더한다.
- 규칙은 spec-fixed.md '화면 흐름' 절("로그인 후 GameScene에 들어온 순간 오늘 받을 수 있는 상태면 출석 창을 자동으로 연다 …", "HUD의 `RedDot`은 오늘 받을 수 있을 때만 켠다")과 prd.md US-01·US-02를 따른다.
- 받을 수 있는지 판정은 이슈 2의 `IReadOnlyAttendance.CanClaim(today)`를 그대로 쓴다. 읽기이므로 outgame.md '참조 방향'대로 UseCase를 거치지 않고 `AttendanceManager.Instance.Get()`과 `AttendanceManager.Instance.GetToday()`를 바로 읽는다.
- 구독 자리는 기존 `UI_Currency`처럼 `Start`에서 구독하고 `OnDestroy`에서 매니저가 남아 있는지 확인한 뒤 해제한다.
- `Start`는 GameScene에 들어올 때 한 번만 불리므로, 앱 복귀(`OnApplicationPause`) 때는 자동으로 열지 않는다. 날짜가 바뀌었을 때의 다시 확인은 이슈 6의 일이라 이번에 더하지 않는다.
- `AttendanceManager`, `ClaimAttendanceUseCase`, `UI_AttendancePopup`, `Attendance`는 바꾸지 않는다. 수령하면 `AttendanceManager.TryClaim`이 이미 `OnAttendanceChanged`를 알리므로, 그 알림으로 `RedDot`을 끈다.
- HUD 프리팹에 `RedDot`이 있고 기본으로 꺼져 있다(`HUD.prefab`의 `AttendanceButton` 아래). 인스펙터에서 `_redDot`에 연결한다.

### UI_AttendanceButton

- 파일: `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` (기존 파일에 더함)
- 테스트: Play로 확인 (MonoBehaviour UI, 씬·프리팹 연결)

```csharp
public class UI_AttendanceButton : MonoBehaviour
{
    // 기존
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    private void Awake();
    private void OnButtonClicked();

    // 더함: 오늘 받을 수 있을 때만 켜는 HUD의 RedDot
    [SerializeField] private GameObject _redDot;

    // 더함: OnAttendanceChanged를 구독하고, RedDot을 그리고, 오늘 받을 수 있으면 출석 창을 한 번 연다
    private void Start();

    // 바꿈: 버튼 연결 해제에 더해, 매니저가 남아 있으면 OnAttendanceChanged 구독을 해제한다
    private void OnDestroy();

    // 더함: 출석 기록이 바뀌면 RedDot을 다시 그린다
    private void OnAttendanceChanged();

    // 더함: 매니저의 오늘 날짜로 CanClaim을 물어 RedDot을 켜고 끈다
    private void RefreshRedDot();
}
```

| 멤버 | 실패하는 경우 | 결과 |
| --- | --- | --- |
| `Start` | 없음 | — |
| `OnDestroy` | `AttendanceManager.Instance`가 먼저 사라짐 | 구독 해제를 건너뛴다 (`UI_AttendancePopup.OnDestroy`와 같다) |
| `OnAttendanceChanged` | 없음 | — |
| `RefreshRedDot` | 없음 | — |

## 테스트 시나리오

- 테스트 파일: 없음
- 이번 이슈의 「EditMode 테스트」 완료 조건은 "없음. 판정은 이슈 2의 `CanClaim` 테스트로 확인한다"이다. 더하는 멤버가 모두 MonoBehaviour UI라 EditMode 테스트로 부를 수 있는 멤버가 없으므로 시나리오를 만들지 않는다.

## 완료 조건 대조

| 완료 조건 (EditMode 테스트) | 시나리오 |
| --- | --- |
| 없음. 판정은 이슈 2의 `CanClaim` 테스트로 확인한다. | 없음 (이슈 2의 `Attendance.CanClaim` 시나리오가 덮는다) |

## Play로 확인

- [x] Given 오늘 받을 수 있는 계정 / When 로그인해 GameScene에 들어가면 / Then 출석 창이 자동으로 열리고 `RedDot`이 켜져 있다.
- [x] Given 오늘 이미 받은 계정 / When 로그인해 GameScene에 들어가면 / Then 출석 창이 열리지 않고 `RedDot`이 꺼져 있다.
- [x] Given 자동으로 열린 출석 창 / When `ClaimButton`을 누르면 / Then `RedDot`이 바로 꺼진다.
- [ ] Given 오늘 받을 수 있는 상태로 창을 닫은 뒤 / When 앱을 내렸다가 다시 올리면 / Then 출석 창은 자동으로 열리지 않고 `RedDot`은 켜진 채다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | EditMode 완료 조건 없음, 시나리오 0 |
| Red | SKIP | EditMode 완료 조건 없음 |
| Green | SKIP | EditMode 완료 조건 없음 |
| 화면 연결 | OK (1회째) | 컴파일 오류 0, 테스트 121개 통과 |
| Play 확인 | OK (1회째) | 통과 3 · 실패 0 · 사람 확인 1 |
| 완료 조건 검증 | OK | EditMode ✅ 0 / ⚠️ 0 / ❌ 0, Play ✅ 4 / ⚠️ 0 / ❌ 0 |
| Refactor | OK | 1개 중 1개 적용, 121개 통과(기준선과 같음), Play 재확인 OK |
| 커밋 | (커밋 뒤 해시는 최종 보고에) | |

### 화면 연결에서 정한 것

- _redDot는 HUD 프리팹 에셋 안의 AttendanceButton/RedDot에 연결함 (씬 인스턴스 오버라이드 아님). _popup은 원래대로 씬 오버라이드로 둠: 출석 창이 HUD 프리팹 밖에 있어 프리팹에서는 연결할 수 없음
- AssetDatabase.SaveAssets 때문에 같이 저장된 TMP 동적 글꼴 에셋(LilitaOne SDF, ONE-Mobile-POP SDF)의 변경은 범위 밖이라 git으로 되돌림

### Play 확인 결과

- [x] Given 오늘 받을 수 있는 계정 / When 로그인해 GameScene에 들어가면 / Then 출석 창이 자동으로 열리고 `RedDot`이 켜져 있다.
  - 본 값: scene=GameScene, CanClaim=true, UI_AttendancePopup.activeInHierarchy=true, AttendanceButton/RedDot.activeInHierarchy=true, ClaimButton.interactable=true, 새 오류 0
- [x] Given 오늘 이미 받은 계정 / When 로그인해 GameScene에 들어가면 / Then 출석 창이 열리지 않고 `RedDot`이 꺼져 있다.
  - 본 값: Play 재시작 후 같은 계정 로그인, claimed=1, last=2026-12-08, UI_AttendancePopup.activeInHierarchy=false, AttendanceButton/RedDot.activeInHierarchy=false, 새 오류 0
- [x] Given 자동으로 열린 출석 창 / When `ClaimButton`을 누르면 / Then `RedDot`이 바로 꺼진다.
  - 본 값: ClaimButton 포인터 클릭 바로 뒤 RedDot.activeInHierarchy=false, 창은 열린 채, ClaimButton.interactable=false, 새 오류 0
- [ ] (사람 확인) Given 오늘 받을 수 있는 상태로 창을 닫은 뒤 / When 앱을 내렸다가 다시 올리면 / Then 출석 창은 자동으로 열리지 않고 `RedDot`은 켜진 채다.
  - Editor에서 못 한 이유: 앱 백그라운드·복귀는 Editor에서 할 수 없음(OnApplicationPause 흉내로는 popup=false, RedDot=true, 새 오류 0)
  - 볼 것: 실제 기기에서 오늘 받을 수 있는 계정으로 로그인한다. 자동으로 열린 출석 창을 CloseButton으로 닫고 홈 버튼으로 앱을 내린 뒤 다시 앱으로 돌아온다. 출석 창이 열리지 않고 HUD의 AttendanceButton/RedDot이 켜진 채인지 본다
