using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 변경 알림을 받아 게이지 Fill과 Percent를 다시 그리는 화면.
public class UI_FeverGauge : MonoBehaviour
{
    // Gauge/Fill
    [SerializeField] private Image _fill;

    // Gauge/Percent
    [SerializeField] private TextMeshProUGUI _percent;

    private void Start()
    {
        // 피버 변경 이벤트를 구독한다
        FeverManager.Instance.OnFeverChanged += Refresh;

        // 처음 상태를 한 번 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // FeverManager가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 피버 상태를 읽어 게이지 비율과 표시 퍼센트를 그린다
        IReadOnlyFever fever = FeverManager.Instance.Get();
        _fill.fillAmount = fever.GaugeRatio;
        _percent.text = fever.DisplayPercent + "%";
    }
}
