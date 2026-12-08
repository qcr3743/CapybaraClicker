using System;

// 계정의 출석 기록(받은 칸 수, 마지막 수령일)을 담고 오늘 받을 수 있는지와 칸 상태를 계산하는 엔티티.
public class Attendance : IReadOnlyAttendance
{
    public int ClaimedCount { get; private set; }

    public DateTime? LastClaimedDate { get; private set; }

    // 받은 칸 수가 DayCount면 한 바퀴를 다 받은 것이다
    private bool IsCycleComplete => ClaimedCount == AttendanceRewardTableSO.DayCount;

    // 받은 칸 수 0~DayCount를 검사하고 담는다
    public Attendance(int claimedCount, DateTime? lastClaimedDate)
    {
        // 받은 칸 수는 0~DayCount여야 한다.
        if (claimedCount < 0 || claimedCount > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0~{AttendanceRewardTableSO.DayCount}이어야 합니다.");
        }

        // 받은 칸 수를 담는다.
        ClaimedCount = claimedCount;

        // 마지막 수령일을 담는다.
        LastClaimedDate = lastClaimedDate;
    }

    // 받은 적 없거나 오늘 날짜가 마지막 수령일보다 엄격히 뒤면 true
    public bool CanClaim(DateTime today)
    {
        // 받은 적 없으면 받을 수 있다.
        if (LastClaimedDate == null)
        {
            return true;
        }

        // 시각을 빼고 오늘 날짜가 마지막 수령일보다 뒤일 때만 받을 수 있다.
        return today.Date > LastClaimedDate.Value.Date;
    }

    // 받은 칸 수가 DayCount면 1, 아니면 받은 칸 수 + 1
    public int GetTodayDay(DateTime today)
    {
        // 한 바퀴를 다 받았으면 다음 바퀴의 1일차가 오늘 받을 칸이다.
        if (IsCycleComplete)
        {
            return 1;
        }

        // 빠진 날이 있어도 받은 칸 다음 칸이 오늘 받을 칸이다.
        return ClaimedCount + 1;
    }

    // day ≤ 이번 바퀴에 받은 칸 수면 Claimed, day가 오늘 받을 칸이고 오늘 받을 수 있으면 Ready, 그 밖은 NotYet.
    // 받은 칸 수가 DayCount이고 오늘 받을 수 있으면 이번 바퀴는 0칸 받은 것으로 본다
    public AttendanceSlotState GetSlotState(int day, DateTime today)
    {
        // day는 1~DayCount여야 한다.
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"day는 1~{AttendanceRewardTableSO.DayCount}이어야 합니다.");
        }

        // 한 바퀴를 다 받았고 오늘 받을 수 있으면 새 바퀴이므로 받은 칸이 없다.
        int claimedInCycle = ClaimedCount;
        if (IsCycleComplete && CanClaim(today))
        {
            claimedInCycle = 0;
        }

        // 이번 바퀴에 받은 칸 수 안의 칸은 받음이다.
        if (day <= claimedInCycle)
        {
            return AttendanceSlotState.Claimed;
        }

        // 오늘 받을 칸이고 오늘 받을 수 있으면 오늘 받을 칸이다.
        if (day == GetTodayDay(today) && CanClaim(today))
        {
            return AttendanceSlotState.Ready;
        }

        // 그 밖의 칸은 아직 아님이다.
        return AttendanceSlotState.NotYet;
    }

    // CanClaim(today)이면 받은 칸 수가 DayCount일 때 1로, 아니면 1 늘리고 마지막 수령일을 today의 날짜로 바꾼 뒤 true, 받을 수 없으면 아무것도 바꾸지 않고 false
    public bool TryClaim(DateTime today)
    {
        // 오늘 받을 수 없으면 아무것도 바꾸지 않고 실패한다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 한 바퀴를 다 받았으면 다음 바퀴의 1일차를 받은 것으로, 아니면 받은 칸 수를 1 늘린다.
        if (IsCycleComplete)
        {
            ClaimedCount = 1;
        }
        else
        {
            ClaimedCount++;
        }

        // 마지막 수령일을 시각 없는 오늘 날짜로 바꾼다.
        LastClaimedDate = today.Date;

        // 수령에 성공했다.
        return true;
    }
}
