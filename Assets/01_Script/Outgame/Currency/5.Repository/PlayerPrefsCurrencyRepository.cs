using System;
using System.Globalization;
using UnityEngine;

// 재화 잔액을 계정(이메일)마다 PlayerPrefs에 문자열로 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    // 모든 키 앞에 붙는 말. 예: {이메일}_Currency_
    private readonly string _keyPrefix;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 값인지 알 수 없으므로 만들지 않는다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소를 만들려면 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 계정마다 따로 저장하도록 키 앞에 이메일을 붙인다
        _keyPrefix = $"{email}_Currency_";
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0으로 시작한다
        string key = _keyPrefix + type;
        if (!PlayerPrefs.HasKey(key))
        {
            return new Currency(type, 0d);
        }

        // PlayerPrefs에는 double이 없으므로 문자열을 double로 바꾼다. 읽을 수 없으면 0으로 둔다
        string saved = PlayerPrefs.GetString(key);
        double balance = double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) ? parsed : 0d;
        return new Currency(type, balance);
    }

    public void Save(Currency currency)
    {
        // 정밀도를 잃지 않도록 왕복 가능한 문자열로 적는다
        PlayerPrefs.SetString(_keyPrefix + currency.Type, currency.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }
}
