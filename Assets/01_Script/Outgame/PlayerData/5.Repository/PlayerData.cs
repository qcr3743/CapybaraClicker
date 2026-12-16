using System.Collections.Generic;

// 서버와 주고받을 플레이어 데이터 클래스
[System.Serializable]
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new Dictionary<CurrencyType, double>();
    public Dictionary<UpgradeType, int> upgrades = new Dictionary<UpgradeType, int>();
}
