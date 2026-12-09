using System;

// 계정의 룰렛 기록(쓴 횟수, 마지막으로 돌린 날짜, 예정 결과)을 담고 남은 횟수·결과 칸·멈출 때 기록을 계산하는 엔티티.
public class Roulette : IReadOnlyRoulette
{
    public int DailyCount { get; }

    public int UsedCount { get; private set; }

    public DateTime? LastSpunDate { get; private set; }

    public int? PendingSlot { get; private set; }

    // 하루 횟수 1 이상, 쓴 횟수 0 이상, 예정 결과 없음 또는 0~5를 검사하고 담는다
    public Roulette(int dailyCount, int usedCount, DateTime? lastSpunDate, int? pendingSlot)
    {
        // 하루 횟수는 1 이상이어야 한다.
        if (dailyCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(dailyCount), dailyCount, "하루 횟수는 1 이상이어야 합니다.");
        }

        // 쓴 횟수는 0 이상이어야 한다.
        if (usedCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, "쓴 횟수는 0 이상이어야 합니다.");
        }

        // 예정 결과는 없거나 0~5여야 한다.
        if (pendingSlot.HasValue && (pendingSlot.Value < 0 || pendingSlot.Value >= RouletteSettingsSO.SlotCount))
        {
            throw new ArgumentOutOfRangeException(nameof(pendingSlot), pendingSlot, $"예정 결과는 없거나 0~{RouletteSettingsSO.SlotCount - 1}이어야 합니다.");
        }

        // 값을 담는다. 날짜는 시각을 뺀다.
        DailyCount = dailyCount;
        UsedCount = usedCount;
        LastSpunDate = lastSpunDate?.Date;
        PendingSlot = pendingSlot;
    }

    // 돌린 적 없거나 오늘이 마지막으로 돌린 날짜보다 엄격히 뒤면 하루 횟수, 아니면 하루 횟수 − 쓴 횟수(0 아래는 0)
    public int GetRemainingCount(DateTime today)
    {
        // 돌린 적 없거나 새 날이면 다시 채워진다.
        if (LastSpunDate == null || today.Date > LastSpunDate.Value)
        {
            return DailyCount;
        }

        // 같은 날이거나 시계를 뒤로 돌린 경우는 다시 채우지 않고 쓴 만큼 뺀다.
        return Math.Max(0, DailyCount - UsedCount);
    }

    // 남은 횟수가 1 이상이면 true
    public bool CanSpin(DateTime today)
    {
        // 남은 횟수가 있어야 돌릴 수 있다.
        return GetRemainingCount(today) >= 1;
    }

    // 예정 결과가 있으면 난수와 관계없이 그 칸, 없으면 floor(난수 × 칸 수)번 칸을 예정 결과로 정해 돌려준다
    public int ReserveSlot(double random)
    {
        // 예정 결과가 있으면 난수를 보지 않고 그 칸을 그대로 쓴다.
        if (PendingSlot.HasValue)
        {
            return PendingSlot.Value;
        }

        // 난수는 0 이상 1 미만이어야 한다. NaN도 막는다.
        if (!(random >= 0d && random < 1d))
        {
            throw new ArgumentOutOfRangeException(nameof(random), random, "난수는 0 이상 1 미만이어야 합니다.");
        }

        // 난수를 칸 번호로 바꾼다. 부동소수점 오차로 칸 수와 같아지는 일을 막는다.
        int slot = Math.Min((int)(random * RouletteSettingsSO.SlotCount), RouletteSettingsSO.SlotCount - 1);

        // 뽑은 칸을 예정 결과로 둔다.
        PendingSlot = slot;
        return slot;
    }

    // 누른 날 기준으로 쓴 횟수와 마지막으로 돌린 날짜를 기록한다. 예정 결과는 지우지 않는다
    public void RecordSpin(DateTime pressedDate)
    {
        // 예정 결과가 없으면 돌린 회차가 아니므로 기록할 수 없다.
        if (!PendingSlot.HasValue)
        {
            throw new InvalidOperationException("예정 결과가 없어 돌린 기록을 남길 수 없습니다.");
        }

        // 돌린 적 없거나 누른 날이 마지막으로 돌린 날짜보다 뒤면 새 날의 첫 회로 기록한다.
        if (LastSpunDate == null || pressedDate.Date > LastSpunDate.Value)
        {
            UsedCount = 1;
            LastSpunDate = pressedDate.Date;
            return;
        }

        // 같은 날이거나 시계를 뒤로 돌린 경우는 날짜를 그대로 두고 쓴 횟수만 늘린다.
        UsedCount++;
    }

    // 예정 결과를 없앤다
    public void ClearPending()
    {
        // 지급을 마친 뒤 부른다. 이미 없어도 문제없다.
        PendingSlot = null;
    }
}
