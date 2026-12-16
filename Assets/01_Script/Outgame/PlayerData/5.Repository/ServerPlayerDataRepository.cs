using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 서버에서 받은 플레이어 데이터를 캐시에 들고, 재화와 업그레이드 레벨을 읽고 쓰는 저장소
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 로드 요청을 보내는 총 횟수(처음 1번 + 재시도 2번)
    private const int MaxLoadAttempts = 3;

    // 첫 재시도 전에 기다리는 기본 시간(초). 재시도할수록 2배로 늘어난다
    private const float RetryBaseDelaySeconds = 1f;

    // 대기 시간에 섞는 무작위 폭(±20%)
    private const float RetryJitterRatio = 0.2f;

    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    public async UniTask LoadAsync()
    {
        for (int attempt = 1; attempt <= MaxLoadAttempts; attempt++)
        {
            // 서버에 플레이어 데이터를 요청한다
            ServerResponse response = await ServerApi.GetAsync("/player");

            // 성공하면 캐시에 담고 끝낸다
            if (response.IsSuccess)
            {
                _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
                return;
            }

            // 재시도해도 소용없는 실패(4xx 등)는 바로 실패 처리한다
            if (!IsRetryable(response.StatusCode))
            {
                throw new Exception($"서버 데이터 로드에 실패했습니다. (상태 코드 {response.StatusCode})");
            }

            // 마지막 시도였으면 재시도 없이 반복을 끝낸다
            if (attempt == MaxLoadAttempts)
            {
                break;
            }

            // 기본 대기 시간을 실패 횟수만큼 2배로 늘리고 ±20%를 섞어 대기 시간을 정한다
            float jitter = UnityEngine.Random.Range(1f - RetryJitterRatio, 1f + RetryJitterRatio);
            float delay = RetryBaseDelaySeconds * Mathf.Pow(2f, attempt - 1) * jitter;

            // 몇 번째 시도가 실패했고 몇 초 뒤에 다시 하는지 남긴다
            Debug.LogWarning($"플레이어 데이터 로드 {attempt}번째 시도 실패 (상태 코드 {response.StatusCode}). {delay:F1}초 후 재시도합니다.");

            // 정한 시간만큼 기다린 뒤 다음 시도로 넘어간다
            await UniTask.Delay(TimeSpan.FromSeconds(delay));
        }

        // 모든 시도가 실패하면 예외를 던진다
        throw new Exception($"서버 데이터 로드에 {MaxLoadAttempts}번 모두 실패했습니다.");
    }

    // 연결 실패·타임아웃(상태 코드 0)과 서버 오류(5xx)만 다시 시도할 만한 실패로 본다
    private static bool IsRetryable(long statusCode)
    {
        return statusCode == 0 || statusCode >= 500;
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
