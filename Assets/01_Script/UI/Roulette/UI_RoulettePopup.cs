using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 팝업을 열고 닫으며, 칸 젬 숫자·남은 횟수·안내 문구·버튼 상태를 그리고, 돌리기 버튼으로 휠을 돌려 멈추면 젬을 받는 UI 클래스.
public class UI_RoulettePopup : MonoBehaviour
{
    // 휠이 멈출 때까지 최소로 도는 바퀴 수.
    private const int SpinTurns = 5;

    // 열었고 남은 횟수가 1 이상일 때 MessageText 문구.
    private const string CanSpinMessage = "돌리기를 눌러 젬을 받으세요!";

    // 열었고 남은 횟수가 0일 때 MessageText 문구.
    private const string AllSpentMessage = "오늘은 모두 돌렸어요. 내일 또 오세요!";

    // 도는 중일 때 MessageText 문구.
    private const string SpinningMessage = "돌리는 중...";

    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;

    // 남은 횟수를 "남은 횟수: N/하루횟수"로 적는 RemainingText.
    [SerializeField] private TextMeshProUGUI _remainingText;

    // 상태를 알리는 MessageText.
    [SerializeField] private TextMeshProUGUI _messageText;

    // 돌리는 Wheel. Ring, Pin, Hub는 돌지 않는다.
    [SerializeField] private RectTransform _wheel;

    // Amount0~Amount5를 0번 칸부터 차례로 연결한다.
    [SerializeField] private TextMeshProUGUI[] _amountTexts;

    // 완료 유스케이스. 팝업이 꺼진 채 Open이 먼저 불려도 쓸 수 있게 필드 초기화로 만든다.
    private readonly CompleteRouletteSpinUseCase _completeUseCase = new CompleteRouletteSpinUseCase();

    // 방금 받은 젬 개수. 표시용이며 없으면 0. Open이 0으로 되돌린다.
    private int _lastGemAmount;

    // 도는 중인 휠 트윈.
    private Tween _spinTween;

    private void Awake()
    {
        // 돌리기 버튼과 닫기 버튼을 누르면 각각 돌리고 닫는다.
        _spinButton.onClick.AddListener(OnSpinButtonClicked);
        _closeButton.onClick.AddListener(Close);

        // 룰렛 기록이나 도는 중 상태가 바뀌면 다시 그린다.
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;
    }

    private void OnDestroy()
    {
        // 도는 중이던 트윈을 끝낸다.
        _spinTween?.Kill();

        // 버튼 연결을 해제한다.
        _spinButton.onClick.RemoveListener(OnSpinButtonClicked);
        _closeButton.onClick.RemoveListener(Close);

        // 매니저가 먼저 사라졌을 수 있으니 확인하고 구독을 해제한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }
    }

    public void Open()
    {
        // 그리기 전에 날짜가 바뀌었는지 매니저에 확인을 요청한다.
        RouletteManager.Instance.CheckDateChanged();

        // 지난번에 받은 젬 문구는 지운다.
        _lastGemAmount = 0;

        // 칸마다 젬 개수를 적는다.
        DrawAmounts();

        // 지금 룰렛 기록으로 그린다.
        Refresh();

        // 팝업을 켠다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 팝업을 끈다.
        gameObject.SetActive(false);
    }

    private void DrawAmounts()
    {
        // 칸 숫자가 6개로 연결되지 않았으면 그리지 않는다.
        if (_amountTexts == null || _amountTexts.Length != RouletteSettingsSO.SlotCount)
        {
            Debug.LogError($"{nameof(UI_RoulettePopup)}: 칸 숫자는 {RouletteSettingsSO.SlotCount}개를 연결해야 합니다. (지금 {(_amountTexts == null ? 0 : _amountTexts.Length)}개)");
            return;
        }

        // 0번 칸부터 설정의 젬 개수를 큰 숫자 표기로 적는다.
        IReadOnlyList<int> gemAmounts = RouletteManager.Instance.Settings.GemAmounts;
        for (int i = 0; i < _amountTexts.Length; i++)
        {
            _amountTexts[i].text = ((double)gemAmounts[i]).ToFormattedString();
        }
    }

    // 지금 매니저 값으로 텍스트와 버튼 상태를 모두 다시 그린다. 몇 번 불려도 같은 결과다.
    private void Refresh()
    {
        // 매니저에서 룰렛 기록, 오늘 날짜, 도는 중인지를 받는다.
        RouletteManager manager = RouletteManager.Instance;
        IReadOnlyRoulette roulette = manager.Get();
        int remaining = roulette.GetRemainingCount(manager.GetToday());
        bool isSpinning = manager.IsSpinning;

        // 남은 횟수를 적는다. 도는 중에는 멈출 때까지 줄지 않으므로 누르기 전 숫자 그대로다.
        _remainingText.text = $"남은 횟수: {remaining}/{roulette.DailyCount}";

        // 문구는 도는 중 → 방금 받은 결과 → 남은 횟수 순서로 정한다.
        if (isSpinning)
        {
            _messageText.text = SpinningMessage;
        }
        else if (_lastGemAmount > 0)
        {
            _messageText.text = $"젬 {((double)_lastGemAmount).ToFormattedString()}개를 받았어요!";
        }
        else
        {
            _messageText.text = remaining >= 1 ? CanSpinMessage : AllSpentMessage;
        }

        // 돌리기 버튼은 도는 중이 아니고 남은 횟수가 있을 때만, 닫기 버튼은 도는 중이 아닐 때만 누를 수 있다.
        _spinButton.interactable = !isSpinning && remaining >= 1;
        _closeButton.interactable = !isSpinning;
    }

    private void OnSpinButtonClicked()
    {
        // 매니저에 시작을 요청한다. 도는 중이거나 남은 횟수가 없으면 아무 일도 없다.
        if (!RouletteManager.Instance.TryStartSpin(out int slot))
        {
            return;
        }

        // 휠을 돌린다. 다시 그리기는 OnRouletteChanged가 맡는다.
        SpinWheel(slot);
    }

    private void SpinWheel(int slot)
    {
        // 지금 각도에서 이어서 돌아 slot번 칸이 Pin 아래에 서는 끝 각도를 구한다.
        float endAngle = RouletteWheelAngle.GetSpinEndAngle(_wheel.localEulerAngles.z, slot, SpinTurns);

        // 회전 시간 동안 점점 느려지며 돌고, 끝나면 완료 처리를 한다.
        _spinTween?.Kill();
        _spinTween = _wheel
            .DOLocalRotate(new Vector3(0f, 0f, endAngle), RouletteManager.Instance.Settings.SpinDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.OutCubic)
            .OnComplete(OnSpinCompleted);
    }

    private void OnSpinCompleted()
    {
        // 트윈이 끝났으므로 비운다.
        _spinTween = null;

        // 유스케이스로 기록 저장 → 젬 지급 → 예정 결과 지우기를 하고 받은 젬 개수를 기억한다.
        _lastGemAmount = _completeUseCase.Execute();

        // 받은 결과 문구까지 포함해 다시 그린다.
        Refresh();
    }

    private void OnRouletteChanged()
    {
        // 룰렛 기록이나 도는 중 상태가 바뀌었으니 다시 그린다.
        Refresh();
    }
}
