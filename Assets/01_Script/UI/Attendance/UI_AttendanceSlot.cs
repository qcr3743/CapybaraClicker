using TMPro;
using UnityEngine;

// 출석 창의 칸 하나에 보상 양을 그리고 상태 자식을 켜고 끄는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    private const string GoldName = "골드";
    private const string GemName = "젬";

    [SerializeField] private TextMeshProUGUI _amountText;

    // Check, CheckIcon, DoneCover, Highlight, ReadyBg(Slot7은 ReadyGlow)
    [SerializeField] private GameObject[] _stateObjects;

    public void SetReward(AttendanceReward reward)
    {
        // 재화 종류를 한국어 이름으로 바꾼다.
        string currencyName = reward.CurrencyType == CurrencyType.Gold ? GoldName : GemName;

        // 양을 NumberExtension 표기로 줄여 "+10 젬"처럼 적는다.
        _amountText.text = $"+{reward.Amount.ToFormattedString()} {currencyName}";

        // 출석 기록은 아직 없으므로 상태 자식을 모두 끈다.
        foreach (GameObject stateObject in _stateObjects)
        {
            stateObject.SetActive(false);
        }
    }
}
