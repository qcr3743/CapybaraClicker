using System;
using UnityEngine;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 매니저의 역할은 재화 데이터를 관리(BREAD)
    
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    public Currency Get(CurrencyType type) => _balances[(int)type];
    
    // 재화가 바뀌면 바뀐 종류를 알린다. 누가 듣는지는 모른다
    public event Action<CurrencyType> OnCurrencyChanged;

    // 규칙 1.매니저는 UI를 모른다
    // 규칙 2.

    // 잔액을 저장하고 불러오는 곳. 어떻게 저장하는지는 모른다
    private ICurrencyRepository _repository;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 생겨 제거되는 인스턴스면 아무것도 하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 저장소를 정하고 모든 재화의 잔액을 불러와 Currency로 묶는다
        _repository = new PlayerPrefsCurrencyRepository();
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            CurrencyType type = (CurrencyType)i;
            _balances[i] = new Currency(type, _repository.Load(type));
        }
    }

    public void Add(Currency amount)
    {
        if (amount.IsZero)
        {
            return;
        }

        // 해당 종류의 잔액에 더한다
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(amount.Type, _balances[index].Amount);

        // 재화가 바뀌었음을 구독자에게 알린다
        OnCurrencyChanged?.Invoke(amount.Type);
    }
    
    public bool TrySpend(Currency cost)
    {
        // 0이면 뺄 것이 없으므로 실패로 돌려준다.
        if (cost.IsZero)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺀다.
        _balances[index] -= cost;

        // 바뀐 잔액을 저장한다
        _repository.Save(cost.Type, _balances[index].Amount);

        // 바뀐 종류를 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(cost.Type);

        return true;
    }
}
