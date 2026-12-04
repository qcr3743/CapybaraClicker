using TMPro;
using UnityEngine;

// CurrencyManager의 재화 변경 이벤트를 구독해 골드·젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 이벤트를 구독한다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 골드와 젬의 처음 값을 한 번씩 그린다
        Refresh(CurrencyType.Gold);
        Refresh(CurrencyType.Gem);
    }

    private void OnDestroy()
    {
        // CurrencyManager가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    public void Refresh(CurrencyType type)
    {
        // 바뀐 재화에 맞는 텍스트를 골라 잔액을 적는다 (골드가 아니면 젬 텍스트)
        TextMeshProUGUI text = type == CurrencyType.Gold ? _goldText : _gemText;
        text.text = CurrencyManager.Instance.Get(type).ToFormattedString();
    }
}
