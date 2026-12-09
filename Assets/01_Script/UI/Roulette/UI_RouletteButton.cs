using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼을 누르면 룰렛 팝업을 열고, 돌릴 수 있을 때만 RedDot을 켜는 UI 클래스. 팝업을 자동으로 열지 않는다.
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    // 누르면 여는 룰렛 팝업
    [SerializeField] private UI_RoulettePopup _popup;

    // 돌릴 수 있을 때만 켜는 RedDot
    [SerializeField] private GameObject _redDot;

    private void Awake()
    {
        // 버튼을 누르면 룰렛 팝업을 연다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void Start()
    {
        // 룰렛 기록이 바뀌면 RedDot을 다시 그린다.
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;

        // 지금 룰렛 기록으로 RedDot을 그린다.
        RefreshRedDot();
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다.
        _button.onClick.RemoveListener(OnButtonClicked);

        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }
    }

    private void OnButtonClicked()
    {
        // 남은 횟수가 0이어도 팝업은 연다.
        _popup.Open();
    }

    private void OnRouletteChanged()
    {
        // 룰렛 기록이 바뀌었으니 RedDot을 다시 그린다.
        RefreshRedDot();
    }

    private void RefreshRedDot()
    {
        // 매니저의 오늘 날짜로 돌릴 수 있을 때만 RedDot을 켠다.
        RouletteManager manager = RouletteManager.Instance;
        _redDot.SetActive(manager.Get().CanSpin(manager.GetToday()));
    }
}
