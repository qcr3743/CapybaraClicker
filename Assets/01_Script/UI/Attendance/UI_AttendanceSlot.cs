using TMPro;
using UnityEngine;

// 출석 창의 칸 하나에 보상 양을 그리고 상태 자식을 켜고 끄는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    private const string GoldName = "골드";
    private const string GemName = "젬";

    [SerializeField] private TextMeshProUGUI _amountText;

    // 받음일 때 켠다: Check, CheckIcon, DoneCover
    [SerializeField] private GameObject[] _claimedObjects;

    // 오늘 받을 칸일 때 켠다: Highlight, ReadyBg (Slot7은 Highlight, ReadyGlow)
    [SerializeField] private GameObject[] _readyObjects;

    public void SetReward(AttendanceReward reward)
    {
        // 재화 종류를 한국어 이름으로 바꾼다.
        string currencyName = reward.CurrencyType == CurrencyType.Gold ? GoldName : GemName;

        // 양을 NumberExtension 표기로 줄여 "+10 젬"처럼 적는다.
        _amountText.text = $"+{reward.Amount.ToFormattedString()} {currencyName}";
    }

    public void SetState(AttendanceSlotState state)
    {
        // 받음 자식은 받음일 때만 켠다.
        foreach (GameObject claimedObject in _claimedObjects)
        {
            claimedObject.SetActive(state == AttendanceSlotState.Claimed);
        }

        // 오늘 받을 칸 자식은 오늘 받을 칸일 때만 켠다.
        foreach (GameObject readyObject in _readyObjects)
        {
            readyObject.SetActive(state == AttendanceSlotState.Ready);
        }
    }
}
