using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 변경 알림을 받아 게이지 Fill·Fill 스프라이트·Percent·Banner를 다시 그리는 화면.
public class UI_FeverGauge : MonoBehaviour
{
    // Gauge/Fill
    [SerializeField] private Image _fill;

    // Gauge/Percent
    [SerializeField] private TextMeshProUGUI _percent;

    // Banner (피버 중에만 켠다)
    [SerializeField] private GameObject _banner;

    // 피버가 아닐 때 Fill 스프라이트 (Main_FeverGaugeFill)
    [SerializeField] private Sprite _normalFillSprite;

    // 피버 중 Fill 스프라이트 (FeverGaugeFill_Fever)
    [SerializeField] private Sprite _feverFillSprite;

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

        // 피버 중이면 Banner를 켜고 Fill 스프라이트를 피버용으로 바꾼다
        _banner.SetActive(fever.IsActive);
        _fill.sprite = fever.IsActive ? _feverFillSprite : _normalFillSprite;
    }
}
