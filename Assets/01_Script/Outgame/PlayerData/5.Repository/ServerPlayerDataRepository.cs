using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 서버에서 받은 플레이어 데이터를 캐시에 들고, 재화와 업그레이드 레벨을 읽고 쓰는 저장소
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private string _token;

    public ServerPlayerDataRepository(string token)
    {
        _token = token;
    }
    
    // 로드 요청을 보내는 총 횟수(처음 1번 + 재시도 2번)
    private const int MaxLoadAttempts = 3;

    // 첫 재시도 전에 기다리는 기본 시간(초). 재시도할수록 2배로 늘어난다
    private const float RetryBaseDelaySeconds = 1f;

    // 대기 시간에 섞는 무작위 폭(±20%)
    private const float RetryJitterRatio = 0.2f;

    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 서버에 아직 보내지 않은 변경이 있는지
    private bool _isDirty;

    // 저장 요청이 서버로 나가 응답을 기다리는 중인지
    private bool _isSaving;

    // 저장 중에 새 저장 요청이 와서, 끝난 뒤 한 번 더 보내야 하는지
    private bool _isSaveQueued;

    public async UniTask LoadAsync()
    {
        for (int attempt = 1; attempt <= MaxLoadAttempts; attempt++)
        {
            // 서버에 플레이어 데이터를 요청한다
            ServerResponse response = await ServerApi.GetAsync("/player", _token);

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

    // 바뀔 때 3초를 기다리지 않고 바로 저장할 재화 종류인지 정한다. 즉시 저장 종류는 여기서만 바꾼다
    private static bool IsImmediateSave(CurrencyType type)
    {
        return type == CurrencyType.Gem;
    }

    // 주기 저장·백그라운드·종료에서 부른다. 저장할 것이 있을 때만 서버에 보낸다
    public void SaveIfDirty()
    {
        if (_isDirty)
        {
            RequestSaveAsync().Forget();
        }
    }

    // 서버 저장을 한 번에 하나만 보낸다. 저장 중에 또 요청이 오면 끝난 뒤 최신 데이터로 한 번만 더 보낸다
    private async UniTask RequestSaveAsync()
    {
        // 저장 중이면 끝난 뒤 한 번 더 보내도록 표시만 하고 돌아간다
        if (_isSaving)
        {
            _isSaveQueued = true;
            return;
        }

        _isSaving = true;
        try
        {
            do
            {
                _isSaveQueued = false;

                // 보낼 데이터를 직렬화하는 순간 저장할 것이 없다고 표시한다
                string json = JsonConvert.SerializeObject(_data);
                _isDirty = false;

                // 서버에 플레이어 데이터 전체를 보낸다
                ServerResponse response = await ServerApi.PostAsync("/player", json, _token);

                if (response.IsSuccess)
                {
                    Debug.Log("서버 저장 완료");
                }
                else
                {
                    // 실패하면 저장할 것이 남았다고 다시 표시하고 멈춘다. 다음 주기에 다시 시도한다
                    _isDirty = true;
                    Debug.LogWarning($"서버 저장에 실패했습니다. 다음 주기에 다시 시도합니다. (상태 코드 {response.StatusCode})");
                    break;
                }
            }
            while (_isSaveQueued);
        }
        finally
        {
            _isSaving = false;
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

        // 저장할 것이 있다고 표시한다.
        _isDirty = true;

        // 즉시 저장 종류(젬)만 바로 보낸다. 골드는 주기 저장을 기다린다.
        if (IsImmediateSave(currency.Type))
        {
            RequestSaveAsync().Forget();
        }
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

        // 저장할 것이 있다고 표시하고 바로 보낸다.
        _isDirty = true;
        RequestSaveAsync().Forget();
    }
}
