using System;
using UnityEngine;

// 출석 보상 한 줄. 몇 일차인지와 재화 종류·양을 담고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // SO 직렬화용. 이슈 3에서 SO와 함께 정리한다
    public AttendanceReward()
    {
    }

    // day일차 보상을 재화 종류와 양으로 만든다
    public AttendanceReward(int day, CurrencyType currencyType, double amount)
    {
        // 몇 일차인지 담는다.
        Day = day;

        // 재화 종류와 양을 담는다.
        _currencyType = currencyType;
        _amount = amount;
    }

    // 몇 일차 보상인지 (SO에서 읽은 줄은 0)
    public int Day { get; }

    public CurrencyType CurrencyType => _currencyType;

    public double Amount => _amount;
}
