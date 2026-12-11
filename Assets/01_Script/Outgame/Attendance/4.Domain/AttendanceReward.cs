// 출석 보상 한 줄. 몇 일차인지와 재화 종류·양을 담고 코드에서는 읽기만 한다.
public class AttendanceReward
{
    // day일차 보상을 재화 종류와 양으로 만든다
    public AttendanceReward(int day, CurrencyType currencyType, double amount)
    {
        // 몇 일차인지와 재화 종류·양을 담는다.
        Day = day;
        CurrencyType = currencyType;
        Amount = amount;
    }

    // 몇 일차 보상인지
    public int Day { get; }

    public CurrencyType CurrencyType { get; }

    public double Amount { get; }
}
