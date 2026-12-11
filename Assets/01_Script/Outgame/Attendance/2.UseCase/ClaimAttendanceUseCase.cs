using System;

// 오늘 출석을 기록하고 그 칸의 보상을 재화로 지급하는 유스케이스. 상태를 들지 않고 알림은 매니저 이벤트에 맡긴다.
public class ClaimAttendanceUseCase
{
    // 보상표를 받기 전이면 false, 받은 뒤면 오늘 받을 수 있는지 돌려준다. 버튼 상태를 정한다.
    public bool CanExecute()
    {
        // 보상표를 받기 전이면 줄 보상을 모르므로 받을 수 없다.
        if (!AttendanceManager.Instance.IsRewardsLoaded)
        {
            return false;
        }

        // 매니저가 정한 오늘 날짜로 받을 수 있는지 묻는다.
        DateTime today = AttendanceManager.Instance.GetToday();
        return AttendanceManager.Instance.Get().CanClaim(today);
    }

    // 다시 확인 → 오늘 칸의 보상을 고름 → 출석 기록 저장 → 재화 지급. 지급했으면 true
    public bool Execute()
    {
        // 수령 전에 날짜가 바뀌었는지 다시 확인한다.
        AttendanceManager.Instance.CheckDateChanged();

        // 실행할 수 있는지 다시 확인한다. 빠르게 두 번 누른 두 번째는 여기서 막힌다.
        if (!CanExecute())
        {
            return false;
        }

        // 보상 고르기와 수령 판정에 같은 오늘 날짜를 쓴다.
        DateTime today = AttendanceManager.Instance.GetToday();

        // 오늘 받을 칸의 보상을 고른다.
        int todayDay = AttendanceManager.Instance.Get().GetTodayDay(today);
        AttendanceReward reward = AttendanceManager.Instance.Rewards[todayDay - 1];

        // 출석 기록을 먼저 저장한다. 실패하면 재화를 지급하지 않는다.
        if (!AttendanceManager.Instance.TryClaim(today))
        {
            return false;
        }

        // 고른 보상을 재화로 지급한다.
        CurrencyManager.Instance.Add(new Currency(reward.CurrencyType, reward.Amount));
        return true;
    }
}
