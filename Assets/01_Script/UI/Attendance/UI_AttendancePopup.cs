using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 열고 닫으며, 7칸에 보상과 칸 상태, 받기 버튼 상태, 안내 문구를 그리고 받기 버튼으로 오늘 보상을 받는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    // 오늘 받을 수 있을 때 MessageText 문구.
    private const string CanClaimMessage = "오늘 출석 보상을 받으세요.";

    // 오늘 이미 받았을 때 MessageText 문구.
    private const string ClaimedMessage = "오늘 출석 보상을 받았어요. 내일 또 오세요!";

    // Slot1~Slot7을 하나씩 연결한다(Slot7은 Window/Days 밖).
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;

    // 오늘 보상 받기 버튼.
    [SerializeField] private Button _claimButton;

    // 받을 수 있는지와 받은 결과를 알리는 MessageText.
    [SerializeField] private TextMeshProUGUI _messageText;

    // 수령 유스케이스. 창이 꺼진 채 Open이 먼저 불려도 쓸 수 있게 필드 초기화로 만든다.
    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫는다.
        _closeButton.onClick.AddListener(Close);

        // 받기 버튼을 누르면 오늘 보상을 받는다.
        _claimButton.onClick.AddListener(OnClaimButtonClicked);

        // 출석 기록이 바뀌면 다시 그린다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;
    }

    private void OnDestroy()
    {
        // 닫기 버튼과 받기 버튼 연결을 해제한다.
        _closeButton.onClick.RemoveListener(Close);
        _claimButton.onClick.RemoveListener(OnClaimButtonClicked);

        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
        }
    }

    public void Open()
    {
        // 그리기 전에 날짜가 바뀌었는지 매니저에 확인을 요청한다.
        AttendanceManager.Instance.CheckDateChanged();

        // 지금 출석 기록으로 그린다.
        Refresh();

        // 창을 켠다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 칸이 7개로 연결되지 않았으면 그리지 않는다.
        if (_slots == null || _slots.Length != AttendanceRewardTableSO.DayCount)
        {
            Debug.LogError($"{nameof(UI_AttendancePopup)}: 칸은 {AttendanceRewardTableSO.DayCount}개를 연결해야 합니다. (지금 {(_slots == null ? 0 : _slots.Length)}개)");
            return;
        }

        // 매니저에서 7일치 보상, 출석 기록, 오늘 날짜를 받는다.
        IReadOnlyList<AttendanceReward> rewards = AttendanceManager.Instance.Rewards;
        IReadOnlyAttendance attendance = AttendanceManager.Instance.Get();
        DateTime today = AttendanceManager.Instance.GetToday();

        // 1일차부터 차례대로 칸에 보상과 상태를 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetReward(rewards[i]);
            _slots[i].SetState(attendance.GetSlotState(i + 1, today));
        }

        // 오늘 받을 수 있을 때만 받기 버튼을 누를 수 있게 하고, 그에 맞는 문구를 적는다.
        bool canClaim = _claimUseCase.CanExecute();
        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? CanClaimMessage : ClaimedMessage;
    }

    private void OnClaimButtonClicked()
    {
        // 유스케이스로 오늘 보상을 받는다. 다시 그리기는 OnAttendanceChanged가 맡는다.
        _claimUseCase.Execute();
    }

    private void OnAttendanceChanged()
    {
        // 출석 기록이 바뀌었으니 다시 그린다.
        Refresh();
    }
}
