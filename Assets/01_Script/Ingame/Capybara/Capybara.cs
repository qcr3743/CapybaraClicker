using DG.Tweening;
using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponentInChildren<FeedbackContainer>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 데미지 {damage}");
        GameManager.Instance.AddGold(damage);

        _feedbackContainer.PlayAll();

        // 3. Sound
        
        // 4. Camera
    }
    
    
}
