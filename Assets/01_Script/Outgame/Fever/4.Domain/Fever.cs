using System;
using UnityEngine;

// 피버 게이지의 누른 횟수와 남은 시간을 들고, 손 클릭으로 채워 가득 차면 피버를 시작하고 흐른 시간만큼 줄여 끝내며 게이지 비율·표시 퍼센트·대미지 배율을 계산하는 엔티티.
public class Fever : IReadOnlyFever
{
    // 피버 중에 쓰는 기획 값의 대미지 배율
    private readonly double _damageMultiplier;

    // 필요 클릭 수 1 이상, 지속 시간·대미지 배율 0보다 큼을 검사하고 누른 횟수 0으로 시작한다
    public Fever(int requiredClicks, float duration, double damageMultiplier)
    {
        // 필요 클릭 수가 1보다 작으면 막는다
        if (requiredClicks < 1)
        {
            throw new ArgumentException($"필요 클릭 수는 1 이상이어야 합니다. (requiredClicks = {requiredClicks})", nameof(requiredClicks));
        }

        // 지속 시간이 0보다 크지 않으면(NaN 포함) 막는다
        if (!(duration > 0))
        {
            throw new ArgumentException($"지속 시간은 0보다 커야 합니다. (duration = {duration})", nameof(duration));
        }

        // 대미지 배율이 0보다 크지 않으면(NaN 포함) 막는다
        if (!(damageMultiplier > 0))
        {
            throw new ArgumentException($"대미지 배율은 0보다 커야 합니다. (damageMultiplier = {damageMultiplier})", nameof(damageMultiplier));
        }

        // 필요 클릭 수·지속 시간·대미지 배율을 들고 누른 횟수 0으로 시작한다
        RequiredClicks = requiredClicks;
        Duration = duration;
        _damageMultiplier = damageMultiplier;
        ClickCount = 0;
    }

    public int RequiredClicks { get; }

    // 지속 시간(초)
    public float Duration { get; }

    public int ClickCount { get; private set; }

    // 피버를 시작하면 Duration, 아니면 0
    public float RemainingTime { get; private set; }

    // 남은 시간이 0보다 크면 피버 중
    public bool IsActive => RemainingTime > 0;

    // 피버 중이면 RemainingTime ÷ Duration, 아니면 ClickCount ÷ RequiredClicks (float 나눗셈)
    public float GaugeRatio => IsActive ? RemainingTime / Duration : (float)ClickCount / RequiredClicks;

    // 피버 중이면 Mathf.FloorToInt(RemainingTime * 100f / Duration), 아니면 ClickCount * 100 / RequiredClicks (정수 나눗셈, ADR-006)
    public int DisplayPercent => IsActive ? Mathf.FloorToInt(RemainingTime * 100f / Duration) : ClickCount * 100 / RequiredClicks;

    // 피버 중이면 생성자에서 받은 대미지 배율, 아니면 1
    public double DamageMultiplier => IsActive ? _damageMultiplier : 1;

    // 누른 횟수가 필요 클릭 수보다 작으면 1 더하고, 필요 클릭 수에 닿으면 피버를 시작하고 true. 이미 필요 클릭 수면 바꾸지 않고 false
    public bool TryAddClick()
    {
        // 이미 필요 클릭 수면 바꾸지 않고 false를 돌려준다
        if (ClickCount >= RequiredClicks)
        {
            return false;
        }

        // 누른 횟수를 1 더한다
        ClickCount++;

        // 필요 클릭 수에 닿으면 남은 시간을 지속 시간으로 두어 피버를 시작한다
        if (ClickCount >= RequiredClicks)
        {
            RemainingTime = Duration;
        }

        // true를 돌려준다
        return true;
    }

    // deltaTime이 음수면 예외. 피버가 아니면 바꾸지 않고 false. 피버 중이면 남은 시간을 줄이고, 0 이하가 되면 남은 시간과 누른 횟수를 0으로 두어 피버를 끝내고 true
    public bool Tick(float deltaTime)
    {
        // 흐른 시간이 음수면 막는다
        if (deltaTime < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, $"흐른 시간은 음수일 수 없습니다. (deltaTime = {deltaTime})");
        }

        // 피버가 아니면 바꾸지 않고 false를 돌려준다
        if (!IsActive)
        {
            return false;
        }

        // 남은 시간에서 흐른 시간을 뺀다
        RemainingTime -= deltaTime;

        // 0 이하가 되면 남은 시간과 누른 횟수를 0으로 두어 피버를 끝낸다(넘친 시간은 버린다)
        if (RemainingTime <= 0)
        {
            RemainingTime = 0;
            ClickCount = 0;
        }

        // true를 돌려준다
        return true;
    }
}
