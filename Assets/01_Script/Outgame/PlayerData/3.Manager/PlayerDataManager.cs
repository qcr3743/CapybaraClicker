using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    // 저장할 것이 있는지 확인해 서버에 보내는 주기(초)
    private const float AutoSaveIntervalSeconds = 3f;

    private ServerPlayerDataRepository _repository;
    private float _autoSaveTimer;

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

    private void Update()
    {
        TickAutoSave();
    }

    private void OnApplicationPause(bool isPaused)
    {
        // 백그라운드로 갈 때 저장할 것이 있으면 바로 보낸다.
        if (isPaused)
        {
            _repository?.SaveIfDirty();
        }
    }

    private void OnApplicationQuit()
    {
        // 종료할 때 저장할 것이 있으면 바로 보낸다.
        _repository?.SaveIfDirty();
    }

    private void TickAutoSave()
    {
        // 저장소가 없으면 시간을 세지 않는다.
        if (_repository == null)
        {
            return;
        }

        // 시간 배율과 상관없이 흐른 시간을 모은다.
        _autoSaveTimer += Time.unscaledDeltaTime;
        if (_autoSaveTimer < AutoSaveIntervalSeconds)
        {
            return;
        }

        // 주기가 되면 저장할 것이 있을 때만 보내고 타이머를 되돌린다.
        _autoSaveTimer = 0f;
        _repository.SaveIfDirty();
    }

    public async UniTask LoadAsync()
    {
        // 새 저장소를 지역 변수로 만들어 서버에서 데이터를 불러온다.
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository(AccountManager.Instance.AccessToken);
        await repository.LoadAsync();

        // 불러오기가 성공한 뒤에만 저장소를 바꾼다. 실패하면 예외가 나서 여기까지 오지 않는다.
        _repository = repository;
    }
}