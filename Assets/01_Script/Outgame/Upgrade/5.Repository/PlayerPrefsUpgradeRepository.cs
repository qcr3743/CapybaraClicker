using System;
using UnityEngine;

// 업그레이드 레벨을 계정(이메일)마다 PlayerPrefs에 정수로 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    // 모든 키 앞에 붙는 말. 예: {이메일}_Upgrade_
    private readonly string _keyPrefix;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 값인지 알 수 없으므로 만들지 않는다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소를 만들려면 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 계정마다 따로 저장하도록 키 앞에 이메일을 붙인다
        _keyPrefix = $"{email}_Upgrade_";
    }

    public int LoadLevel(UpgradeType type)
    {
        // 저장된 값이 없으면 레벨 0으로 시작한다
        return PlayerPrefs.GetInt(_keyPrefix + type, 0);
    }

    public void Save(Upgrade upgrade)
    {
        // 레벨을 정수로 적는다
        PlayerPrefs.SetInt(_keyPrefix + upgrade.Type, upgrade.Level);

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }
}
