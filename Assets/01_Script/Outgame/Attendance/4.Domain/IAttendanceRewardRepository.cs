using System.Collections.Generic;
using UnityEngine;

// 출석 보상 테이블을 불러오는 약속. 어디서 어떻게 불러오는지는 적지 않는다
public interface IAttendanceRewardRepository
{
    public Awaitable<IReadOnlyList<AttendanceReward>> LoadRewardsAsync();  // 1일차부터 차례대로 보상을 읽어 줘. 읽을 수 없으면 null
}
