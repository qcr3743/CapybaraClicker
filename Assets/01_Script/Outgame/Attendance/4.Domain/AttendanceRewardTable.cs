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
        // 보상 목록이 없으면 막는다.
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards));
        }

        // 줄 수가 한 바퀴 칸 수와 다르면 막는다.
        if (rewards.Count != DayCount)
        {
            throw new ArgumentException($"출석 보상은 {DayCount}줄이어야 합니다. (지금 {rewards.Count}줄)", nameof(rewards));
        }

        // day 1부터 7까지가 한 번씩 있는지 확인한다.
        for (int day = 1; day <= DayCount; day++)
        {
            int count = rewards.Count(reward => reward.Day == day);
            if (count == 0)
            {
                throw new ArgumentException($"{day}일차 보상이 없습니다.", nameof(rewards));
            }

            if (count > 1)
            {
                throw new ArgumentException($"{day}일차 보상이 {count}번 있습니다. 한 번만 있어야 합니다.", nameof(rewards));
            }
        }

        // 일차마다 양과 재화 종류를 확인한다.
        foreach (AttendanceReward reward in rewards)
        {
            // 재화 종류는 정의된 것(Gold, Gem)이어야 한다. Count와 음수는 막는다.
            if (reward.CurrencyType < 0 || reward.CurrencyType >= CurrencyType.Count)
            {
                throw new ArgumentException($"{reward.Day}일차 보상의 재화 종류 {reward.CurrencyType}는 쓸 수 없습니다. Gold나 Gem이어야 합니다.", nameof(rewards));
            }

            // 양은 0보다 큰 유한한 숫자여야 한다(NaN, 무한대도 막는다).
            if (!(reward.Amount > 0) || double.IsInfinity(reward.Amount))
            {
                throw new ArgumentException($"{reward.Day}일차 보상의 양은 0보다 큰 유한한 숫자여야 합니다. (지금 {reward.Amount})", nameof(rewards));
            }
        }

        // 줄 순서와 상관없이 day 1부터 차례로 담는다.
        _rewards = rewards.OrderBy(reward => reward.Day).ToList();
    }

    // day 1부터 7까지 차례대로 담긴 보상
    public IReadOnlyList<AttendanceReward> Rewards => _rewards;
}
