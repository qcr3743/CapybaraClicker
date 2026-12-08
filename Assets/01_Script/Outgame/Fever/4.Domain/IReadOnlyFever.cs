// 피버 게이지의 누른 횟수·필요 클릭 수·피버 여부·게이지 비율·표시 퍼센트를 읽기만 하는 약속.
public interface IReadOnlyFever
{
    // 필요 클릭 수 (1 이상)
    int RequiredClicks { get; }

    // 피버가 아닐 때 손 클릭으로 맞힌 횟수 (0~RequiredClicks)
    int ClickCount { get; }

    // 피버 중인지
    bool IsActive { get; }

    // 게이지 비율 (0~1). 피버가 아니면 ClickCount ÷ RequiredClicks (float 나눗셈)
    float GaugeRatio { get; }

    // 표시 퍼센트. 피버가 아니면 정수 나눗셈 ClickCount * 100 / RequiredClicks (prd.md ADR-006)
    int DisplayPercent { get; }
}
