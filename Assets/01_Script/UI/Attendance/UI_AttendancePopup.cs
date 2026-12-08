using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 열고 닫으며, 열 때 7칸에 보상을 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    // Slot1~Slot7을 하나씩 연결한다(Slot7은 Window/Days 밖).
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫는다.
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        // 닫기 버튼 연결을 해제한다.
        _closeButton.onClick.RemoveListener(Close);
    }

    public void Open()
    {
        // 칸이 7개로 연결되지 않았으면 그리지 않는다.
        if (_slots == null || _slots.Length != AttendanceRewardTableSO.DayCount)
        {
            Debug.LogError($"{nameof(UI_AttendancePopup)}: 칸은 {AttendanceRewardTableSO.DayCount}개를 연결해야 합니다. (지금 {(_slots == null ? 0 : _slots.Length)}개)");
            return;
        }

        // 매니저에서 7일치 보상을 받는다.
        IReadOnlyList<AttendanceReward> rewards = AttendanceManager.Instance.Rewards;

        // 1일차부터 차례대로 칸에 보상을 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetReward(rewards[i]);
        }

        // 창을 켠다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }
}
