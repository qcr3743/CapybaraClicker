using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 기획 테이블과 저장된 레벨로 업그레이드를 만들고 레벨을 관리하는 매니저. 구매는 하지 않는다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    // 로그인한 이메일이 없을 때 돌아갈 씬.
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 레벨을 저장하고 불러오는 곳. 어떻게 저장하는지는 모른다.
    private IUpgradeRepository _repository;

    // 업그레이드 레벨이 오르면 오른 업그레이드를 읽기 전용으로 알린다. 누가 듣는지는 모른다.
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워: (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 자동 파워: (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 생겨 제거되는 인스턴스면 아무것도 하지 않는다.
        if (Instance != this)
        {
            return;
        }

        // 테이블에 다섯 종류가 한 번씩 있는지 확인한다.
        ValidateSpecTable();

        // 로그인한 이메일을 받는다. 로그인하지 않고 GameScene을 바로 플레이했으면 없다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;

        if (string.IsNullOrEmpty(email))
        {
            // 이메일이 없으면 경고를 남기고 로그인 씬을 연다. 다른 매니저가 이미 열었으면 다시 열지 않는다.
            Debug.LogWarning($"{nameof(UpgradeManager)}: 로그인한 이메일이 없어 업그레이드 레벨을 불러올 수 없습니다. {LoginSceneName}을 엽니다.");
            if (!SceneManager.GetSceneByName(LoginSceneName).IsValid())
            {
                SceneManager.LoadScene(LoginSceneName);
            }
        }
        else
        {
            // 이메일을 넘겨 계정마다 따로 저장하는 저장소를 만든다.
            _repository = new PlayerPrefsUpgradeRepository(email);
        }

        // 테이블의 줄마다 저장된 레벨을 불러와 업그레이드를 만든다. 저장소가 없으면 씬이 바뀌기 전까지 레벨 0으로 둔다. 최대 레벨이 줄었으면 범위 안으로 맞춘다.
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            int savedLevel = _repository != null ? _repository.Load(spec.Type) : 0;
            int level = Mathf.Clamp(savedLevel, 0, spec.MaxLevel);
            _upgrades.Add(spec.Type, new Upgrade(spec, level));
        }
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 종류에 맞는 업그레이드를 읽기 전용으로 돌려준다. 레벨은 TryLevelUp으로만 올린다.
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 레벨을 올리지 못하면 실패로 돌려준다.
        if (!_upgrades[type].TryLevelUp())
        {
            return false;
        }

        // 오른 레벨을 저장한다.
        _repository.Save(type, _upgrades[type].Level);

        // 레벨이 올랐음을 구독자에게 알린다.
        OnUpgradeChanged?.Invoke(_upgrades[type]);
        return true;
    }

    private void ValidateSpecTable()
    {
        // 테이블이 연결되지 않았으면 만들 수 없다.
        if (_specTable == null)
        {
            throw new InvalidOperationException($"{nameof(UpgradeManager)}: 업그레이드 테이블(UpgradeSpecTableSO)이 연결되지 않았습니다.");
        }

        // 종류마다 몇 번 나오는지 센다.
        var counts = new Dictionary<UpgradeType, int>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 빠진 종류와 겹친 종류를 모은다.
        var missing = new List<UpgradeType>();
        var duplicated = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            counts.TryGetValue(type, out int count);
            if (count == 0)
            {
                missing.Add(type);
            }
            else if (count > 1)
            {
                duplicated.Add(type);
            }
        }

        // 정의되지 않은 종류가 들어 있는지 본다.
        var unknown = new List<UpgradeType>();
        foreach (UpgradeType type in counts.Keys)
        {
            if (!Enum.IsDefined(typeof(UpgradeType), type))
            {
                unknown.Add(type);
            }
        }

        // 하나라도 문제가 있으면 무엇이 문제인지 적어 예외를 던진다.
        if (missing.Count > 0 || duplicated.Count > 0 || unknown.Count > 0)
        {
            var problems = new List<string>();
            if (missing.Count > 0)
            {
                problems.Add($"빠진 종류: {string.Join(", ", missing)}");
            }
            if (duplicated.Count > 0)
            {
                problems.Add($"겹친 종류: {string.Join(", ", duplicated)}");
            }
            if (unknown.Count > 0)
            {
                problems.Add($"정의되지 않은 종류: {string.Join(", ", unknown)}");
            }
            throw new InvalidOperationException($"{nameof(UpgradeManager)}: 업그레이드 테이블 '{_specTable.name}'에 종류마다 한 줄씩 있어야 합니다. {string.Join(" / ", problems)}");
        }
    }
}
