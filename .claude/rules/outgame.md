---
paths:
  - "Assets/01_Script/Outgame/**"
  - "Assets/01_Script/UI/**"
---

# 아웃게임 구조

재화, 업그레이드, 앞으로 만들 계정·출석 같은 아웃게임 기능은 모두 이 구조를 따른다.

## 폴더

- 기능(도메인)마다 폴더를 나누고, 그 안을 계층 폴더로 나눈다: `Outgame/<도메인>/{2.UseCase, 3.Manager, 4.Domain, 5.Repository}/`. 앞의 번호는 아래 다섯 계층의 번호다(1.Presentation은 `UI/`에 따로 둔다). 예: `Outgame/Upgrade/3.Manager/`.
- 화면 코드는 `UI/<도메인>/`에 둔다. 예: `UI/Currency/`. 쓰지 않는 계층은 폴더를 만들지 않는다.
- 여러 도메인이 함께 쓰는 코드(싱글톤 베이스, 숫자 표기)는 `Core/`에 둔다.

## 다섯 계층

1. **Presentation(UI)**: 데이터를 화면에 그리고 입력을 받는다. 매니저 이벤트를 구독해 알림이 올 때만 다시 그리고, `Update`에서 매 프레임 갱신하지 않는다. 구독은 오브젝트가 사라질 때 해제한다.
2. **UseCase**: "골드를 쓰고 레벨을 올린다"처럼 여러 매니저가 함께하는 일 하나를 맡는다. 매니저 하나로 끝나는 일이면 만들지 않는다.
3. **Manager**: 도메인 하나의 데이터를 들고 바꾸는 유일한 곳이다. 바꾼 뒤 저장소에 저장하고 `event Action`으로 알린다. `SingletonBehaviour<T>`를 상속한다.
4. **Domain**: 규칙과 계산만 한다. 씬·UI·저장 방식을 모른다. 기획 값 ScriptableObject도 여기에 둔다.
5. **Repository**: 데이터를 저장하고 불러오기만 한다. 규칙이나 계산을 넣지 않는다.

## 참조 방향

- 위에서 아래로만 참조한다: UI → UseCase → Manager → Domain. Manager는 Repository를 인터페이스로만 참조하고, Repository는 Domain의 타입(종류 enum 등)만 쓴다.
- 아래 계층은 위 계층을 모른다. Manager는 UI와 UseCase를, Domain은 Manager를 참조하지 않는다. 매니저끼리도 참조하지 않는다.

예외:
- 아래에서 위로 알릴 때는 참조 대신 이벤트를 쓴다. Manager가 이벤트를 열고 UI가 구독한다.
- 읽기와 이벤트 구독은 UI가 UseCase를 거치지 않고 Manager에 바로 한다. 값을 바꾸는 일은 UseCase나 Manager의 메서드로만 한다.
- 인게임 코드도 Manager의 공개 메서드를 바로 부를 수 있다. 예: 타격 골드를 `CurrencyManager.Add`로 더한다.
- 저장소 구현 클래스는 Manager의 `Awake` 한 곳만 안다. 예: `_repository = new PlayerPrefsCurrencyRepository();`.

## 구성 요소

- **값 객체** (Domain): 만든 뒤 바뀌지 않는 `readonly struct`다. 잘못된 값(음수, NaN 등)은 생성자가 막고, 계산하면 새 값을 돌려준다. 모든 값이 같으면 같은 것으로 본다. 예: `Currency`.
- **엔티티** (Domain): 구별하는 키(종류 등)가 같으면 같은 것으로 본다. 상태는 자기 메서드로만 바꾸고, 생성자와 메서드에서 범위를 검사한다. 밖으로는 읽기 전용 인터페이스로만 내보낸다. 예: `Upgrade`와 `IReadOnlyUpgrade`.
- **저장소** (Repository): `I<도메인>Repository` 인터페이스에 키별 `Load`·`Save`만 둔다. 구현은 인터페이스 뒤에 숨기고, 저장된 값이 없거나 읽을 수 없으면 기본값을 돌려준다. `Save`는 Manager가 값을 바꾼 뒤에만 부른다.
- **유스케이스** (UseCase): MonoBehaviour가 아닌 일반 클래스이고 상태를 들지 않는다. `CanExecute`로 실행할 수 있는지 알려 UI가 버튼 상태를 정하고, `Execute`는 다시 확인한 뒤 매니저 메서드를 차례로 부른다. 알림은 매니저 이벤트에 맡긴다.
- **매니저 데이터**: 밖으로는 값 객체나 읽기 전용 인터페이스로 내보낸다. 파워처럼 저장된 값에서 나오는 값은 따로 저장하지 않고 읽을 때마다 계산한다.

## 인게임과 만나는 곳

| 매니저 | 하는 일 | 씬 위치 | 스크립트 |
| --- | --- | --- | --- |
| `CurrencyManager` | 골드·젬 잔액을 갖고 저장하며, 바뀌면 `OnCurrencyChanged`로 알린다. `Capybara.Hit`이 `Add`로 골드를 더한다 | `--- Manager ---/CurrencyManager` | `Outgame/Currency/3.Manager/CurrencyManager.cs` |
| `UpgradeManager` | 업그레이드 레벨을 갖고, `ClickPower`·`AutoPower`를 읽을 때마다 레벨로 계산한다. `Clicker`·`AutoClicker`가 읽는다 | `--- Manager ---/UpgradeManager` | `Outgame/Upgrade/3.Manager/UpgradeManager.cs` |
| `FeverManager` | 피버 게이지(누른 횟수)와 남은 시간을 갖고, 바뀌면 `OnFeverChanged`로 알린다(피버 중에는 매 프레임). 저장하지 않는다. `Capybara.Hit`이 `DamageMultiplier`를 읽고, 손 클릭이면 `AddClick`을 부른다 | `--- Manager ---/FeverManager` | `Outgame/Fever/3.Manager/FeverManager.cs` |
