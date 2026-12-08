---
paths:
  - "Assets/01_Script/Ingame/**"
---

# 인게임 구조

카피바라를 때리는 흐름은 하나로 모인다.

```
Clicker (손 클릭)  ─┐
                    ├─> Capybara.Hit(damage, hitPosition, clickType)
AutoClicker (오리) ─┘      ├─ damage × FeverManager.Instance.DamageMultiplier (피버 중이면 배율, 아니면 1)
                           ├─ CurrencyManager.Instance.Add(골드 damage)
                           ├─ FeedbackContainer.PlayAll(ClickInfo)
                           │     └─ 각 IFeedback.Play(ClickInfo)
                           └─ FeverManager.Instance.AddClick() (손 클릭만, 맨 마지막)
```

피버 부분(`FeverManager`)은 `docs/features/fever/issues.md`의 이슈 1·2로 만든다.

| 클래스 | 하는 일 | 씬 위치 | 스크립트 |
| --- | --- | --- | --- |
| `Clicker` | `Pointer.current`의 누름이 끝난 프레임에 화면 좌표를 월드 좌표로 바꾸고, `Physics2D.OverlapPoint`로 `Capybara`를 찾아 `UpgradeManager.ClickPower`, `ClickType.Manual`로 때린다 | `--- Click ---/Clicker` | `Ingame/Click/Clicker.cs` |
| `AutoClicker` | `_interval`초마다 카피바라 중심을 `UpgradeManager.AutoPower`, `ClickType.Auto`로 때린다 | `--- Game ---/Duck` | `Ingame/Click/AutoClicker.cs` |
| `Capybara` | 넘겨받은 파워에 피버 배율을 곱한 대미지로 골드를 올리고, 이번 타격을 `ClickInfo`로 묶어 피드백에 넘긴 뒤, 손 클릭이면 피버 게이지를 채운다. 연출을 직접 하지 않는다 | `--- Game ---/Capybara` | `Ingame/Capybara/Capybara.cs` |
| `ClickInfo` | 타격 정보를 담은 읽기 전용 구조체: `Damage`(double), `HitPosition`(Vector2, 월드), `ClickType`(Manual/Auto) | | `Ingame/Click/ClickInfo.cs` |
| `FeedbackContainer` | `Awake`에서 자기와 자식의 `IFeedback`을 모아 두고 `PlayAll`로 차례로 재생한다 | `--- Game ---/Capybara/Visual` | `Ingame/Feedback/FeedbackContainer.cs` |

골드를 받는 `CurrencyManager`, 파워를 주는 `UpgradeManager`, 피버 배율을 주고 게이지를 채우는 `FeverManager`는 아웃게임이다. `.claude/rules/outgame.md`를 본다.

피드백(`IFeedback.Play(ClickInfo)` 구현, `Assets/01_Script/Ingame/Feedback/`):

| 피드백 | 연출 | 붙은 곳 | 손/오리 |
| --- | --- | --- | --- |
| `ScaleFeedback` | DOPunchScale로 움찔 | `Capybara/Visual` | 둘 다 |
| `FlashFeedback` | SpriteRenderer 색을 번쩍였다 되돌림 | `Capybara/Visual` | 둘 다 |
| `SoundFeedback` | 피치를 살짝 바꿔 효과음 재생 | `Capybara/Sound` | 둘 다 |
| `CameraShakeFeedback` | Main Camera를 DOShakePosition으로 흔듦 | `Capybara/Visual` | 손만 |
| `DamageFloaterFeedback` | 맞은 자리 + 랜덤 오프셋에 `DamageFloater`를 풀에서 꺼내 `Show` | `Capybara/Visual` | 둘 다 |
| `EffectFeedback` | 맞은 자리에 정확히 이펙트를 풀에서 꺼내고 수명 뒤 돌려보냄 | `Capybara/Visual` | 손만 |

- `DamageFloater`(`Ingame/DamageFloater/DamageFloater.cs`)는 `DamageFloater` 프리팹 루트에 붙는다. `Show(ClickInfo)`로 손 클릭은 흰색·크기 1, 오리 공격은 하늘색·크기 0.85로 튀어나오고 떠오르며 흐려진 뒤 `LeanPool.Despawn`으로 돌아간다. `IPoolable.OnDespawn`에서 Sequence를 끊는다.
- 풀은 `--- Manager ---/Pools` 아래 `Pool_DamageFloater`(DamageFloater 프리팹), `Pool_ClickEffect`(`Assets/02_Prefab/Effect/ClickEffect`)이며 둘 다 Preload 10이다.

지킬 것:
- 새 타격 연출은 `Capybara`를 고치지 않고 `IFeedback` 구현을 `FeedbackContainer` 아래(`Capybara/Visual` 등)에 붙여 추가한다. `/add-feedback` Skill을 쓴다.
- 피드백은 `ClickInfo`만 보고 동작한다. 서로, 또는 `Capybara`·매니저를 참조하지 않고 게임 데이터를 바꾸지 않는다. 손과 오리를 나누려면 `ClickInfo.ClickType`을 본다.
- 타격으로 얻는 골드는 `Capybara.Hit`의 `CurrencyManager.Add` 한 곳에서만 더한다. 파워는 `UpgradeManager`에서 읽고 따로 저장해 두지 않는다.
- 피버 배율은 `Capybara.Hit`에서 한 번만 곱한다(`Clicker`·`AutoClicker`에서 곱하지 않는다). `FeverManager.AddClick()`은 골드·피드백 뒤 맨 마지막에 손 클릭일 때만 부른다. 이 순서라야 게이지를 가득 채운 클릭이 보통 대미지가 되므로 바꾸지 않는다(`docs/features/fever/prd.md` ADR-002).
- `FeedbackContainer`는 시작할 때 한 번만 피드백을 모으므로, Play 중에 붙이거나 비활성 자식에 붙인 피드백은 재생되지 않는다.
