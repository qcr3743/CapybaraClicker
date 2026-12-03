using TMPro;
using UnityEngine;

// GameManager의 재화 변경 이벤트를 구독해 골드·젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 이벤트를 구독한다
        GameManager.Instance.OnCurrencyChanged += Refresh;

        // 처음 값을 한 번 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // GameManager가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    public void Refresh()
    {
        // 골드와 젬을 텍스트에 적는다
        _goldText.text = GameManager.Instance.Gold.ToFormattedString();
        _gemText.text = GameManager.Instance.Gem.ToString("N0");
    }
}
