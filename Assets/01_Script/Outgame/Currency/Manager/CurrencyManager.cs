using System;
using UnityEngine;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터를 관리(BREAD)
    
    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    public double  Get(CurrencyType type) => _balances[(int)type];
    
    // 재화가 바뀌면 바뀐 종류를 알린다. 누가 듣는지는 모른다
    public event Action<CurrencyType> OnCurrencyChanged;

    // 규칙 1.매니저는 UI를 모른다
    // 규칙 2. 
    
    public void Add(CurrencyType type, double amount)
    {
        if (amount <= 0)
        {
            return;
        }
        
        // 해당 종류의 잔액을 더한다
        _balances[(int)type] += amount;

        // 재화가 바뀌었음을 구독자에게 알린다
        OnCurrencyChanged?.Invoke(type);
    }
    
    public bool TrySpend(CurrencyType type, double amount)
    {
        // 0 이하면 뺄 것이 없으므로 실패로 돌려준다.
        if (amount <= 0)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        if (_balances[(int)type] < amount)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺀다.
        _balances[(int)type] -= amount;

        // 바뀐 종류를 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(type);

        return true;
    }
}
