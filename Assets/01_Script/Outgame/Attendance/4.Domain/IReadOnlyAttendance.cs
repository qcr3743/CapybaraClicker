using System;

// 출석 기록의 받은 칸 수·마지막 수령일과 오늘 기준 계산을 읽기만 하는 약속. 기록은 바꿀 수 없다.
public interface IReadOnlyAttendance
{
    // 이번 바퀴에서 받은 칸 수 (0~7)
    int ClaimedCount { get; }

    // 마지막으로 받은 날짜. 받은 적 없으면 null
    DateTime? LastClaimedDate { get; }

    // 오늘 받을 수 있는지
    bool CanClaim(DateTime today);

    // 오늘 받을 칸 (1~7일차)
    int GetTodayDay(DateTime today);

    // day일차 칸의 상태
    AttendanceSlotState GetSlotState(int day, DateTime today);
}
