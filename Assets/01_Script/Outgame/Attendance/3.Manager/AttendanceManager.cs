using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 서버의 출석 보상 테이블(받지 못하면 연결된 기본 테이블)을 검사해 7일치 보상을 내보내고, 계정의 출석 기록을 불러와 읽기 전용으로 내보내며, 수령하면 저장하고 알리는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 로그인한 이메일이 없을 때 돌아갈 씬.
    private const string LoginSceneName = "LoginScene";

    // 서버에서 받기 전이나 받지 못했을 때 쓰는 기본 테이블.
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 출석 보상 테이블을 받는 서버 주소.
    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance_reward";

    // 출석 보상 테이블을 불러오는 곳. 어떻게 불러오는지는 모른다.
    private IAttendanceRewardRepository _rewardRepository;

    // 지금 쓰는 7일치 보상. 기본 테이블로 시작해 서버에서 받으면 바뀐다.
    private IReadOnlyList<AttendanceReward> _rewards;

    // 출석 기록을 저장하고 불러오는 곳. 어떻게 저장하는지는 모른다.
    private IAttendanceRepository _repository;

    // 출석 기록 엔티티. 이 매니저만 들고 있다.
    private Attendance _attendance;

    // 날짜가 바뀌었는지 알려 주는 감지기. Awake에서 만들고 저장하지 않는다.
    private DateChangeDetector _dateChangeDetector;

    // 출석 기록이나 보상 테이블이 바뀌면 알린다. 누가 듣는지는 모른다.
    public event Action OnAttendanceChanged;

    // 지금 쓰는 보상 7줄을 1일차부터 그대로 내보낸다.
    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 생겨 제거되는 인스턴스면 아무것도 하지 않는다.
        if (Instance != this)
        {
            return;
        }

        // 테이블이 연결되지 않았으면 쓸 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException($"{nameof(AttendanceManager)}: 출석 보상 테이블(AttendanceRewardTableSO)이 연결되지 않았습니다.");
        }

        // 테이블이 7줄이고 값이 올바른지 확인한다.
        _rewardTable.Validate();

        // 서버에서 받기 전까지 기본 테이블을 쓴다.
        _rewards = _rewardTable.Rewards;
        _rewardRepository = new ServerAttendanceRewardRepository(_rewardTableUrl);

        // 로그인한 이메일을 받는다. 로그인하지 않고 GameScene을 바로 플레이했으면 없다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;

        // 이메일이 없으면 경고를 남기고 로그인 씬을 연다. 다른 매니저가 이미 열었으면 다시 열지 않는다.
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning($"{nameof(AttendanceManager)}: 로그인한 이메일이 없어 출석 기록을 불러올 수 없습니다. {LoginSceneName}을 엽니다.");
            if (!SceneManager.GetSceneByName(LoginSceneName).IsValid())
            {
                SceneManager.LoadScene(LoginSceneName);
            }
        }
        else
        {
            // 이메일을 넘겨 계정마다 따로 읽는 저장소를 만든다.
            _repository = new PlayerPrefsAttendanceRepository(email);
        }

        // 저장된 기록을 불러온다. 저장소가 없으면 씬이 바뀌기 전까지 받은 적 없음으로 둔다.
        int savedCount = 0;
        DateTime? lastClaimedDate = null;
        if (_repository != null)
        {
            savedCount = _repository.LoadClaimedCount();
            lastClaimedDate = _repository.LoadLastClaimedDate();
        }

        // 받은 칸 수가 손상돼 범위 밖이면 0~DayCount로 맞춰 기록을 만든다.
        int claimedCount = Mathf.Clamp(savedCount, 0, AttendanceRewardTableSO.DayCount);
        _attendance = new Attendance(claimedCount, lastClaimedDate);

        // 지금 오늘 날짜를 마지막으로 확인한 날짜로 둔다.
        _dateChangeDetector = new DateChangeDetector(GetToday());
    }

    private async void Start()
    {
        // 서버의 보상 테이블을 불러온다.
        await LoadRewardsAsync();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        // 앱을 내릴 때는 아무것도 하지 않는다.
        if (pauseStatus)
        {
            return;
        }

        // 앱에 복귀하면 날짜가 바뀌었는지 다시 확인한다.
        CheckDateChanged();
    }

    public IReadOnlyAttendance Get()
    {
        // 출석 기록을 읽기 전용으로 돌려준다.
        return _attendance;
    }

    public bool TryClaim(DateTime today)
    {
        // 오늘 받을 수 없으면 저장하지도 알리지도 않고 실패로 돌려준다.
        if (!_attendance.TryClaim(today))
        {
            return false;
        }

        // 바뀐 받은 칸 수와 마지막 수령일을 저장한다.
        _repository.SaveClaimedCount(_attendance.ClaimedCount);
        _repository.SaveLastClaimedDate(_attendance.LastClaimedDate.Value);

        // 출석 기록이 바뀌었음을 구독자에게 알린다.
        OnAttendanceChanged?.Invoke();
        return true;
    }

    public void CheckDateChanged()
    {
        // 오늘 날짜가 마지막으로 확인한 날짜와 같으면 아무것도 하지 않는다. 시계를 뒤로 돌린 경우는 바뀐 것으로 본다.
        if (!_dateChangeDetector.HasChanged(GetToday()))
        {
            return;
        }

        // 날짜가 바뀌었음을 구독자에게 알린다.
        OnAttendanceChanged?.Invoke();
    }

    private async Awaitable LoadRewardsAsync()
    {
        // 저장소에서 보상 테이블을 받는다.
        IReadOnlyList<AttendanceReward> rewards = await _rewardRepository.LoadRewardsAsync();

        // 기다리는 동안 씬이 바뀌어 매니저가 사라졌거나, 받지 못했으면 기본 테이블을 그대로 둔다.
        if (this == null || rewards == null)
        {
            return;
        }

        // 받은 테이블도 기본 테이블과 같은 규칙으로 검사한다. 잘못됐으면 오류를 남기고 기본 테이블을 그대로 둔다.
        try
        {
            AttendanceRewardTableSO.Validate(rewards, $"{nameof(AttendanceManager)}: 서버의 출석 보상 테이블");
        }
        catch (InvalidOperationException exception)
        {
            Debug.LogException(exception, this);
            return;
        }

        // 받은 테이블로 바꾸고 구독자에게 알린다.
        _rewards = rewards;
        OnAttendanceChanged?.Invoke();
    }

    public DateTime GetToday()
    {
        // 오늘 날짜를 정하는 유일한 곳(DeviceDate)에서 받는다.
        return DeviceDate.Today;
    }
}
