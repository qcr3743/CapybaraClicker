using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 서버에서 7일치 출석 보상표를 받아 내보내고, 계정의 출석 기록을 불러와 읽기 전용으로 내보내며, 수령하면 저장하고 알리는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 로그인한 이메일이 없을 때 돌아갈 씬.
    private const string LoginSceneName = "LoginScene";

    // 이슈 3에서 SO와 함께 지운다. 더 읽지 않는다.
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 보상표 CSV를 받을 서버 주소.
    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance_reward";

    // 출석 기록을 저장하고 불러오는 곳. 어떻게 저장하는지는 모른다.
    private IAttendanceRepository _repository;

    // 보상표를 받아 오는 곳. 어디서 받는지는 모른다.
    private IAttendanceRewardRepository _rewardRepository;

    // 받아서 검사를 통과한 보상표. 받기 전에는 null.
    private AttendanceRewardTable _loadedRewardTable;

    // 출석 기록 엔티티. 이 매니저만 들고 있다.
    private Attendance _attendance;

    // 날짜가 바뀌었는지 알려 주는 감지기. Awake에서 만들고 저장하지 않는다.
    private DateChangeDetector _dateChangeDetector;

    // 출석 기록이 바뀌면 알린다. 누가 듣는지는 모른다.
    public event Action OnAttendanceChanged;

    // 보상표를 받아 검사까지 통과하면 한 번 알린다.
    public event Action OnRewardsLoaded;

    // 보상표를 받아 검사까지 통과했는지.
    public bool IsRewardsLoaded { get; private set; }

    // 받은 보상표의 1~7일차 보상. 받기 전에는 빈 목록.
    public IReadOnlyList<AttendanceReward> Rewards => _loadedRewardTable != null ? _loadedRewardTable.Rewards : Array.Empty<AttendanceReward>();

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 생겨 제거되는 인스턴스면 아무것도 하지 않는다.
        if (Instance != this)
        {
            return;
        }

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

            // 서버 주소를 넘겨 보상표를 받아 오는 저장소를 만든다.
            _rewardRepository = new ServerAttendanceRewardRepository(_rewardTableUrl);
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
        int claimedCount = Mathf.Clamp(savedCount, 0, AttendanceRewardTable.DayCount);
        _attendance = new Attendance(claimedCount, lastClaimedDate);

        // 지금 오늘 날짜를 마지막으로 확인한 날짜로 둔다.
        _dateChangeDetector = new DateChangeDetector(GetToday());

        // 로그인한 경우에만 보상표 받기를 시작한다. 다 받을 때까지 기다리지 않는다.
        if (_rewardRepository != null)
        {
            _ = LoadRewardsAsync();
        }
    }

    private async Awaitable LoadRewardsAsync()
    {
        try
        {
            // 저장소에서 보상 목록을 받는다.
            IReadOnlyList<AttendanceReward> rewards = await _rewardRepository.LoadAsync(destroyCancellationToken);

            // 보상표를 만들어 규칙을 검사하고 day로 정렬해 둔다.
            _loadedRewardTable = new AttendanceRewardTable(rewards);
        }
        catch (OperationCanceledException)
        {
            // 받는 중에 매니저가 사라졌으면 결과를 버리고 오류로 남기지 않는다.
            return;
        }
        catch (Exception exception)
        {
            // 받기 실패·형식 오류·규칙 위반이면 원인을 남기고, 받기 전 상태로 둔 채 다시 받지 않는다.
            Debug.LogError($"{nameof(AttendanceManager)}: 출석 보상표를 쓸 수 없습니다. {exception.GetType().Name}: {exception.Message}");
            return;
        }

        // 받았음을 표시하고 구독자에게 알린다.
        IsRewardsLoaded = true;
        OnRewardsLoaded?.Invoke();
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

    public DateTime GetToday()
    {
        // 오늘 날짜를 정하는 유일한 곳(DeviceDate)에서 받는다.
        return DeviceDate.Today;
    }
}
