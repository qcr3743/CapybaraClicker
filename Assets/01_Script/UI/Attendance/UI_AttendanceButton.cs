using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 누르면 출석 창을 여는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    // 누르면 여는 출석 창
    [SerializeField] private UI_AttendancePopup _popup;

    private void Awake()
    {
        // 버튼을 누르면 출석 창을 연다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 해제한다.
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        // 출석 창을 연다.
        _popup.Open();
    }
}
