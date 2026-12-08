using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 7일치 보상(AttendanceReward) 목록을 담고 검사하는 ScriptableObject 테이블.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => throw new NotImplementedException();

    public void Validate()
    {
        throw new NotImplementedException();
    }
}
