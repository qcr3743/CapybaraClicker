using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    // 로그인한 이메일이 없을 때 돌아갈 씬
    private const string LoginSceneName = "LoginScene";

    // 매니저의 역할은 재화 데이터를 관리(BREAD)
    
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    public Currency Get(CurrencyType type) => _balances[(int)type];
    
    // 재화가 바뀌면 바뀐 종류를 알린다. 누가 듣는지는 모른다
    public event Action<CurrencyType> OnCurrencyChanged;

    // 규칙 1.매니저는 UI를 모른다
    // 규칙 2.

    // 잔액을 저장하고 불러오는 곳. 어떻게 저장하는지는 모른다
    private ICurrencyRepository _repository;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 생겨 제거되는 인스턴스면 아무것도 하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 로그인한 이메일을 받는다. 로그인하지 않고 GameScene을 바로 플레이했으면 없다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;

        if (string.IsNullOrEmpty(email))
        {
            // 이메일이 없으면 경고를 남기고 로그인 씬을 연다. 다른 매니저가 이미 열었으면 다시 열지 않는다
            Debug.LogWarning($"{nameof(CurrencyManager)}: 로그인한 이메일이 없어 재화를 불러올 수 없습니다. {LoginSceneName}을 엽니다.");
            if (!SceneManager.GetSceneByName(LoginSceneName).IsValid())
            {
                SceneManager.LoadScene(LoginSceneName);
            }
        }
        else
        {
            // 이메일을 넘겨 계정마다 따로 저장하는 저장소를 만든다
            _repository = new PlayerPrefsCurrencyRepository(email);
        }

        // 모든 재화의 잔액을 불러와 Currency로 묶는다. 저장소가 없으면 씬이 바뀌기 전까지 0으로 둔다
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            CurrencyType type = (CurrencyType)i;
            _balances[i] = new Currency(type, _repository != null ? _repository.Load(type) : 0d);
        }
    }

    public void Add(Currency amount)
    {
        if (amount.IsZero)
        {
            return;
        }

        // 해당 종류의 잔액에 더한다
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 잔액을 저장한다
        _repository.Save(amount.Type, _balances[index].Amount);

        // 재화가 바뀌었음을 구독자에게 알린다
        OnCurrencyChanged?.Invoke(amount.Type);
    }
    
    public bool TrySpend(Currency cost)
    {
        // 0이면 뺄 것이 없으므로 실패로 돌려준다.
        if (cost.IsZero)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        int index = (int)cost.Type;
        if (_balances[index] < cost)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺀다.
        _balances[index] -= cost;

        // 바뀐 잔액을 저장한다
        _repository.Save(cost.Type, _balances[index].Amount);

        // 바뀐 종류를 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(cost.Type);

        return true;
    }
}
