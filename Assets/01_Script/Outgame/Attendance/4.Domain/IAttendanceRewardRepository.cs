using System.Collections.Generic;
using System.Threading;
using UnityEngine;

// 출석 보상표를 받아 오는 약속. 어디서 어떻게 받는지는 적지 않는다
public interface IAttendanceRewardRepository
{
    public Awaitable<IReadOnlyList<AttendanceReward>> LoadAsync(CancellationToken cancellationToken); // 보상 목록을 받아 줘
}
