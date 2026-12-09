using System;

// 룰렛 기록의 하루 횟수·쓴 횟수·마지막으로 돌린 날짜·예정 결과와 오늘 기준 계산을 읽기만 하는 약속. 기록은 바꿀 수 없다.
public interface IReadOnlyRoulette
{
    // 하루 무료 횟수
    int DailyCount { get; }

    // 마지막으로 돌린 날에 쓴 횟수
    int UsedCount { get; }

    // 마지막으로 돌린 날짜. 돌린 적 없으면 null
    DateTime? LastSpunDate { get; }

    // 정해 두었지만 아직 지급하지 않은 결과 칸(0~5). 없으면 null
    int? PendingSlot { get; }

    // 오늘 남은 횟수
    int GetRemainingCount(DateTime today);

    // 오늘 돌릴 수 있는지(남은 횟수가 1 이상인지)
    bool CanSpin(DateTime today);
}
