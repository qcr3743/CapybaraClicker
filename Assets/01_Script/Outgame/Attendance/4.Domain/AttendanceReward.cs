using System;
using UnityEngine;

// 출석 보상 한 줄의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType => throw new NotImplementedException();

    public double Amount => throw new NotImplementedException();
}
