using UnityEngine;

// 클릭 파워, 자동 파워와 골드·젬을 들고 있는 게임 전역 관리자
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;
    [SerializeField] private double _gold;
    [SerializeField] private double _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        if (amount <= 0)
        {
            return;
        }
        
        // 골드를 더한다
        _gold += amount;
        
        Debug.Log($"Gold: {_gold}");
    }
}
