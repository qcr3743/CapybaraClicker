using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public double Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0으로 시작한다
        string key = KeyPrefix + type;
        if (!PlayerPrefs.HasKey(key))
        {
            return 0d;
        }

        // PlayerPrefs에는 double이 없으므로 문자열을 double로 바꾼다. 읽을 수 없으면 0으로 둔다
        string saved = PlayerPrefs.GetString(key);
        return double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance) ? balance : 0d;
    }

    public void Save(CurrencyType type, double balance)
    {
        // 정밀도를 잃지 않도록 왕복 가능한 문자열로 적는다
        PlayerPrefs.SetString(KeyPrefix + type, balance.ToString("R", CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }
}
