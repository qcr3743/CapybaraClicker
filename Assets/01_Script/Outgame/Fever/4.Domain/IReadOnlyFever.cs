// 피버 게이지의 누른 횟수·필요 클릭 수·지속 시간·남은 시간·피버 여부·게이지 비율·표시 퍼센트·지금 대미지 배율을 읽기만 하는 약속.
public interface IReadOnlyFever
{
    // 필요 클릭 수 (1 이상)
    int RequiredClicks { get; }

    // 지속 시간(초, 0보다 큼)
    float Duration { get; }

    // 피버가 아닐 때 손 클릭으로 맞힌 횟수 (0~RequiredClicks)
    int ClickCount { get; }

    // 피버가 끝날 때까지 남은 게임 시간(초). 피버가 아니면 0
    float RemainingTime { get; }

    // 피버 중인지 (RemainingTime > 0)
    bool IsActive { get; }

    // 게이지 비율 (0~1). 피버가 아니면 ClickCount ÷ RequiredClicks, 피버 중이면 RemainingTime ÷ Duration (float 나눗셈)
    float GaugeRatio { get; }

    // 표시 퍼센트. 피버가 아니면 정수 나눗셈 ClickCount * 100 / RequiredClicks,
    // 피버 중이면 Mathf.FloorToInt(RemainingTime * 100f / Duration) (prd.md ADR-006)
    int DisplayPercent { get; }

    // 지금 대미지 배율. 피버 중이면 기획 값의 배율, 아니면 1
    double DamageMultiplier { get; }
}
