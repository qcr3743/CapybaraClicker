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
        // 새 저장소를 지역 변수로 만들어 서버에서 데이터를 불러온다.
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository();
        await repository.LoadAsync();

        // 불러오기가 성공한 뒤에만 저장소를 바꾼다. 실패하면 예외가 나서 여기까지 오지 않는다.
        _repository = repository;
    }
}