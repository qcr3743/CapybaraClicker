using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 룰렛 설정을 연결·검사하고, 계정의 룰렛 기록을 불러와 읽기 전용으로 내보내며, 돌리기 시작과 기록·예정 결과 저장을 맡고 바뀌면 알리는 매니저.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    // 로그인한 이메일이 없을 때 돌아갈 씬.
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private RouletteSettingsSO _settings;

    // 룰렛 기록을 저장하고 불러오는 곳. 어떻게 저장하는지는 모른다.
    private IRouletteRepository _repository;

    // 룰렛 기록 엔티티. 이 매니저만 들고 있다.
    private Roulette _roulette;

    // 돌리기를 누른 날. 도는 중에만 있고 저장하지 않는다. 있으면 도는 중이다.
    private DateTime? _pressedDate;

    // 결과 칸을 뽑는 난수. 0 이상 1 미만을 돌려준다.
    // 기본 생성자는 시각(ms)으로 시드를 정하는데, 가까운 시드는 첫 몇 번의 값이 거의 같아 실행할 때마다 같은 칸이 나온다.
    // 그래서 값이 고르게 퍼지는 Guid 해시로 시드를 정한다.
    private readonly System.Random _random = new System.Random(Guid.NewGuid().GetHashCode());

    // 날짜가 바뀌었는지 알려 주는 감지기. Awake에서 만들고 저장하지 않는다.
    private DateChangeDetector _dateChangeDetector;

    // 룰렛 기록이나 도는 중 상태, 날짜가 바뀌면 알린다. 누가 듣는지는 모른다.
    public event Action OnRouletteChanged;

    // 칸별 젬 개수, 하루 무료 횟수, 회전 시간을 읽는 곳.
    public RouletteSettingsSO Settings => _settings;

    // 도는 중인지. 규칙과 화면이 같은 값을 본다.
    public bool IsSpinning => _pressedDate.HasValue;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 생겨 제거되는 인스턴스면 아무것도 하지 않는다.
        if (Instance != this)
        {
            return;
        }

        // 설정이 연결되지 않았으면 쓸 수 없다.
        if (_settings == null)
        {
            throw new InvalidOperationException($"{nameof(RouletteManager)}: 룰렛 설정(RouletteSettingsSO)이 연결되지 않았습니다.");
        }

        // 설정 값이 올바른지 확인한다. 잘못됐으면 예외로 멈춘다.
        _settings.Validate();

        // 로그인한 이메일을 받는다. 로그인하지 않고 GameScene을 바로 플레이했으면 없다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;

        // 이메일이 없으면 경고를 남기고 로그인 씬을 연다. 다른 매니저가 이미 열었으면 다시 열지 않는다.
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning($"{nameof(RouletteManager)}: 로그인한 이메일이 없어 룰렛 기록을 불러올 수 없습니다. {LoginSceneName}을 엽니다.");
            if (!SceneManager.GetSceneByName(LoginSceneName).IsValid())
            {
                SceneManager.LoadScene(LoginSceneName);
            }
        }
        else
        {
            // 이메일을 넘겨 계정마다 따로 읽는 저장소를 만든다.
            _repository = new PlayerPrefsRouletteRepository(email);
        }

        // 저장된 기록을 불러온다. 저장소가 없으면 씬이 바뀌기 전까지 돌린 적 없음으로 둔다.
        int usedCount = 0;
        DateTime? lastSpunDate = null;
        int? pendingSlot = null;
        if (_repository != null)
        {
            usedCount = _repository.LoadUsedCount();
            lastSpunDate = _repository.LoadLastSpunDate();
            pendingSlot = _repository.LoadPendingSlot();
        }

        // 손상된 값은 기본값으로 맞춘다. 쓴 횟수는 0 이상으로, 범위 밖 예정 결과는 없음으로 본다.
        usedCount = Mathf.Max(0, usedCount);
        if (pendingSlot.HasValue && (pendingSlot.Value < 0 || pendingSlot.Value >= RouletteSettingsSO.SlotCount))
        {
            pendingSlot = null;
        }

        // 하루 횟수는 설정에서 받아 기록을 만든다.
        _roulette = new Roulette(_settings.DailyFreeCount, usedCount, lastSpunDate, pendingSlot);

        // 지금 오늘 날짜를 마지막으로 확인한 날짜로 둔다.
        _dateChangeDetector = new DateChangeDetector(GetToday());
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        // 앱을 내릴 때나 Awake가 끝나기 전에는 아무것도 하지 않는다.
        if (pauseStatus || _dateChangeDetector == null)
        {
            return;
        }

        // 앱에 복귀하면 날짜가 바뀌었는지 다시 확인한다. 자정은 실시간으로 감지하지 않는다.
        CheckDateChanged();
    }

    public IReadOnlyRoulette Get()
    {
        // 룰렛 기록을 읽기 전용으로 돌려준다.
        return _roulette;
    }

    public DateTime GetToday()
    {
        // 오늘 날짜를 정하는 유일한 곳(DeviceDate)에서 받는다.
        return DeviceDate.Today;
    }

    // 날짜가 바뀌었으면 구독자에게 알린다. 팝업을 열 때, 앱에 복귀할 때, 돌리기를 누를 때 부른다
    public void CheckDateChanged()
    {
        // 오늘 날짜가 마지막으로 확인한 날짜와 같으면 아무것도 하지 않는다. 시계를 뒤로 돌린 경우는 바뀐 것으로 본다.
        if (!_dateChangeDetector.HasChanged(GetToday()))
        {
            return;
        }

        // 날짜가 바뀌었음을 구독자에게 알린다. 남은 횟수는 읽을 때마다 오늘 날짜로 계산하므로 저장 값은 바꾸지 않는다.
        OnRouletteChanged?.Invoke();
    }

    // 돌릴 수 있으면 누른 날을 기억하고 결과 칸을 정해 slot에 담아 true. 도는 중이거나 남은 횟수가 없으면 false
    public bool TryStartSpin(out int slot)
    {
        slot = -1;

        // 이미 도는 중이면 시작하지 않는다.
        if (IsSpinning)
        {
            return false;
        }

        // 누르기 전에 날짜가 바뀌었는지 다시 확인한다. 바뀌었으면 화면이 먼저 새 날짜로 다시 그려진다.
        CheckDateChanged();

        // 오늘 날짜로 남은 횟수를 다시 확인한다. 없으면 시작하지 않는다.
        DateTime today = GetToday();
        if (!_roulette.CanSpin(today))
        {
            return false;
        }

        // 누른 날을 기억한다. 멈출 때 이 날짜 기준으로 횟수를 쓴다.
        _pressedDate = today;

        // 결과 칸을 정한다. 예정 결과가 있으면 난수와 관계없이 그 칸이 나온다.
        bool hadPending = _roulette.PendingSlot.HasValue;
        slot = _roulette.ReserveSlot(_random.NextDouble());

        // 새로 뽑았을 때만 예정 결과를 저장한다. 횟수와 젬은 멈출 때까지 저장하지 않는다.
        if (!hadPending)
        {
            _repository?.SavePendingSlot(slot);
        }

        // 도는 중으로 바뀌었음을 구독자에게 알린다.
        OnRouletteChanged?.Invoke();
        return true;
    }

    // 누른 날 기준으로 쓴 횟수와 마지막으로 돌린 날짜를 기록하고 저장한다. 멈출 때 유스케이스가 부른다
    public void RecordSpin()
    {
        // 돌리기를 누르지 않았으면 기록할 수 없다.
        if (!_pressedDate.HasValue)
        {
            throw new InvalidOperationException($"{nameof(RouletteManager)}: 돌리는 중이 아니라 기록을 남길 수 없습니다.");
        }

        // 엔티티에 누른 날 기준으로 기록한다.
        _roulette.RecordSpin(_pressedDate.Value);

        // 쓴 횟수를 먼저, 마지막으로 돌린 날짜를 나중에 저장한다. 순서를 바꾸면 안 된다.
        // 둘 사이에 앱이 꺼졌을 때 쓴 횟수만 새 값이면 날짜가 옛날이라 "새 날"로 보여 다시 채워지지만,
        // 날짜만 새 값이면 옛 쓴 횟수(예: 3)가 새 날에 그대로 붙어 오늘 한 번도 못 돌렸는데 남은 횟수가 0이 된다.
        _repository?.SaveUsedCount(_roulette.UsedCount);
        _repository?.SaveLastSpunDate(_roulette.LastSpunDate.Value);
    }

    // 예정 결과를 지우고 저장하며 도는 중을 끝낸다. 지급을 마친 뒤 유스케이스가 부른다
    public void ClearPending()
    {
        // 엔티티의 예정 결과를 지우고 저장한 키도 지운다.
        _roulette.ClearPending();
        _repository?.SavePendingSlot(null);

        // 누른 날을 비워 도는 중을 끝낸다.
        _pressedDate = null;

        // 기록과 도는 중 상태가 바뀌었음을 구독자에게 알린다.
        OnRouletteChanged?.Invoke();
    }
}
