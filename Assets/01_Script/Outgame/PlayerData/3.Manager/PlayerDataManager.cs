using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private ServerPlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();
        // 중복으로 생겨 제거되는 인스턴스면 아무것도 하지 않는다.
        if (Instance != this)
        {
            return;
        }

        // DontDestroyOnLoad는 루트 오브젝트에만 먹으므로 묶음 밖으로 꺼낸 뒤 씬이 바뀌어도 남긴다.
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        _repository = new ServerPlayerDataRepository();
        await _repository.LoadAsync();
    }
}