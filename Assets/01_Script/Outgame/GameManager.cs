using System;
using UnityEngine;

// 클릭 파워, 자동 파워와 골드·젬을 들고 있는 게임 전역 관리자
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;
    private double _gold;
    private double _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
    public double Gold => _gold;
    public double Gem => _gem;

    // 골드나 젬이 바뀌면 알린다. 누가 듣는지는 모른다
    public event Action OnCurrencyChanged;

    // 규칙 1.매니저는 UI를 모른다
    // 규칙 2. 
    
    public void AddGold(double amount)
    {
        if (amount <= 0)
        {
            return;
        }
        
        // 골드를 더한다
        _gold += amount;

        // 재화가 바뀌었음을 구독자에게 알린다
        OnCurrencyChanged?.Invoke();

        Debug.Log($"Gold: {_gold}");
    }
}
