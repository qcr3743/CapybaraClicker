using System;
using UnityEngine;

// 피버 기획 값 연결을 확인해 Fever를 만들어 들고, 손 클릭과 흐른 시간으로 피버 상태가 바뀌면 알리며 지금 대미지 배율을 내보내는 매니저. 저장하지 않는다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSettingsSO _settings;

    // 피버 엔티티. 이 매니저만 들고 있다.
    private Fever _fever;

    // 누른 횟수나 피버 상태가 바뀌면 알린다. 누가 듣는지는 모른다.
    public event Action OnFeverChanged;

    // 지금 대미지 배율 (Fever.DamageMultiplier: 피버 중이면 기획 값의 배율, 아니면 1)
    public double DamageMultiplier => _fever.DamageMultiplier;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 생겨 제거되는 인스턴스면 아무것도 하지 않는다.
        if (Instance != this)
        {
            return;
        }

        // 기획 값이 연결되지 않았으면 쓸 수 없다.
        if (_settings == null)
        {
            throw new InvalidOperationException($"{nameof(FeverManager)}: 피버 기획 값(FeverSettingsSO)이 연결되지 않았습니다.");
        }

        // 기획 값으로 피버를 만든다. 값의 범위는 Fever 생성자가 검사한다. 계정은 확인하지 않는다(ADR-005).
        _fever = new Fever(_settings.RequiredClicks, _settings.Duration, _settings.DamageMultiplier);
    }

    public IReadOnlyFever Get()
    {
        // 피버 상태를 읽기 전용으로 돌려준다.
        return _fever;
    }

    public void AddClick()
    {
        // 누른 횟수나 피버 상태가 바뀌지 않았으면(피버 중이면) 알리지 않는다.
        if (!_fever.TryAddClick())
        {
            return;
        }

        // 누른 횟수나 피버 상태가 바뀌었음을 구독자에게 알린다.
        OnFeverChanged?.Invoke();
    }

    private void Update()
    {
        // 흐른 시간만큼 피버를 줄인다.
        Tick();
    }

    private void Tick()
    {
        // 피버가 아니면 바뀌지 않았으므로 알리지 않는다(ADR-003: 게임 시간으로 잰다).
        if (!_fever.Tick(Time.deltaTime))
        {
            return;
        }

        // 남은 시간이 줄었거나 피버가 끝났음을 구독자에게 알린다(ADR-004).
        OnFeverChanged?.Invoke();
    }
}
