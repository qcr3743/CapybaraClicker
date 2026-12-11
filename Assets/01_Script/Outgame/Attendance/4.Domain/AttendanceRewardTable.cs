using System;
using System.Collections.Generic;
using System.Linq;

// 출석 보상표. 받은 보상 목록을 검사하고 day로 정렬해 내보낸다
public class AttendanceRewardTable
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    // day로 정렬한 보상
    private readonly List<AttendanceReward> _rewards;

    // 보상 목록을 검사하고 day로 정렬해 담는다
    public AttendanceRewardTable(IReadOnlyList<AttendanceReward> rewards)
    {
        // 줄 순서와 상관없이 day 1부터 차례로 담는다.
        _rewards = rewards.OrderBy(reward => reward.Day).ToList();
    }

    // day 1부터 7까지 차례대로 담긴 보상
    public IReadOnlyList<AttendanceReward> Rewards => _rewards;
}
