using DG.Tweening;
using UnityEngine;

// 맞으면 대미지만큼 골드를 주고 피드백을 재생하는 카피바라
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponentInChildren<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 대미지만큼 골드를 얻는다
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage));

        // 이번 타격 정보를 묶어 피드백에 전달한다
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);
        _feedbackContainer.PlayAll(clickInfo);
    }
}
