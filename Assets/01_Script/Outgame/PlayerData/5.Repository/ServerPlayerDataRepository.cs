using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 서버에서 받은 플레이어 데이터를 캐시에 들고, 재화와 업그레이드 레벨을 읽고 쓰는 저장소
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player");

        if (response.IsSuccess)
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
        }
        else
        {
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }
    }

    public async UniTask SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json);
        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료");
        }
        else
        {
            Debug.Log("서버 저장 실패");
        }
    }
    

    // 재화 저장 및 불러오기
    public Currency Load(CurrencyType type)
    {
        // 처음 보는 종류는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        // 캐시의 잔액을 바꾼다.
        _data.currencies[currency.Type] = currency.Amount;
        SaveAsync().Forget();
    }

    // 업그레이드 레벨 저장 및 불러오기
    public int LoadLevel(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void Save(Upgrade upgrade)
    {
        // 캐시의 레벨을 바꾼다.
        _data.upgrades[upgrade.Type] = upgrade.Level;
        SaveAsync().Forget();
    }
}
