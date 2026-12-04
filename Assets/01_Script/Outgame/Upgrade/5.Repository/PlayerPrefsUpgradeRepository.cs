using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 정수로 저장하고 불러오는 저장소
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public int Load(UpgradeType type)
    {
        // 저장된 값이 없으면 레벨 0으로 시작한다
        return PlayerPrefs.GetInt(KeyPrefix + type, 0);
    }

    public void Save(UpgradeType type, int level)
    {
        // 레벨을 정수로 적는다
        PlayerPrefs.SetInt(KeyPrefix + type, level);

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }
}
