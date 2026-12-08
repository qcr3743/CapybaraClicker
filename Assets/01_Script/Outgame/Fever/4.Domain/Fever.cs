using System;

// 피버 게이지의 누른 횟수를 들고, 손 클릭으로 채우며 게이지 비율과 표시 퍼센트를 계산하는 엔티티.
public class Fever : IReadOnlyFever
{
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

        // 필요 클릭 수를 들고 누른 횟수 0으로 시작한다
        RequiredClicks = requiredClicks;
        ClickCount = 0;
    }

    public int RequiredClicks { get; }

    public int ClickCount { get; private set; }

    // 이번 이슈에서는 피버를 시작하지 않으므로 늘 false
    public bool IsActive => false;

    // ClickCount ÷ RequiredClicks (float 나눗셈)
    public float GaugeRatio => (float)ClickCount / RequiredClicks;

    // ClickCount * 100 / RequiredClicks (정수 나눗셈, ADR-006)
    public int DisplayPercent => ClickCount * 100 / RequiredClicks;

    // 누른 횟수가 필요 클릭 수보다 작으면 1 더하고 true, 이미 필요 클릭 수면 바꾸지 않고 false
    public bool TryAddClick()
    {
        // 이미 필요 클릭 수면 바꾸지 않고 false를 돌려준다
        if (ClickCount >= RequiredClicks)
        {
            return false;
        }

        // 누른 횟수를 1 더하고 true를 돌려준다
        ClickCount++;
        return true;
    }
}
