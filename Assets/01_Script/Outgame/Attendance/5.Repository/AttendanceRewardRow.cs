using CsvHelper;

// 출석 보상표 CSV 한 줄을 담는 그릇. CsvHelper 소스 생성기가 읽는 코드를 만든다
[CsvRecord]
public partial class AttendanceRewardRow
{
    // csv의 day 칸
    public int Day { get; set; }

    // csv의 type 칸. 재화 이름을 대소문자 무시로 읽는다
    public CurrencyType Type { get; set; }

    // csv의 amount 칸. InvariantCulture 숫자
    public double Amount { get; set; }
}
