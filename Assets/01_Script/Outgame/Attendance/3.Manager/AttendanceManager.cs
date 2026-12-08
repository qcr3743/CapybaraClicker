using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 테이블을 연결·검사하고 7일치 보상을 내보내는 매니저. 출석 기록은 아직 다루지 않는다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 로그인한 이메일이 없을 때 돌아갈 씬.
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 테이블의 7줄을 1일차부터 그대로 내보낸다.
    public IReadOnlyList<AttendanceReward> Rewards => _rewardTable.Rewards;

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
    }
}
