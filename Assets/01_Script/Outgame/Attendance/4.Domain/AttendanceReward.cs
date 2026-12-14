using System;
using UnityEngine;

// 출석 보상 한 줄의 기획 값. Inspector에서 넣거나 생성자로 만들고, 만든 뒤에는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType => _currencyType;

    public double Amount => _amount;

    public AttendanceReward(CurrencyType currencyType, double amount)
    {
        // 재화 종류와 양을 담는다. 값 검사는 7줄을 함께 보는 AttendanceRewardTableSO.Validate가 한다.
        _currencyType = currencyType;
        _amount = amount;
    }
}
