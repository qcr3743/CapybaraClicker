using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 보상표를 받은 뒤에만 켜고, 누르면 출석 창을 열며, 오늘 받을 수 있을 때만 RedDot을 켜고, 보상표를 받았을 때 받을 수 있으면 출석 창을 한 번 여는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    // 누르면 여는 출석 창
    [SerializeField] private UI_AttendancePopup _popup;

    // 오늘 받을 수 있을 때만 켜는 HUD의 RedDot
    [SerializeField] private GameObject _redDot;

    private void Awake()
    {
        // 버튼을 누르면 출석 창을 연다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void Start()
    {
        // 출석 기록이 바뀌면 RedDot을 다시 그린다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;

        // 보상표를 이미 받았으면 바로 버튼을 켜고 입장 때 할 일을 한다.
        if (AttendanceManager.Instance.IsRewardsLoaded)
        {
            HandleRewardsLoaded();
            return;
        }

        // 받기 전에는 버튼을 끄고 RedDot을 끈 채, 받으면 알림을 받는다.
        _button.interactable = false;
        RefreshRedDot();
        AttendanceManager.Instance.OnRewardsLoaded += HandleRewardsLoaded;
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다.
        _button.onClick.RemoveListener(OnButtonClicked);

        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
            AttendanceManager.Instance.OnRewardsLoaded -= HandleRewardsLoaded;
        }
    }

    private void HandleRewardsLoaded()
    {
        // 보상표를 받았으니 버튼을 켜고 RedDot을 그린다.
        _button.interactable = true;
        RefreshRedDot();

        // GameScene에 들어와 보상표를 받은 이때 한 번만, 오늘 받을 수 있으면 출석 창을 연다.
        if (CanClaimToday())
        {
            _popup.Open();
        }
    }

    private void OnButtonClicked()
    {
        // 출석 창을 연다.
        _popup.Open();
    }

    private void OnAttendanceChanged()
    {
        // 출석 기록이 바뀌었으니 RedDot을 다시 그린다.
        RefreshRedDot();
    }

    private void RefreshRedDot()
    {
        // 보상표를 받기 전이면 끄고, 받은 뒤면 오늘 받을 수 있을 때만 켠다.
        _redDot.SetActive(AttendanceManager.Instance.IsRewardsLoaded && CanClaimToday());
    }

    private bool CanClaimToday()
    {
        // 매니저의 오늘 날짜로 지금 출석 기록이 받을 수 있는지 묻는다.
        return AttendanceManager.Instance.Get().CanClaim(AttendanceManager.Instance.GetToday());
    }
}
