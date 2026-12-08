using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 7일치 보상(AttendanceReward) 목록을 담고 검사하는 ScriptableObject 테이블.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public void Validate()
    {
        // 예외 메시지 앞에 붙일 테이블 이름을 만든다.
        string tableLabel = $"{nameof(AttendanceRewardTableSO)}: 출석 보상 테이블 '{name}'";

        // 한 바퀴의 칸 수만큼 줄이 있어야 한다.
        if (_rewards.Count != DayCount)
        {
            throw new InvalidOperationException($"{tableLabel}은 {DayCount}줄이어야 합니다. (지금 {_rewards.Count}줄)");
        }

        // 1일차부터 줄마다 양과 재화 종류를 확인한다.
        for (int i = 0; i < _rewards.Count; i++)
        {
            // 보상 양은 0보다 큰 유한한 숫자여야 한다.
            double amount = _rewards[i].Amount;
            if (!(amount > 0) || double.IsInfinity(amount))
            {
                throw new InvalidOperationException($"{tableLabel}의 {i + 1}일차 양은 0보다 큰 유한한 숫자여야 합니다. (Amount = {amount})");
            }

            // 재화 종류는 정의된 종류여야 한다.
            CurrencyType type = _rewards[i].CurrencyType;
            if (type < 0 || type >= CurrencyType.Count)
            {
                throw new InvalidOperationException($"{tableLabel}의 {i + 1}일차 재화 종류가 정의되지 않았습니다. (CurrencyType = {type})");
            }
        }
    }
}
